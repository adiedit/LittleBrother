using Network;
using Npgsql;
using Serialize_Protobuf_Management;
using System;
using System.Data;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PostgresUsageClass
{
    public static class PostgresAdminManagementUsage
    {
        public static void SendCommandToAgent(string Computer_ID, string command, Dictionary<string, Net> AgentIDAndItsSocket)
        {
            try
            {
                if (AgentIDAndItsSocket.ContainsKey(Computer_ID))
                {
                    if (AgentIDAndItsSocket[Computer_ID].IsOnline())
                    {
                        Net AgentNet = AgentIDAndItsSocket[Computer_ID];
                        PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
                        Random rand = new Random();
                        int randValue = rand.Next(0, int.MaxValue);
                        string[] split = command.Split(Protocol.Delimiters.Field);
                        if (split.Length > 3)
                        {
                            Console.WriteLine("Invalid command format. Use: <Type>:<Command> Example: cmd:whoami");
                        }
                        else
                        {
                            switch (split[0])
                            {
                                case "cmd":
                                    AgentDatabaseUsage.InsertCommandToLog(postgres, randValue, command);
                                    AgentNet.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.ObeyToServer + Protocol.Delimiters.Interrupt + randValue + Protocol.Delimiters.Interrupt + split[1]);
                                    break;
                                case "Power":
                                    switch (split[1])
                                    {
                                        case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Shutdown:
                                            AgentDatabaseUsage.InsertCommandToLog(postgres, randValue, command);
                                            AgentNet.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Power + Protocol.Delimiters.Interrupt + Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Shutdown);
                                            break;
                                    }
                                    break;
                                case "Agent":
                                    switch (split[1])
                                    {
                                        case "ScreenShotActiveWindow":
                                        case "ScreenShotDesktop":
                                        case "GetCurrentWorkingProcesses":
                                        case "GetBrowserHistory":
                                        case "Restart":
                                            AgentDatabaseUsage.InsertCommandToLog(postgres, randValue, command);
                                            AgentNet.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Agent + Protocol.Delimiters.Interrupt + split[1].ToUpper());
                                            break;
                                        case "KillProcess":
                                        case "ShowMessage":
                                            AgentDatabaseUsage.InsertCommandToLog(postgres, randValue, command);
                                            AgentNet.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Agent + Protocol.Delimiters.Interrupt + split[1].ToUpper() + Protocol.Delimiters.Interrupt + split[2]);
                                            break;
                                        default:
                                            Console.WriteLine("Unknown Agent command. Use 'Restart'.");
                                            break;
                                    }
                                    break;
                            }
                            return;
                        }
                    }
                    else
                    {
                        AgentIDAndItsSocket.Remove(Computer_ID);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending command to agent: " + ex.ToString());
            }
        }

        public static AgentMultipleCommandOutputso GetCommandOutputs(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSingleCommandOutputo> commandList = new List<AgentSingleCommandOutputo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    command,
    output
FROM 
    command_output_log",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string commandId = reader.GetInt64(0).ToString();
                        string command = reader.GetString(1);
                        string commandOutput = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        commandList.Add(new AgentSingleCommandOutputo(commandId, command, commandOutput));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultipleCommandOutputso(commandList);
        }

        public static AgentMultipleScreenShoto GetAllScreenshots(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSingleScreenShoto> screenshotList = new List<AgentSingleScreenShoto>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    condition,
    received_time,
    file
FROM 
    screenshots
ORDER BY 
    received_time DESC",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string condition = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        DateTime timestamp = reader.IsDBNull(2) ? DateTime.UtcNow : reader.GetDateTime(2);
                        byte[] screenshot = (byte[])reader.GetValue(3);
                        screenshotList.Add(new AgentSingleScreenShoto(id, condition, timestamp, screenshot));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultipleScreenShoto(screenshotList);
        }

        public static void AddRule(string Computer_ID, string rule)
        {
            Console.WriteLine("Trying to add rule to " + Computer_ID);
            Console.WriteLine("Rule: " + rule);
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);

            using (var cmd = new NpgsqlCommand(@"
INSERT INTO rules (rules)
VALUES (@rule)",
                postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@rule", rule);
                cmd.ExecuteNonQuery();
            }

            postgres.CloseAll();
        }

        public static AgentSingleRuleo GetLastRule(string Computer_ID)
        {
            Console.WriteLine("Trying to read from " + Computer_ID);
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    rules,
    received_time
FROM 
    rules
ORDER BY 
    received_time DESC
LIMIT 1",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string rule = reader.GetString(1);
                        DateTime timestamp = reader.IsDBNull(2) ? DateTime.UtcNow : reader.GetDateTime(2);
                        postgres.CloseAll();
                        return new AgentSingleRuleo(id, rule, timestamp);
                    }
                }
            }

            postgres.CloseAll();
            return null;
        }

        public static AgentMultiplePasswordDumpo GetAllPasswordDumps(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSinglePasswordDumpo> passwordList = new List<AgentSinglePasswordDumpo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    site,
    username,
    password
FROM 
    password_dump
ORDER BY 
    id DESC",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string site = reader.GetString(1);
                        string username = reader.GetString(2);
                        string password = reader.GetString(3);
                        passwordList.Add(new AgentSinglePasswordDumpo(id, site, username, password));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultiplePasswordDumpo(passwordList);
        }

        public static AgentMultipleHistoryDumpo GetAllHistoryDumps(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSingleHistoryDumpo> historyList = new List<AgentSingleHistoryDumpo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    condition,
    title,
    site,
    browser,
    profile,
    visit_time
FROM 
    history_dump
ORDER BY 
    visit_time DESC",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string condition = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        string title = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        string site = reader.GetString(3);
                        string browser = reader.GetString(4);
                        string profile = reader.IsDBNull(5) ? "" : reader.GetString(5);
                        DateTime timestamp = reader.IsDBNull(6) ? DateTime.UtcNow : reader.GetDateTime(6);
                        historyList.Add(new AgentSingleHistoryDumpo(id, condition, title, site, browser, profile, timestamp));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultipleHistoryDumpo(historyList);
        }

        public static AgentMultipleProcessInfoo GetAllProcessInfo(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSingleProcessInfoo> processList = new List<AgentSingleProcessInfoo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    process_name,
    working_time,
    pid
FROM 
    system_info
ORDER BY 
    working_time DESC",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string processName = reader.GetString(1);
                        long workingTime = reader.GetInt64(2);
                        int pid = reader.GetInt32(3);
                        processList.Add(new AgentSingleProcessInfoo(id, processName, workingTime, pid));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultipleProcessInfoo(processList);
        }

        public static AgentMultipleKeylogIntervalo GetAllKeylogIntervals(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSingleKeylogIntervalo> keylogList = new List<AgentSingleKeylogIntervalo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    condition,
    received_time,
    key_interval
FROM 
    keylog
ORDER BY 
    received_time DESC",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string condition = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        DateTime timestamp = reader.IsDBNull(2) ? DateTime.UtcNow : reader.GetDateTime(2);
                        string keyInterval = reader.GetString(3);
                        keylogList.Add(new AgentSingleKeylogIntervalo(id, condition, timestamp, keyInterval));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultipleKeylogIntervalo(keylogList);
        }

        public static bool DeleteMessageById(string Computer_ID, long messageId)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            using (var cmd = new NpgsqlCommand("DELETE FROM messages WHERE id = @id", postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@id", messageId);
                int rowsAffected = cmd.ExecuteNonQuery();
                postgres.CloseAll();
                return rowsAffected > 0;
            }
        }

        public static AgentMultipleMessagess GetAllMessages(string Computer_ID)
        {
            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(Computer_ID);
            List<AgentSingleMessagee> messageList = new List<AgentSingleMessagee>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    id,
    condition,
    received_time,
    message
FROM 
    messages
ORDER BY 
    received_time DESC",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt64(0).ToString();
                        string condition = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        DateTime timestamp = reader.IsDBNull(2) ? DateTime.UtcNow : reader.GetDateTime(2);
                        string message = reader.GetString(3);
                        messageList.Add(new AgentSingleMessagee(id, condition, timestamp.ToLocalTime(), message));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentMultipleMessagess(messageList);
        }

        public static bool ChangeComputerClientId(PostgresUsage postgres, string computerId, string newClientId)
        {
            using (var transaction = postgres.GetConnection().BeginTransaction())
            {
                try
                {
                    using (var cmd = new NpgsqlCommand("UPDATE agent_data SET client_id = @new_client_id WHERE computer_id = @computer_id", postgres.GetConnection(), transaction))
                    {
                        cmd.Parameters.AddWithValue("@new_client_id", newClientId);
                        cmd.Parameters.AddWithValue("@computer_id", computerId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand("UPDATE connected_computer SET client_id = @new_client_id WHERE computer_id = @computer_id", postgres.GetConnection(), transaction))
                    {
                        cmd.Parameters.AddWithValue("@new_client_id", newClientId);
                        cmd.Parameters.AddWithValue("@computer_id", computerId);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public static AgentSingleInfoo GetAgentByComputerId(string computerId)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    ad.computer_id,
    ad.client_id,
    ad.name,
    ad.is_online,
    ad.is_require_support,
    ad.version,
    ad.description,
    ad.problem_description
FROM 
    agent_data ad
WHERE 
    ad.computer_id = @computer_id",
                postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@computer_id", computerId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string computerIdResult = reader.GetString(0);
                        string clientId = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        string name = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        bool isOnline = reader.GetBoolean(3);
                        bool isRequireSupport = reader.GetBoolean(4);
                        string version = reader.GetString(5);
                        string description = reader.GetString(6);
                        string problemDescription = reader.IsDBNull(7) ? "" : reader.GetString(7);
                        postgres.CloseAll();
                        return new AgentSingleInfoo(computerIdResult, clientId, name, isOnline, isRequireSupport, version, description, problemDescription);
                    }
                }
            }

            postgres.CloseAll();
            return null;
        }

        public static AgentListInfoo GetAllAgents(PostgresUsage postgres)
        {
            List<AgentSingleListInfoo> agentList = new List<AgentSingleListInfoo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    ad.computer_id,
    ad.client_id,
    ad.is_online,
    ad.is_require_support,
    ad.version
FROM 
    agent_data ad
ORDER BY 
    ad.computer_id",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string computerId = reader.GetString(0);
                        string clientId = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        bool isOnline = reader.GetBoolean(2);
                        bool isRequireSupport = reader.GetBoolean(3);
                        string version = reader.GetString(4);
                        agentList.Add(new AgentSingleListInfoo(computerId, clientId, isOnline, isRequireSupport, version));
                    }
                }
            }

            return new AgentListInfoo(agentList);
        }

        public static void DeleteComputerById(PostgresUsage postgres, string computerId, string clientId)
        {
            using (var cmd = new NpgsqlCommand("DELETE FROM connected_computer WHERE computer_id = @computer_id AND client_id = @client_id", postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@computer_id", computerId);
                cmd.Parameters.AddWithValue("@client_id", clientId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void AddComputerToUser(PostgresUsage postgres, string computerID, string clientId)
        {
            try
            {
                PostgresUsage test = AgentDatabaseUsage.SetupConnection(computerID);
                test.CloseAll();
                using (var cmd = new NpgsqlCommand("INSERT INTO connected_computer(client_id, computer_id) VALUES(@client_id, @computer_id)", postgres.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@computer_id", computerID);
                    cmd.Parameters.AddWithValue("@client_id", clientId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed To create a new Database or add to the user\n" + ex.ToString());
            }
        }

        public static void ChangeUserInfo(PostgresUsage postgres, string clientId, string changedUsername, string changedFirstName, string changedLastName, string changedDescription)
        {
            using (var transaction = postgres.GetConnection().BeginTransaction())
            {
                try
                {
                    using (var cmd = new NpgsqlCommand("UPDATE login SET username = @username WHERE client_id = @client_id", postgres.GetConnection(), transaction))
                    {
                        cmd.Parameters.AddWithValue("@username", changedUsername);
                        cmd.Parameters.AddWithValue("@client_id", clientId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand("UPDATE user_data SET FirstName = @firstname, LastName = @lastname, Description = @description WHERE client_id = @client_id", postgres.GetConnection(), transaction))
                    {
                        cmd.Parameters.AddWithValue("@firstname", changedFirstName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@lastname", changedLastName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@description", changedDescription ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@client_id", clientId);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                }
            }
        }

        public static (int totalUsers, int totalAgents) GetUserAndAgentCount(PostgresUsage postgres)
        {
            using (var cmd = new NpgsqlCommand(@"
SELECT 
    COUNT(DISTINCT l.client_id) as total_users,
    COUNT(cc.computer_id) as total_agents
FROM 
    login l
LEFT JOIN 
    connected_computer cc ON l.client_id = cc.client_id",
                postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return (reader.GetInt32(0), reader.GetInt32(1));
                }
            }
            return (0, 0);
        }

        public static void ChangeTheUserInfo(ChangeUserInfoo change, string clientID)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            using (var transaction = postgres.GetConnection().BeginTransaction())
            {
                try
                {
                    using (var cmd = new NpgsqlCommand("UPDATE login SET username = @username WHERE client_id = @client_id", postgres.GetConnection(), transaction))
                    {
                        cmd.Parameters.AddWithValue("@username", change.GetChangedUsername());
                        cmd.Parameters.AddWithValue("@client_id", clientID);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand("UPDATE user_data SET FirstName = @firstname, LastName = @lastname, Description = @description WHERE client_id = @client_id", postgres.GetConnection(), transaction))
                    {
                        cmd.Parameters.AddWithValue("@firstname", change.GetChangedFirstName() ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@lastname", change.GetChangedLastName() ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@description", change.GetChangedDescription() ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@client_id", clientID);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                }
            }
            postgres.CloseAll();
        }

        public static byte[] GetBasicInfoById(PostgresUsage postgres, string clientId)
        {
            using (var cmd = new NpgsqlCommand(@"
SELECT 
    l.username,
    ud.FirstName,
    ud.LastName,
    ud.Description,
    l.received_time,
    ARRAY_AGG(cc.computer_id) FILTER (WHERE cc.computer_id IS NOT NULL)
FROM 
    login l
LEFT JOIN 
    user_data ud ON l.client_id = ud.client_id
LEFT JOIN 
    connected_computer cc ON l.client_id = cc.client_id
WHERE 
    l.client_id = @client_id
GROUP BY 
    l.username, ud.FirstName, ud.LastName, ud.Description, l.received_time",
                postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@client_id", clientId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string username = reader.GetString(0);
                        string firstName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        string lastName = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        string description = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        DateTime timestamp = reader.IsDBNull(4) ? DateTime.UtcNow : reader.GetDateTime(4);

                        List<string> computerIds = new List<string>();
                        if (!reader.IsDBNull(5))
                        {
                            string[] ids = (string[])reader.GetValue(5);
                            computerIds = new List<string>(ids);
                        }

                        return new Serialize_Protobuf_Management.userInfoo(username, firstName, lastName, description, timestamp, computerIds).ToByteArray();
                    }
                }
            }
            return null;
        }

        public static string GetAllUserAndTheAmoutOfAgentsConnected(PostgresUsage postgres)
        {
            string output = "";
            using (var cmd = new NpgsqlCommand("SELECT l.client_id, l.username, COUNT(cc.computer_id) as agent_count FROM login l LEFT JOIN connected_computer cc ON l.client_id = cc.client_id GROUP BY l.client_id, l.username ORDER BY agent_count DESC", postgres.GetConnection()))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string clientId = reader.GetString(0);
                        string username = reader.GetString(1);
                        long agentCount = reader.GetInt64(2);
                        output += $"ID {clientId}, User: {username}, Connected Agents: {agentCount}\n";
                    }
                }
            }
            return output;
        }
    }

    public static class ManagementDatabaseUsage
    {
        public static string RegisterUser(
        string username,
        string password,
        string firstName = "",
        string lastName = "",
        string description = "")
        {
            PostgresUsage postgres = SetupConnection();
            try
            {
                using (var cmd = new NpgsqlCommand(
                    "SELECT register_user(@username, @password, @firstname, @lastname, @description)",
                    postgres.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@firstname", firstName ?? "");
                    cmd.Parameters.AddWithValue("@lastname", lastName ?? "");
                    cmd.Parameters.AddWithValue("@description", description ?? "");

                    object result = cmd.ExecuteScalar();
                    return result?.ToString() ?? "REGISTER_ERROR_NULL";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("RegisterUser error:\n" + ex);
                return "REGISTER_ERROR_" + ex.Message;
            }
            finally
            {
                postgres.CloseAll();
            }
        }
        public static bool ComputerIdExists(string computerId)
        {
            PostgresUsage postgres = SetupConnection();
            using (var cmd = new NpgsqlCommand(
                "SELECT EXISTS(SELECT 1 FROM agent_data WHERE computer_id = @computer_id)",
                postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@computer_id", computerId);
                bool res = (bool)cmd.ExecuteScalar();
                postgres.CloseAll();
                return res;
            }
        }

        public static void CreateDatabaseForAgent(string computerId)
        {
            PostgresUsage postgres = SetupConnection();
            try
            {
                postgres.ExecuteWithOutOutput("CREATE DATABASE d" + computerId + ";");
            }
            catch (PostgresException ex) when (ex.SqlState == "42P04")
            {
                Console.WriteLine("Database already exists for agent " + computerId + ", skipping creation.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create database for agent " + computerId + "\n" + ex.ToString());
            }
            finally
            {
                postgres.CloseAll();
            }
        }

        public static void InsertAgentData(string computerId, string clientId, string name, bool isOnline, bool isRequireSupport, string version, string description, string problemDescription)
        {
            PostgresUsage postgres = SetupConnection();
            using (var cmd = new NpgsqlCommand(@"
INSERT INTO agent_data (
    computer_id, client_id, name, is_online, is_require_support,
    version, description, problem_description
)
VALUES (
    @computer_id, @client_id, @name, @is_online, @is_require_support,
    @version, @description, @problem_description
)",
                postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@computer_id", computerId);
                cmd.Parameters.AddWithValue("@client_id", clientId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@name", name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@is_online", isOnline);
                cmd.Parameters.AddWithValue("@is_require_support", isRequireSupport);
                cmd.Parameters.AddWithValue("@version", version);
                cmd.Parameters.AddWithValue("@description", description);
                cmd.Parameters.AddWithValue("@problem_description", problemDescription ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            postgres.CloseAll();
        }

        public static PostgresUsage SetupConnection()
        {
            try
            {
                return new PostgresUsage("Host=localhost;Username=postgres;Password=postgres;Database=management");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
        }

        public static void SetupConnection(PostgresUsage postgres)
        {
            try
            {
                postgres = new PostgresUsage("Host=localhost;Username=postgres;Password=postgres;Database=management");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static void CreateNewUser(PostgresUsage postgres, string username, string password)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO login(username, password) VALUES(@username, @password);";
                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("password", password);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in user creation :\n" + ex.ToString());
            }
        }

        public static void DeleteUser(PostgresUsage postgres, string username)
        {
            Console.WriteLine("Deleting user: " + username);
            try
            {
                string client_id = GetClientIDByUsername(postgres, username);
                var reader = postgres.GetOutputFromExecution("SELECT computer_id FROM connected_computer WHERE client_id = '" + client_id + "';");
                List<string> DatabaseNames = new List<string>();
                if (reader.HasRows)
                {
                    DatabaseNames.Add(reader.GetValue(0).ToString());
                    while (reader.Read())
                        DatabaseNames.Add(reader.GetValue(0).ToString());
                }
                reader.Close();

                foreach (string dbName in DatabaseNames)
                {
                    Console.WriteLine("deleting Agent Database: d" + dbName);
                    postgres.ExecuteWithOutOutput("DROP DATABASE IF EXISTS d" + dbName + ";");
                }
                postgres.ExecuteWithOutOutput("DELETE FROM connected_computer WHERE client_id = (SELECT client_id FROM login WHERE username = '" + username + "');");
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM login WHERE username = @username;";
                cmd.Parameters.AddWithValue("username", username);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in user deletion :\n" + ex.ToString());
            }
        }

        public static string GetClientIDByUsername(string userName)
        {
            PostgresUsage postgres = SetupConnection();
            var reader = postgres.GetOutputFromExecution("SELECT client_id FROM login WHERE username = '" + userName + "';");
            string res = reader.GetValue(0).ToString();
            Console.WriteLine("Client ID for user " + userName + " is: " + res);
            reader.Close();
            postgres.CloseAll();
            return res;
        }

        public static string GetClientIDByUsername(PostgresUsage postgres, string userName)
        {
            var reader = postgres.GetOutputFromExecution("SELECT client_id FROM login WHERE username = '" + userName + "';");
            string res = reader.GetValue(0).ToString();
            Console.WriteLine("Client ID for user " + userName + " is: " + res);
            reader.Close();
            return res;
        }

        public static void ConnectClientwithComputer(string client_id, string computerID)
        {
            PostgresUsage postgres = SetupConnection();
            NpgsqlCommand cmd = postgres.GetCmdObject();
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO connected_computer(client_id, computer_id) VALUES(@clientid, @computerid);";
            cmd.Parameters.AddWithValue("clientid", client_id);
            cmd.Parameters.AddWithValue("computerid", computerID);
            cmd.ExecuteNonQuery();
            postgres.CloseAll();
        }
    }

    public static class AgentDatabaseUsage
    {
        public static string DisconnectAgentFromUser(string computerId, string clientId)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            try
            {
                postgres.ExecuteWithOutOutput($"DELETE FROM agent_data WHERE computer_id = '{computerId}'");
                postgres.ExecuteWithOutOutput($"DELETE FROM connected_computer WHERE computer_id = '{computerId}'");
                postgres.ExecuteWithOutOutput($"DROP DATABASE d{computerId}");
                Console.WriteLine($"DisconnectAgentFromUser OK — agent {computerId} removed from client {clientId}");
                return "DISCONNECT_AGENT_OK";
            }
            catch (Exception ex)
            {
                Console.WriteLine("DisconnectAgentFromUser exception:\n" + ex);
                return "ERROR_" + ex.Message;
            }
            finally
            {
                postgres.CloseAll();
            }
        }
        public static string SetAgentSupport(string computerId, string problemDescription)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            try
            {
                using var cmd = new NpgsqlCommand(
                    "SELECT set_agent_support(@computer_id, @problem)",
                    postgres.GetConnection());

                cmd.Parameters.AddWithValue("@computer_id", computerId);
                cmd.Parameters.AddWithValue("@problem", problemDescription ?? "");

                string result = cmd.ExecuteScalar()?.ToString() ?? "SUPPORT_ERROR_null response";

                if (result.StartsWith("SUPPORT_ERROR_"))
                    Console.WriteLine("SetAgentSupport failed: " + result["SUPPORT_ERROR_".Length..]);
                else
                    Console.WriteLine($"SetAgentSupport OK — agent {computerId}");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("SetAgentSupport exception:\n" + ex);
                return "SUPPORT_ERROR_" + ex.Message;
            }
            finally
            {
                postgres.CloseAll();
            }
        }

        public static AgentListInfoo GetAgentsByClientId(string clientId)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            List<AgentSingleListInfoo> agentList = new List<AgentSingleListInfoo>();

            using (var cmd = new NpgsqlCommand(@"
SELECT 
    ad.computer_id,
    ad.client_id,
    ad.is_online,
    ad.is_require_support,
    ad.version,
    ad.name,
    ad.problem_description
FROM 
    agent_data ad
INNER JOIN 
    connected_computer cc ON ad.computer_id = cc.computer_id
WHERE 
    cc.client_id = @client_id
ORDER BY 
    ad.computer_id",
                postgres.GetConnection()))
            {
                cmd.Parameters.AddWithValue("@client_id", clientId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string computerId = reader.GetString(0);
                        string agentClientId = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        bool isOnline = reader.GetBoolean(2);
                        bool isRequireSupport = reader.GetBoolean(3);
                        string version = reader.GetString(4);
                        string name = reader.IsDBNull(5) ? "" : reader.GetString(5);
                        string problemDescription = reader.IsDBNull(6) ? "" : reader.GetString(6);

                        agentList.Add(new AgentSingleListInfoo(
                            computerId,
                            agentClientId,
                            isOnline,
                            isRequireSupport,
                            version,
                            name,
                            problemDescription
                        ));
                    }
                }
            }

            postgres.CloseAll();
            return new AgentListInfoo(agentList);
        }
        public static string ClearAgentSupport(string computerId)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            try
            {
                using var cmd = new NpgsqlCommand(
                    "SELECT clear_agent_support(@computer_id)",
                    postgres.GetConnection());

                cmd.Parameters.AddWithValue("@computer_id", computerId);

                string result = cmd.ExecuteScalar()?.ToString() ?? "SUPPORT_ERROR_null response";

                if (result.StartsWith("SUPPORT_ERROR_"))
                    Console.WriteLine("ClearAgentSupport failed: " + result["SUPPORT_ERROR_".Length..]);
                else
                    Console.WriteLine($"ClearAgentSupport OK — agent {computerId}");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ClearAgentSupport exception:\n" + ex);
                return "SUPPORT_ERROR_" + ex.Message;
            }
            finally
            {
                postgres.CloseAll();
            }
        }
        public static string GetClientIdIfValidLogin(string username, string password)
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            try
            {
                using (var cmd = new NpgsqlCommand(@"
SELECT 
    client_id 
FROM 
    login 
WHERE 
    username = @username 
    AND verify_password(@username, @password) = TRUE",
                    postgres.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    object result = cmd.ExecuteScalar();
                    return result == null ? null : result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during login:\n" + ex.ToString());
                return null;
            }
            finally
            {
                postgres.CloseAll();
            }
        }
        public static void SetAllAgentsOffline()
        {
            PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
            using (var cmd = new NpgsqlCommand(
                "UPDATE agent_data SET is_online = false",
                postgres.GetConnection()))
            {
                cmd.ExecuteNonQuery();
            }
            postgres.CloseAll();
        }
        public static void InsertCurrentWorkingProcesses(PostgresUsage postgres, List<string> ProcessNames, List<long> ProcessWorkingTime, List<int> Pids)
        {
            try
            {
                using (var transaction = postgres.GetConnection().BeginTransaction())
                {
                    using (var cmd = postgres.CreateCommand())
                    {
                        cmd.CommandText = "TRUNCATE TABLE system_info";
                        cmd.ExecuteNonQuery();
                        cmd.Transaction = transaction;

                        cmd.Parameters.Clear();
                        cmd.CommandText = "INSERT INTO system_info(process_name, working_time, pid) VALUES(@processname, @workingtime, @pid)";
                        cmd.Parameters.Add("processname", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("workingtime", NpgsqlTypes.NpgsqlDbType.Bigint);
                        cmd.Parameters.Add("pid", NpgsqlTypes.NpgsqlDbType.Integer);

                        for (int cnt = 0; cnt < ProcessNames.Count; cnt++)
                        {
                            try
                            {
                                cmd.Parameters["processname"].Value = ProcessNames[cnt];
                                cmd.Parameters["workingtime"].Value = ProcessWorkingTime[cnt];
                                cmd.Parameters["pid"].Value = Pids[cnt];
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Theres a problem with inserting one of the infos of the working process " + ex.ToString());
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Theres a problem with inserting the Current Working Processes " + ex.ToString());
            }
        }

        public static void InsertPasswordDump(PostgresUsage postgres, string[] Strings)
        {
            try
            {
                using (var transaction = postgres.GetConnection().BeginTransaction())
                {
                    using (var cmd = postgres.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "INSERT INTO password_dump(site, username, password) VALUES(@url, @username, @password)";
                        cmd.Parameters.Add("url", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("username", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("password", NpgsqlTypes.NpgsqlDbType.Varchar);

                        foreach (string str in Strings)
                        {
                            try
                            {
                                string[] split = str.Split(" ");
                                string url = split[0], email = split[1], password = split[2];
                                Console.WriteLine("url : " + url + " email : " + email + " password : " + password);
                                cmd.Parameters["url"].Value = url;
                                cmd.Parameters["username"].Value = email;
                                cmd.Parameters["password"].Value = password;
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Theres a problem with inserting one of the passwords : " + ex.ToString());
                            }
                        }
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Theres a problem in Password Inserting");
            }
        }

        public static void InsertHistoryBatch(PostgresUsage postgres, string condition, string browser, string profile, List<(string url, string title, DateTime visitTime)> entries)
        {
            if (entries == null || entries.Count == 0) { Console.WriteLine("No history entries to insert"); return; }
            try
            {
                using (var transaction = postgres.GetConnection().BeginTransaction())
                {
                    using (var cmd = postgres.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"INSERT INTO history_dump(condition, title, site, browser, profile, visit_time) 
                                            VALUES(@condition, @title, @site, @browser, @profile, @visit_time)";

                        cmd.Parameters.Add("condition", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("title", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("site", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("browser", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("profile", NpgsqlTypes.NpgsqlDbType.Varchar);
                        cmd.Parameters.Add("visit_time", NpgsqlTypes.NpgsqlDbType.Timestamp);

                        int inserted = 0, errors = 0;
                        foreach (var (url, title, visitTime) in entries)
                        {
                            try
                            {
                                cmd.Parameters["condition"].Value = string.IsNullOrWhiteSpace(condition) ? (object)DBNull.Value : condition;
                                cmd.Parameters["title"].Value = string.IsNullOrWhiteSpace(title) ? (object)DBNull.Value : (title.Length > 100 ? title[..100] : title);
                                cmd.Parameters["site"].Value = string.IsNullOrWhiteSpace(url) ? "unknown" : (url.Length > 32779 ? url[..32779] : url);
                                cmd.Parameters["browser"].Value = string.IsNullOrWhiteSpace(browser) ? "unknown" : (browser.Length > 20 ? browser[..20] : browser);
                                cmd.Parameters["profile"].Value = string.IsNullOrWhiteSpace(profile) ? "default" : (profile.Length > 30 ? profile[..30] : profile);
                                cmd.Parameters["visit_time"].Value = visitTime.ToLocalTime();
                                cmd.ExecuteNonQuery();
                                inserted++;
                                if (inserted % 1000 == 0) Console.WriteLine($"Progress: {inserted}/{entries.Count} entries inserted...");
                            }
                            catch (Exception ex1)
                            {
                                errors++;
                                if (errors <= 5) Console.WriteLine($" Error inserting entry #{inserted + errors}: {ex1.Message}");
                            }
                        }
                        transaction.Commit();
                        Console.WriteLine($"Inserted {inserted}/{entries.Count} history entries" + (errors > 0 ? $" ({errors} errors)" : ""));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in batch insert: {ex.Message}");
            }
        }

        public static void ClearCommandOutputLog(PostgresUsage postgres)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.CommandText = "TRUNCATE TABLE command_output_log";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Theres a error in clearing command output log : " + ex.Message);
            }
        }

        public static void InsertCommandOutputToLog(PostgresUsage postgres, int id, string commandOutput)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE command_output_log SET output = @output WHERE id = @id";
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("output", commandOutput);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Theres a error in adding command output to table : " + ex.Message);
            }
        }

        public static void InsertCommandToLog(PostgresUsage postgres, int id, string command)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO command_output_log(id,command) VALUES(@id,@command)";
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("command", command);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Parameters: id {id}, command, {command}");
                Console.WriteLine("Theres a error in adding command to table : " + ex.Message);
            }
        }

        public static void InsertScreenShot(PostgresUsage postgres, string condition, byte[] screenshot)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO screenshots(condition,file) VALUES(@condition,@screenshot)";
                cmd.Parameters.AddWithValue("condition", condition);
                cmd.Parameters.AddWithValue("screenshot", screenshot);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Theres an error in Inserting Screenshot: " + ex.ToString());
            }
        }

        public static void InsertKeyLogInterval(PostgresUsage postgres, string condition, string Interval)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO keylog(condition,key_interval) VALUES(@condition,@interval)";
                cmd.Parameters.AddWithValue("condition", condition);
                cmd.Parameters.AddWithValue("interval", Interval);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Theres an error in Inserting Keylog: " + ex.ToString());
            }
        }

        public static string GetLastRule(PostgresUsage postgres)
        {
            string rules = "";
            try
            {
                var reader = postgres.GetOutputFromExecution("SELECT rules FROM rules ORDER BY received_time DESC LIMIT 1;");
                if (reader.HasRows)
                    rules = reader.GetValue(0).ToString();
                else
                    Console.WriteLine("No rules found.");
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in rules reading :\n" + ex.ToString());
            }
            return rules;
        }

        public static void DeleteMessage(PostgresUsage postgres, string message)
        {
            Console.WriteLine("Deleting message: " + message);
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM messages WHERE message = @msg;";
                cmd.Parameters.AddWithValue("msg", message);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in message deletion :\n" + ex.ToString());
            }
        }

        public static void InsertMessage(PostgresUsage postgres, string message)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO messages(message) VALUES(@msg)";
                cmd.Parameters.AddWithValue("msg", message);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in message insertion :\n" + ex.ToString());
            }
        }

        public static void InsertMessage(PostgresUsage postgres, string condition, string message)
        {
            try
            {
                NpgsqlCommand cmd = postgres.GetCmdObject();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO messages(condition,message) VALUES(@conditon,@msg)";
                cmd.Parameters.AddWithValue("msg", message);
                cmd.Parameters.AddWithValue("conditon", condition);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in message insertion :\n" + ex.ToString());
            }
        }

        public static void PrintAllMessages(PostgresUsage postgres)
        {
            try
            {
                var reader = postgres.GetOutputFromExecution("SELECT message FROM messages;");
                if (reader.HasRows)
                {
                    Console.WriteLine(reader.GetValue(0));
                    while (reader.Read())
                        Console.WriteLine(reader.GetValue(0));
                }
                else
                {
                    Console.WriteLine("No messages found.");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("There's a problem in message reading :\n" + ex.ToString());
            }
        }
        private static void MigrateConditionColumnsToText(PostgresUsage postgres)
        {
            string[] tables = { "messages", "keylog", "history_dump", "screenshots" };
            foreach (string table in tables)
            {
                try
                {
                    // Check current data type
                    using var checkCmd = new NpgsqlCommand(@"
                        SELECT data_type FROM information_schema.columns
                        WHERE table_name = @tbl AND column_name = 'condition'",
                        postgres.GetConnection());
                    checkCmd.Parameters.AddWithValue("tbl", table);
                    var result = checkCmd.ExecuteScalar();

                    if (result != null && result.ToString() != "text")
                    {
                        using var alterCmd = new NpgsqlCommand(
                            $"ALTER TABLE {table} ALTER COLUMN condition TYPE TEXT",
                            postgres.GetConnection());
                        alterCmd.ExecuteNonQuery();
                        Console.WriteLine($"[Migration] {table}.condition widened to TEXT.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Migration] Could not migrate {table}.condition: {ex.Message}");
                }
            }
        }

        public static void CreateAgentDatabase(PostgresUsage postgres)
        {
            Console.WriteLine("Creating tables for new Agent Database...");
            postgres.ExecuteWithOutOutput("CREATE TABLE messages (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "condition TEXT," +
                "received_time timestamp default current_timestamp," +
                "message TEXT NOT NULL);");
            postgres.ExecuteWithOutOutput("CREATE TABLE history_dump (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "condition TEXT," +
                "title VARCHAR(100)," +
                "site VARCHAR(32779) NOT NULL," +
                "browser VARCHAR(20) NOT NULL," +
                "profile VARCHAR(30) NOT NULL," +
                "visit_time timestamp);");
            postgres.ExecuteWithOutOutput("CREATE TABLE screenshots (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "condition TEXT," +
                "received_time timestamp default current_timestamp," +
                "file BYTEA NOT NULL);");
            postgres.ExecuteWithOutOutput("CREATE TABLE rules (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "rules TEXT NOT NULL," +
                "received_time timestamp default current_timestamp);");
            postgres.ExecuteWithOutOutput("CREATE TABLE keylog (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "condition TEXT," +
                "received_time timestamp default current_timestamp," +
                "key_interval TEXT NOT NULL);");
            postgres.ExecuteWithOutOutput("CREATE TABLE password_dump (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "site VARCHAR(50) NOT NULL," +
                "username VARCHAR(30) NOT NULL," +
                "password VARCHAR(30) NOT NULL);");
            postgres.ExecuteWithOutOutput("CREATE TABLE system_info (" +
                "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                "process_name VARCHAR(100) NOT NULL," +
                "working_time BIGINT NOT NULL," +
                "pid INTEGER NOT NULL);");
            postgres.ExecuteWithOutOutput("CREATE TABLE command_output_log (" +
                "id BIGSERIAL NOT NULL UNIQUE," +
                "command TEXT NOT NULL," +
                "output TEXT);");
            postgres.ExecuteWithOutOutput("INSERT INTO rules(rules) VALUES('<rule><once>System.GetCurrentWorkingProcesses()</once></rule>')");
        }

        public static PostgresUsage SetupConnection(string database)
        {
            try
            {
                PostgresUsage postgres = new PostgresUsage(
                    $"Host=localhost;Username=postgres;Password=postgres;Database=d{database}");

                // ── Schema migration: widen condition columns if still VARCHAR(50) ──────
                // Databases created before this fix have condition VARCHAR(50) on all data
                // tables.  Rule conditions like "Browser.IsPrivateMode && Browser.CurrentSite
                // == \"BpvTv9A46Pl6Ent\"" exceed 50 chars and cause Npgsql error 22001
                // (value too long for type character varying(50)).  ALTER TYPE TEXT is a
                // metadata-only change in Postgres — no table rewrite, instant, safe to
                // run on every connect (the IF branch is skipped once already TEXT).
                MigrateConditionColumnsToText(postgres);

                return postgres;
            }
            catch (Exception ex)
            {
                if (ex.HResult == -2147467259)
                {
                    Console.WriteLine("No database exists. Creating new database for agent...");
                    ManagementDatabaseUsage.CreateDatabaseForAgent(database);

                    PostgresUsage postgres = null;
                    for (int i = 0; i < 10; i++)
                    {
                        try
                        {
                            Thread.Sleep(200);
                            postgres = new PostgresUsage(
                                $"Host=localhost;Username=postgres;Password=postgres;Database=d{database}");
                            break;
                        }
                        catch
                        {
                            Console.WriteLine($"Waiting for database to be ready... attempt {i + 1}/10");
                        }
                    }

                    if (postgres == null)
                    {
                        Console.WriteLine("Failed to connect to newly created agent database after 10 attempts.");
                        return null;
                    }

                    try
                    {
                        CreateAgentDatabase(postgres);
                    }
                    catch (Exception createEx)
                    {
                        Console.WriteLine("Failed to initialize agent database tables:\n" + createEx.ToString());
                        postgres.CloseAll();
                        return null;
                    }

                    return postgres;
                }
                else
                {
                    Console.WriteLine("There's a problem connecting to Agent Database:\n" + ex.ToString());
                    return null;
                }
            }
        }
    }

    public class PostgresUsage
    {
        private NpgsqlConnection conn;
        private NpgsqlCommand cmd = new NpgsqlCommand();
        private NpgsqlDataReader dataReader;

        public PostgresUsage(string connStr)
        {
            conn = new NpgsqlConnection(connStr);
            SetupCmdAndOpenConn();
        }

        public PostgresUsage(NpgsqlConnection conn)
        {
            this.conn = conn;
            SetupCmdAndOpenConn();
        }

        public void Reconnect(string connStr)
        {
            conn = new NpgsqlConnection(connStr);
            SetupCmdAndOpenConn();
        }

        public NpgsqlConnection GetConnection() { return conn; }

        private void SetupCmdAndOpenConn()
        {
            conn.Open();
            cmd.CommandType = CommandType.Text;
            cmd.Connection = conn;
        }

        public NpgsqlCommand GetCmdObject() { return cmd; }

        public NpgsqlCommand CreateCommand()
        {
            var newCmd = new NpgsqlCommand();
            newCmd.Connection = conn;
            newCmd.CommandType = CommandType.Text;
            return newCmd;
        }

        public NpgsqlDataReader GetOutputFromExecution(string SQLCommand)
        {
            cmd.CommandText = SQLCommand;
            dataReader = cmd.ExecuteReader();
            dataReader.Read();
            return dataReader;
        }

        public void ExecuteWithOutOutput(string SQLCommand)
        {
            cmd.CommandText = SQLCommand;
            cmd.ExecuteNonQuery();
        }

        public void CloseAll()
        {
            if (dataReader != null)
                dataReader.Close();
            conn.Close();
        }
    }
}