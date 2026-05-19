using ServerConfig;
using Crypto;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using HandleCommandProtoBufMSG;
using Network;
using Npgsql;
using Npgsql.PostgresTypes;
using Npgsql.Replication.PgOutput.Messages;
using PostgresUsageClass;
using Serialize_Protobuf_Management;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using UsingProtobuf;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Program
{
    public static string NewstVersion = "V1.1";
    public static string NewstClientVersion = "V1.1"; // bump to force client updates
    public static Dictionary<string, (string, string)> OpenedAuthenticatedSessions = new Dictionary<string, (string, string)>();
    private static string GenerateRandomString()
    {
        Random rand = new Random();
        string str = string.Empty;
        for (int i = 0; i < 32; i++)
        {

            // Generating a random number.
            int randValue = rand.Next(0, 26);

            // Generating random character by converting
            // the random number into character.
            char letter = Convert.ToChar(randValue + 65);

            // Appending the letter to string.
            str = str + letter;
        }
        return str;
    }
    public static Dictionary<string, Net> AgentIDAndItsSocket = new Dictionary<string, Net>();
    public static void AdminManagmentThread()
    {
        string SpecialSessionID = GenerateRandomString();
        Console.WriteLine("Admin Session ID: " + SpecialSessionID);
        ClientRSA clientRSAA = new ClientRSA();
        //clientRSA.MakeFolderForKeys("keys");
        clientRSAA.SetPrivateKeyFromFile("keys/server_private_key.pem");
        Console.WriteLine(clientRSAA.GetPrivateKey());
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        socket.Bind(new IPEndPoint(0, Protocol.Settings.NetworkSettings.AdministrationPort));
        while (true)
        {
            try
            {
                socket.Listen(1);
                Socket sock = socket.Accept();
                byte[] MSG = new byte[1024];
                int len = sock.Receive(MSG);
                Array.Resize(ref MSG, len);
                MessageFormating MF = new MessageFormating();
                MSG = clientRSAA.DecryptData(MSG);
                Console.WriteLine(Encoding.UTF8.GetString(MSG));
                if (Encoding.UTF8.GetString(MSG) != MF.ConvertToServerReadableMessage(SpecialSessionID))
                {
                    Console.WriteLine("Admin failed to provide correct session ID. Closing connection.");
                    sock.Close();
                }
                else
                {
                    Console.WriteLine("Admin connected.");
                    SymmetricKey symmetricKey = new SymmetricKey(Encoding.UTF8.GetBytes(SpecialSessionID));
                    sock.Send(symmetricKey.Encrypt(Encoding.UTF8.GetBytes("Session ID accepted")));
                    Net net = new Net(sock, symmetricKey);
                    while (true)
                    {
                        if (net.IsOnline())
                        {
                            string login_attempt = net.ReceiveDecryptedMessageToString();
                            if (login_attempt.Contains("LOGIN"))
                            {
                                string[] spliter = login_attempt.Split(Protocol.Delimiters.Program);
                                if (spliter[1] == AppConfig.AdminUsername && spliter[2] == AppConfig.AdminPassword)
                                {
                                    Console.WriteLine("Admin logged in successfully.");
                                    net.SendEncryptedStringToServer("LOGIN_SUCCESS");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Admin login attempt failed. Username " + spliter[1] + " Password " + spliter[2]);
                                    net.SendEncryptedStringToServer("LOGIN_FAILED");
                                }
                            }
                        }
                        else { break; }
                    }
                    PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
                    //(int users, int agents) = GetUserAndAgentCount(postgres);
                    //net.SendEncryptedStringToServer("OVERALL_STATUS" + Protocol.Delimiters.Program + NewstVersion + Protocol.Delimiters.Program + users + Protocol.Delimiters.Program + agents);
                    while (true)
                    {
                        if (net.IsOnline())
                        {
                            string Request = net.ReceiveDecryptedMessageToString();
                            string[] RequestSplited = Request.Split(Protocol.Delimiters.Program);
                            switch (RequestSplited[0])
                            {
                                case "GIVE_STARTUP_INFO":
                                    (int users, int agents) = PostgresAdminManagementUsage.GetUserAndAgentCount(postgres);
                                    net.SendEncryptedStringToServer("OVERALL_STATUS" + Protocol.Delimiters.Program + NewstVersion + Protocol.Delimiters.Program + users + Protocol.Delimiters.Program + agents);
                                    net.SendEncryptedStringToServer(PostgresAdminManagementUsage.GetAllUserAndTheAmoutOfAgentsConnected(postgres));

                                    //net.SendHeavyEncryptedMessageFromBytes(Encod PostgresAdminManagementUsage.GetAllUserAndTheAmoutOfAgentsConnected(postgres))
                                    break;
                                case "GIVE_BASIC_USER_INFO":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetBasicInfoById(postgres, RequestSplited[1]));
                                    break;
                                case "GIVE_AGENT_LIST_INFO":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllAgents(postgres).ToByteArray());
                                    break;
                                case "GIVE_AGENT_INFO":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAgentByComputerId(RequestSplited[1]).ToByteArray());
                                    break;
                                case "GIVE_AGENT_CURRENT_RULE":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetLastRule(RequestSplited[1]).ToByteArray());
                                    break;
                                case "GIVE_ALL":
                                    switch (RequestSplited[2])
                                    {
                                        case "MESSAGES":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllMessages(RequestSplited[1]).ToByteArray());
                                            break;
                                        case "KEYLOG":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllKeylogIntervals(RequestSplited[1]).ToByteArray());
                                            break;
                                        case "PROCESS":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllProcessInfo(RequestSplited[1]).ToByteArray());
                                            break;
                                        case "HISTORYDUMP":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllHistoryDumps(RequestSplited[1]).ToByteArray());
                                            break;
                                        case "PASSWORDDUMP":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllPasswordDumps(RequestSplited[1]).ToByteArray());
                                            break;
                                        case "SCREENSHOTS":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllScreenshots(RequestSplited[1]).ToByteArray());
                                            break;
                                        case "COMMANDS":
                                            net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetCommandOutputs(RequestSplited[1]).ToByteArray());
                                            break;

                                    }
                                    break;
                                case "ADD_CONNECTED_COMPUTER":
                                    PostgresAdminManagementUsage.AddComputerToUser(postgres, RequestSplited[1], RequestSplited[2]);
                                    break;
                                case "CHANGE_AGENT_CLIENT_ID":
                                    PostgresAdminManagementUsage.ChangeComputerClientId(postgres, RequestSplited[1], RequestSplited[2]);
                                    break;
                                case "DELETE_MESSAGE":
                                    PostgresAdminManagementUsage.DeleteMessageById(RequestSplited[1], long.Parse(RequestSplited[2]));
                                    break;
                                case "REMOVE_CONNECTED_COMPUTER":
                                    PostgresAdminManagementUsage.DeleteComputerById(postgres, RequestSplited[1], RequestSplited[2]);
                                    break;
                                case "INCOMING_MESSAGE":
                                    int size = int.Parse(net.ReceiveDecryptedMessageToString());
                                    byte[] data = net.ReceiveDecryptedMessageToBytes(size);
                                    switch (RequestSplited[1])
                                    {
                                        case "CHANGE_USER_INFO":
                                            PostgresAdminManagementUsage.ChangeTheUserInfo(new ChangeUserInfoo(data), RequestSplited[2]);
                                            break;
                                        case "ADD_LAST_RULE":
                                            PostgresAdminManagementUsage.AddRule(RequestSplited[2], new AgentSingleRuleo(data).GetRule());
                                            break;
                                        case "SEND_COMMAND_TO_AGENT":
                                            PostgresAdminManagementUsage.SendCommandToAgent(RequestSplited[2], Encoding.UTF8.GetString(data), AgentIDAndItsSocket);
                                            break;
                                    }
                                    break;
                                default:
                                    Console.WriteLine("Got Invalid Command : " + Request);
                                    break;
                            }
                        }
                        else { break; }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong with AdminManagement\n" + ex.ToString());
            }
        }
    }
    public async Task HandleMulipleInstallerConnections()
    {
        // Testing puposes for now

        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        socket.Bind(new IPEndPoint(0, Protocol.Settings.NetworkSettings.InstallerPort));
        while (true)
        {
            try
            {
                socket.Listen(1);
                Socket sock = socket.Accept();
                Task.Run(() => InstallerAndConnectorToAgent(sock, OpenedAuthenticatedSessions));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong with one of the installer connections\n" + ex.ToString());
            }
        }
    }
    public static void InstallerAndConnectorToAgent(Socket sock, Dictionary<string, (string, string)> OpenedAuthenticatedSessions)
    {

        Net net = new Net(sock, ClientRSA.ManageAndGetSymmetricKeyExchange(sock));
        while (net.IsOnline())
        {
            string[] spliter = net.ReceiveDecryptedMessageToString().Split(Protocol.Delimiters.Program);
            if (spliter[0] == "CONFIRM_CONNECTION_FOR_INSTALLER")
            {
                Console.WriteLine("Received connection for installer with connection code: " + spliter[1]);
                if (OpenedAuthenticatedSessions.ContainsKey(spliter[1]))
                {
                    net.SendEncryptedStringToServer("CONFIRM_CONNECTION");
                    string connection_code = spliter[1];
                    spliter = net.ReceiveDecryptedMessageToString().Split(Protocol.Delimiters.Program);
                    if (spliter[0] == "CONFIRM_SPECIAL_ID_FOR_INSTALLER")
                    {
                        Console.WriteLine(spliter[0]);
                        if (spliter[1] == OpenedAuthenticatedSessions[connection_code].Item1)
                        {
                            Console.WriteLine(spliter[1]);
                            net.SendEncryptedStringToServer("CONFIRM_SPECIAL_ID");
                            spliter = net.ReceiveDecryptedMessageToString().Split(Protocol.Delimiters.Program);
                            if (spliter[0] == "CONNECT_COMPUTER_ID_TO_SPECIAL")
                            {
                                string computerId = spliter[1].ToLower();
                                try
                                {
                                    ManagementDatabaseUsage.CreateDatabaseForAgent(computerId);
                                    PostgresUsage test = AgentDatabaseUsage.SetupConnection(computerId);
                                    AgentDatabaseUsage.CreateAgentDatabase(test);
                                    test.CloseAll();
                                    ManagementDatabaseUsage.ConnectClientwithComputer(OpenedAuthenticatedSessions[connection_code].Item1, computerId);
                                    Console.WriteLine($"{OpenedAuthenticatedSessions[connection_code].Item1} {OpenedAuthenticatedSessions[connection_code].Item2}");
                                    ManagementDatabaseUsage.InsertAgentData(computerId, OpenedAuthenticatedSessions[connection_code].Item1, OpenedAuthenticatedSessions[connection_code].Item2, false, false, NewstVersion, "", "");
                                    Console.WriteLine("Computer ID " + computerId + " connected to user " + OpenedAuthenticatedSessions[connection_code] + " in database successfully.");
                                    net.SendEncryptedStringToServer("CONFIRM_CONNECTION");
                                    SendNewestAgentFile(net);
                                    OpenedAuthenticatedSessions.Remove(connection_code);
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine("Failed to connect computer ID to user in database.\n" + ex.ToString());
                                    net.SendEncryptedStringToServer("FAILED_TO_CONNECT");
                                    PostgresUsage manager = ManagementDatabaseUsage.SetupConnection();
                                    manager.ExecuteWithOutOutput($"DELETE FROM agent_data WHERE computer_id = '{computerId}'");
                                    manager.ExecuteWithOutOutput($"DELETE FROM connected_computer WHERE computer_id = '{computerId}'");
                                    manager.ExecuteWithOutOutput($"DROP DATABASE d{computerId}");
                                    manager.CloseAll();
                                    break;
                                }
                            }
                            else
                            {
                                net.SendEncryptedStringToServer("INVALID_REQUEST");
                                break;
                            }
                        }
                        else
                        {
                            net.SendEncryptedStringToServer("INVALID_SPECIAL_ID");
                            break;
                        }
                    }
                    else
                    {
                        if (spliter[0] == "DECLINE_CONNECTION_FOR_INSTALLER")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Received connection for installer with invalid connection code. Closing connection.");
                            net.SendEncryptedStringToServer("INVALID_CONNECTION_CODE");
                        }
                    }
                }
                else
                {
                    net.SendEncryptedStringToServer("INCORRECT_CONNECTION_FOR_INSTALLER");
                }
            }
        }
    }
    public async Task HandleMulitpleAgentConnectionsToServer()
    {
        try
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            socket.Bind(new IPEndPoint(0, Protocol.Settings.NetworkSettings.DefaultServerPort));
            while (true)
            {
                try
                {
                    socket.Listen(1);
                    Socket sock = socket.Accept();
                    Task.Run(() => ServerFunction(sock));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong with one of the connections\n" + ex.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Something went wrong with the main server socket\n" + ex.ToString());
        }
    }
    public async Task HandleMulitpleClientConnection()
    {
        try
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            socket.Bind(new IPEndPoint(0, Protocol.Settings.NetworkSettings.ClientPort));
            while (true)
            {
                try
                {
                    socket.Listen(1);
                    Socket sock = socket.Accept();
                    Task.Run(() => ClientConnectionFunction(sock));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong with one of the client's connections\n" + ex.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Something went wrong with the client connection socket\n" + ex.ToString());
        }
    }
    // Add this method to AgentDatabaseUsage

    // Replace the existing GetAgentOutputCounts in Program.cs with this:
    // Add to AgentDatabaseUsage — runs inside the per-agent database (d{computerId})

    // Replace GetRuleHits in Program.cs with this corrected version

    public static AgentMultipleRuleHitso GetRuleHits(string computerId)
    {
        PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(computerId);
        var hits = new List<AgentSingleRuleHito>();

        // If SetupConnection returned null (Postgres unreachable or DB missing) we must
        // return a safe empty result immediately.  We must NOT call postgres.CloseAll()
        // on a null reference — that throws a second NullReferenceException inside the
        // finally block which is unhandled, kills the server's client-handling task,
        // and leaves the client waiting forever for a heavy message that was never sent.
        if (postgres == null)
        {
            Console.WriteLine($"GetRuleHits [{computerId}]: database connection unavailable — returning empty result.");
            return new AgentMultipleRuleHitso(hits);
        }

        try
        {
            // First: check what's actually in each table
            string[] tables = { "messages", "keylog", "history_dump", "screenshots" };
            foreach (var table in tables)
            {
                try
                {
                    using var countCmd = new NpgsqlCommand($"SELECT COUNT(*), COUNT(condition) FROM {table}", postgres.GetConnection());
                    using var r = countCmd.ExecuteReader();
                    if (r.Read())
                        Console.WriteLine($"GetRuleHits [{computerId}] {table}: total={r.GetInt64(0)}, non-null condition={r.GetInt64(1)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetRuleHits [{computerId}] {table} error: {ex.Message}");
                }
            }

            using var cmd = new NpgsqlCommand(@"
SELECT condition, COUNT(*) AS hits
FROM (
    SELECT condition FROM messages     WHERE condition IS NOT NULL AND condition <> ''
    UNION ALL
    SELECT condition FROM keylog       WHERE condition IS NOT NULL AND condition <> ''
    UNION ALL
    SELECT condition FROM history_dump WHERE condition IS NOT NULL AND condition <> ''
    UNION ALL
    SELECT condition FROM screenshots  WHERE condition IS NOT NULL AND condition <> ''
) AS all_conditions
GROUP BY condition
ORDER BY hits DESC",
                postgres.GetConnection());

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string condition = reader.GetString(0);
                int count = (int)reader.GetInt64(1);
                Console.WriteLine($"GetRuleHits [{computerId}] hit: condition='{condition}' count={count}");
                hits.Add(new AgentSingleRuleHito(condition, count));
            }

            Console.WriteLine($"GetRuleHits [{computerId}] total rule hits returned: {hits.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetRuleHits error for {computerId}: {ex.Message}\n{ex.StackTrace}");
        }
        finally
        {
            postgres?.CloseAll();   // null-conditional: safe even if postgres is null
        }

        return new AgentMultipleRuleHitso(hits);
    }
    public static AgentSingleOutputCountero GetAgentOutputCounts(string computerId)
    {
        PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(computerId);

        // Same null-guard as GetRuleHits: a null postgres means Postgres is unreachable.
        // Return fallback counts immediately rather than letting the finally throw an
        // unhandled NullReferenceException that would kill the server's client task.
        if (postgres == null)
        {
            Console.WriteLine($"GetAgentOutputCounts [{computerId}]: database connection unavailable — returning fallback counts.");
            return new AgentSingleOutputCountero(0, 0, 0, 0, 0);
        }

        try
        {
            using var cmd = new NpgsqlCommand(@"
SELECT
    (SELECT COUNT(*) FROM messages)     AS message_count,
    (SELECT COUNT(*) FROM keylog)       AS keylog_count,
    (SELECT COUNT(*) FROM history_dump) AS history_dump_count,
    (SELECT COUNT(*) FROM system_info)  AS process_info_count,
    (SELECT COUNT(*) FROM screenshots)  AS screenshot_count",
                postgres.GetConnection());

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var result = new AgentSingleOutputCountero(
                    (int)reader.GetInt64(0),
                    (int)reader.GetInt64(1),
                    (int)reader.GetInt64(2),
                    (int)reader.GetInt64(3),
                    (int)reader.GetInt64(4));
                Console.WriteLine($"GetAgentOutputCounts [{computerId}]: messages={result.GetMessageCount()} keylogs={result.GetKeylogCount()} history={result.GetHistoryDumpCount()} processes={result.GetProcessInfoCount()} screenshots={result.GetScreenshotCount()}");
                return result;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetAgentOutputCounts error for {computerId}: {ex.Message}");
        }
        finally
        {
            postgres?.CloseAll();   // null-conditional: safe even if postgres is null
        }

        return new AgentSingleOutputCountero(0, 0, 0, 0, 0);
    }
    public static string GenerateConnectionCode(string client_id, string agentName)
    {
        string code = GenerateRandomString();
        Console.WriteLine("Generated Connection Code: " + code);
        OpenedAuthenticatedSessions.Add(code, (client_id, agentName));
        return code;
    }
    public static void DismissRuleHit(string computerId, string condition)
    {
        PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(computerId);
        try
        {
            string[] tables = { "messages", "keylog", "history_dump", "screenshots" };
            foreach (var table in tables)
            {
                try
                {
                    using var cmd = new NpgsqlCommand(
                        $"UPDATE {table} SET condition = '' WHERE condition = @condition",
                        postgres.GetConnection());
                    cmd.Parameters.AddWithValue("@condition", condition);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        Console.WriteLine($"DismissRuleHit [{computerId}] cleared {rows} rows in {table} for condition: {condition}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"DismissRuleHit [{computerId}] {table} error: {ex.Message}");
                }
            }
        }
        finally
        {
            postgres.CloseAll();
        }
    }
    public static void ClientConnectionFunction(Socket sock)
    {
        string client_id = "";
        Net net = new Net(sock, ClientRSA.ManageAndGetSymmetricKeyExchange(sock));
        bool IsInMain = false;

        // ── Client version gate ───────────────────────────────────────────────
        // Mirrors the agent version check in ServerFunction().
        // The client sends:  "Hello Server!\nClient Version is V1.1"
        // The server compares the version against NewstClientVersion and replies
        // VERSION_OK or VERSION_OUTDATED before any login is attempted.
        string clientHello = net.ReceiveDecryptedMessageToString();
        string clientVersion = clientHello.Split("is ")[1].Trim();
        Console.WriteLine($"[ClientVersionGate] Client version: {clientVersion}  (current: {NewstClientVersion})");

        if (clientVersion != NewstClientVersion)
        {
            Console.WriteLine("[ClientVersionGate] Outdated — entering restricted update loop.");
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.VersionCheck.Outdated);

            // Restricted loop: only update or disconnect allowed
            while (net.IsOnline())
            {
                string req = net.ReceiveDecryptedMessageToString();
                if (string.IsNullOrEmpty(req)) break;

                string cmd = req.Split(Protocol.Delimiters.Program)[0];
                if (cmd == Protocol.FunctionalMessages.ClientUpdate.CheckForUpdate)
                    HandleClientUpdateRequest(net);
                else if (cmd == "DISCONNECT")
                    return;
            }

            sock.Close();
            return;
        }

        // Client is current — proceed
        net.SendEncryptedStringToServer(Protocol.FunctionalMessages.VersionCheck.Ok);
        try
        {
            while (net.IsOnline())
            {
                string MSG = net.ReceiveDecryptedMessageToString();
                Console.WriteLine("Received Message: " + MSG);
                string[] spliter = MSG.Split(Protocol.Delimiters.Program);
                if (IsInMain)
                {
                    switch (spliter[0])
                    {
                        case "INCOMING_MESSAGE":
                            byte[] data = net.ReceiveHeavyDecryptedMessageToBytes();
                            Console.WriteLine(data.Length);
                            switch (spliter[1])
                            {
                                case "CHANGE_USER_INFO":
                                    PostgresAdminManagementUsage.ChangeTheUserInfo(new ChangeUserInfoo(data), spliter[2]);
                                    break;
                                case "ADD_LAST_RULE":
                                    PostgresAdminManagementUsage.AddRule(spliter[2], new AgentSingleRuleo(data).GetRule());
                                    PostgresAdminManagementUsage.SendCommandToAgent(spliter[2], "Agent:Restart", AgentIDAndItsSocket);
                                    net.SendEncryptedStringToServer("ADD_RULE_OK");
                                    break;

                            }
                            break;
                        case "DISMISS_RULE_HIT":
                            DismissRuleHit(spliter[1], spliter[2]);
                            break;
                        case "GIVE_ALL_MESSAGE_COUNTER":
                            // Each send is individually guarded.  If one throws the other is
                            // still sent, so the client never hangs waiting for a message that
                            // was silently dropped by a server-side exception.
                            try { net.SendHeavyEncryptedMessageFromBytes(GetAgentOutputCounts(spliter[1]).ToByteArray()); }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"GIVE_ALL_MESSAGE_COUNTER counts send error: {ex.Message}");
                                net.SendHeavyEncryptedMessageFromBytes(new AgentSingleOutputCountero(0, 0, 0, 0, 0).ToByteArray());
                            }
                            try { net.SendHeavyEncryptedMessageFromBytes(GetRuleHits(spliter[1]).ToByteArray()); }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"GIVE_ALL_MESSAGE_COUNTER rule-hits send error: {ex.Message}");
                                net.SendHeavyEncryptedMessageFromBytes(new AgentMultipleRuleHitso(new List<AgentSingleRuleHito>()).ToByteArray());
                            }
                            break;
                        case "GIVE_AGENT_INFO":
                            // Used by AgentDetailForm's overview auto-refresh timer (RefreshOverviewFromServer).
                            // Without this case the switch falls through silently, the server loops back
                            // to ReceiveDecryptedMessageToString, and the client hangs forever holding
                            // _netLock. Every tab click after the first 5-second timer tick would then
                            // block on _netLock and show "Loading..." permanently.
                            try
                            {
                                var agentInfo = PostgresAdminManagementUsage.GetAgentByComputerId(spliter[1]);
                                net.SendHeavyEncryptedMessageFromBytes(agentInfo.ToByteArray());
                            }
                            catch
                            {
                                net.SendHeavyEncryptedMessageFromBytes(Array.Empty<byte>());
                            }
                            break;
                        case "DELETE_MESSAGE":
                            // Used by the Messages tab delete button. Same issue — client calls
                            // ReceiveDecryptedMessageToString() after sending and would hang if missing.
                            try
                            {
                                PostgresAdminManagementUsage.DeleteMessageById(spliter[1], long.Parse(spliter[2]));
                                net.SendEncryptedStringToServer("DELETE_OK");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"DELETE_MESSAGE error: {ex.Message}");
                                net.SendEncryptedStringToServer("DELETE_ERROR");
                            }
                            break;
                        case "GIVE_AGENT_CURRENT_RULE":
                            var lastRule = PostgresAdminManagementUsage.GetLastRule(spliter[1]);
                            byte[] ruleBytes = lastRule != null
                                ? lastRule.ToByteArray()
                                : new AgentSingleRuleo("0", "", DateTime.UtcNow).ToByteArray();
                            net.SendHeavyEncryptedMessageFromBytes(ruleBytes);
                            break;

                        case "GIVE_ALL":
                            switch (spliter[2])
                            {
                                case "MESSAGES":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllMessages(spliter[1]).ToByteArray());
                                    break;
                                case "KEYLOG":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllKeylogIntervals(spliter[1]).ToByteArray());
                                    break;
                                case "PROCESS":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllProcessInfo(spliter[1]).ToByteArray());
                                    break;
                                case "HISTORYDUMP":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllHistoryDumps(spliter[1]).ToByteArray());
                                    break;
                                case "PASSWORDDUMP":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllPasswordDumps(spliter[1]).ToByteArray());
                                    break;
                                case "SCREENSHOTS":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetAllScreenshots(spliter[1]).ToByteArray());
                                    break;
                                case "COMMANDS":
                                    net.SendHeavyEncryptedMessageFromBytes(PostgresAdminManagementUsage.GetCommandOutputs(spliter[1]).ToByteArray());
                                    break;

                            }
                            break;
                        case "DISCONNECT":
                            Console.WriteLine("The Client has disconnected from the server");
                            break;
                        case "DISCONNECT_AGENT":
                            string disconnectResult = DisconnectAgentFromUser(spliter[1], client_id);
                            net.SendEncryptedStringToServer(disconnectResult);
                            break;
                        case "GENERATE_CONNECTION_CODE":
                            net.SendEncryptedStringToServer(GenerateConnectionCode(client_id, spliter[1]));
                            break;
                        case "CLEAR_SUPPORT":
                            string status = ClearAgentSupport(spliter[1]);
                            if (status == "OK")
                                net.SendEncryptedStringToServer("SUPPORT_OK");
                            else
                                net.SendEncryptedStringToServer(status);
                            break;
                        case "GET_AGENT_LIST":
                            AgentListInfoo list = GetAgentsByClientId(client_id);
                            net.SendHeavyEncryptedMessageFromBytes(list.ToByteArray()); // send it!
                            net.ReceiveDecryptedMessageToString();
                            break;
                        case Protocol.FunctionalMessages.ClientUpdate.CheckForUpdate:
                            HandleClientUpdateRequest(net);
                            break;
                        case "SUPPORT_REQUEST":
                            bool GotBroken = false;
                            foreach (string computer_id in spliter[3].Split(','))
                            {
                                string result = SetAgentSupport(computer_id, spliter[2]);
                                if (result != "OK")
                                {
                                    net.SendEncryptedStringToServer(result);
                                    GotBroken = true;
                                    break;
                                }
                            }
                            if (!GotBroken)
                                net.SendEncryptedStringToServer("SUPPORT_OK");
                            break;
                    }
                }
                else
                {
                    switch (spliter[0])
                    {
                        case "LOGIN_REQUEST":
                            client_id = GetClientIdIfValidLogin(spliter[1], spliter[2]);
                            if (client_id != null)
                            {
                                net.SendEncryptedStringToServer("LOGIN_SUCCESS");
                                bool got_agent_list = false;
                                for (int i = 0; i < 3; i++)
                                {
                                    AgentListInfoo list = GetAgentsByClientId(client_id);
                                    net.SendHeavyEncryptedMessageFromBytes(list.ToByteArray());
                                    string ack = net.ReceiveDecryptedMessageToString();
                                    if (ack == "GOT_AGENT_LIST")
                                    {
                                        net.SendEncryptedStringToServer(client_id);
                                        got_agent_list = true;
                                        IsInMain = true;
                                        break;
                                    }
                                    Thread.Sleep(1000);
                                }
                                if (!got_agent_list)
                                {
                                    Console.WriteLine("The agent cannot get the agent list");
                                    sock.Close();
                                }
                            }
                            else
                            {
                                net.SendEncryptedStringToServer("LOGIN_FAILED");
                            }
                            break;
                        case "REGISTER_REQUEST":
                            string regUsername = spliter.Length > 1 ? spliter[1] : "";
                            string regPassword = spliter.Length > 2 ? spliter[2] : "";
                            string regFirstName = spliter.Length > 3 ? spliter[3] : "";
                            string regLastName = spliter.Length > 4 ? spliter[4] : "";
                            string regDescription = spliter.Length > 5 ? spliter[5] : "";

                            Console.WriteLine($"Username: {regUsername} \nPassword: {regPassword} \nFirstName: {regFirstName} \nLastName: {regLastName} \nDescription: {regDescription}");

                            if (string.IsNullOrWhiteSpace(regUsername) || regUsername.Length < 3 || !System.Text.RegularExpressions.Regex.IsMatch(regUsername, @"^[a-zA-Z0-9_]+$"))
                            {
                                net.SendEncryptedStringToServer("INVALID_USERNAME");
                                continue;
                            }

                            string registerResult = /*ManagementDatabaseUsage.*/RegisterUser(
                                regUsername, regPassword, regFirstName, regLastName, regDescription);

                            // Forward the stored procedure's return value directly to the client
                            // ("REGISTER_SUCCESS", "USERNAME_TAKEN", or "REGISTER_ERROR_...")
                            net.SendEncryptedStringToServer(registerResult);
                            break;
                        default:
                            Console.WriteLine("Received invalid message from client: " + MSG);
                            net.SendEncryptedStringToServer("INVALID_MESSAGE");
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ClientConnection] Client disconnected unexpectedly: {ex.Message}");
        }
        finally
        {
            sock.Close();
        }
    }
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
    public static string RegisterUser(
    string username,
    string password,
    string firstName = "",
    string lastName = "",
    string description = "")
    {
        PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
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
    public static void SetupServer()
    {
        SetAllAgentsOffline();
    }
    private static void Main(string[] args)
    {
        SetupServer();
        Thread t = new Thread(() => AdminManagmentThread());
        t.IsBackground = true;
        t.Start();
        Thread tt = new Thread(() => CheckIfAgentsOnlineThread());
        tt.IsBackground = true;
        tt.Start();
        Task.Run(() => new Program().HandleMulipleInstallerConnections());
        Task.Run(() => new Program().HandleMulitpleClientConnection());
        Task.Run(() => new Program().HandleMulitpleAgentConnectionsToServer()).Wait();
    }
    public static void CheckIfAgentsOnlineThread()
    {
        while (true)
        {
            List<string> AgentsToRemove = new List<string>();
            foreach (var agent in AgentIDAndItsSocket)
            {
                if (!agent.Value.IsOnline())
                {
                    SetAgentOffline(agent.Key);
                    AgentsToRemove.Add(agent.Key);
                }
                else
                {
                    SetAgentOnline(agent.Key);
                }
            }
            foreach (var agentId in AgentsToRemove)
            {
                AgentIDAndItsSocket.Remove(agentId);
            }
            Thread.Sleep(5000);
        }
    }
    public static void SetAgentOnline(string computerId)
    {
        PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
        using (var cmd = new NpgsqlCommand(
            "UPDATE agent_data SET is_online = true WHERE computer_id = @computer_id",
            postgres.GetConnection()))
        {
            cmd.Parameters.AddWithValue("@computer_id", computerId);
            cmd.ExecuteNonQuery();
            postgres.CloseAll();
        }
    }
    public static void SetAgentOffline(string computerId)
    {
        PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
        using (var cmd = new NpgsqlCommand(
            "UPDATE agent_data SET is_online = false WHERE computer_id = @computer_id",
            postgres.GetConnection()))
        {
            cmd.Parameters.AddWithValue("@computer_id", computerId);
            cmd.ExecuteNonQuery();
            postgres.CloseAll();
        }
    }
    public static void ServerFunction(Socket sock, byte[] oldKey = null)
    {
        string NewstVersion = "V1.1";


        Console.WriteLine("Starting Server..."); // receive any connection
        byte[] key = ClientRSA.ManageAndGetSymmetricKeyExchange(sock);
        if (key != null)
        {
            Net net = new Net(sock, key);

            string MSG = net.ReceiveDecryptedMessageToString();
            Console.WriteLine("Received Message: " + MSG);
            string AgentVersion = MSG.Split("is ")[1].Split(" ")[0];
            string ComputerId = MSG.Split("Computer ID: ")[1].ToLower();
            Console.WriteLine("Computer ID is: " + ComputerId);
            Console.WriteLine("Agent Version is: " + AgentVersion);
            if (ManagementDatabaseUsage.ComputerIdExists(ComputerId))
            {
                if (AgentVersion == NewstVersion)
                {
                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
                    Console.WriteLine("Agent is up to date.");
                    MSG = net.ReceiveDecryptedMessageToString();
                    if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Test)
                    {
                        net.SendEncryptedStringToServer("whoami");
                        MSG = net.ReceiveDecryptedMessageToString();
                        if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Fail)
                        {
                            Console.WriteLine("Agent failed whoami command.");
                            return;
                        }
                        Console.WriteLine("Received whoami output: " + MSG);
                        MSG = net.ReceiveDecryptedMessageToString();
                        if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.WaitToConfirm)
                        {
                            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ServerConfirm);
                            byte[] MsgOrKey = net.ReceiveDecryptedMessageToBytes();
                            try
                            {
                                MSG = Encoding.UTF8.GetString(MsgOrKey);
                                Console.WriteLine(MSG);
                            }
                            catch
                            {
                                Console.WriteLine("Received old key from Agent for confirmation.");
                            }
                            if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ReadyForCommand)
                            {
                                Console.WriteLine("Agent is ready for commands.");
                                MSG = net.ReceiveDecryptedMessageToString();
                                if (MSG == Protocol.FunctionalMessages.RuleProcess.AskRules)
                                {
                                    Console.WriteLine("Agent is asking for rules.");

                                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.RuleProcess.YesAnswer);
                                    PostgresUsage postgres = AgentDatabaseUsage.SetupConnection(ComputerId);
                                    net.SendEncryptedStringToServer(AgentDatabaseUsage.GetLastRule(postgres));
                                    AgentDatabaseUsage.ClearCommandOutputLog(postgres);
                                    if (!AgentIDAndItsSocket.ContainsKey(ComputerId))
                                    {
                                        AgentIDAndItsSocket.Add(ComputerId, net);
                                    }
                                    else
                                    {
                                        AgentIDAndItsSocket.Remove(ComputerId);
                                        AgentIDAndItsSocket.Add(ComputerId, net);
                                    }
                                    Functionality.CommandAndReceiveMessagesFromAgent(postgres, net);
                                    return;
                                }
                            }
                            else
                            {
                                if (MsgOrKey == oldKey)
                                {
                                    Console.WriteLine("Agent confirmed old key successfully.");
                                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.OldKeyConfirm);
                                    ServerFunction(sock);
                                }
                                else
                                    Console.WriteLine("Agent don't have the old key or the message was wrong");
                                return;
                            }
                        }
                        else
                        {
                            Console.WriteLine("OTHER MESSAGE: " + MSG);
                        }
                    }

                }
                else
                {
                    Console.WriteLine("Client is outdated. Sending update...");

                    try
                    {
                        SendNewestAgentFile(net);
                        ServerFunction(sock, key);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error sending update: {ex.Message}");
                        Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Key Exchange Failed.");
            }
        }
        else
        {
            Console.WriteLine("Computer ID does not exist on the Management database");
        }
    }
    public static void SendNewestAgentFile(Net net)
    {
        if (!Directory.Exists("Versions"))
        {
            Console.WriteLine("Critical Error: Versions directory not found");
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
            return;
        }

        string path = Path.Combine("Versions", NewstVersion, "AutoUpdate.exe");
        if (!File.Exists(path))
        {
            Console.WriteLine($"Critical Error: Version {NewstVersion} not found at {path}");
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
            return;
        }

        try
        {
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.Update);

            // Send file name so the receiver knows what to save it as
            net.SendEncryptedStringToServer("AutoUpdate.exe");

            byte[] fileBytes = File.ReadAllBytes(path);
            Console.WriteLine($"Sending update: {fileBytes.Length / 1024}KB");

            net.SendHeavyEncryptedMessageFromBytes(fileBytes);

            Console.WriteLine("Update sent successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending update: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    // ── Client self-update ────────────────────────────────────────────────────
    // Looks for a newer Client.exe dropped into the "client_updates/" folder.
    // The operator simply copies the new Client.exe there; the server will
    // serve it the next time any connected client calls CHECK_CLIENT_UPDATE.
    static void HandleClientUpdateRequest(Net net)
    {
        string updatePath = Path.Combine(
            Protocol.Settings.ClientUpdateSettings.UpdateFolderName,
            Protocol.Settings.ClientUpdateSettings.ClientBinaryName);

        if (!File.Exists(updatePath))
        {
            Console.WriteLine("[ClientUpdate] No update binary found — sending NO_UPDATE.");
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.ClientUpdate.NoUpdate);
            return;
        }

        try
        {
            byte[] binary = File.ReadAllBytes(updatePath);

            // Build the versioned filename the client should save as,
            // e.g. "ClientV1.1.exe" from NewstClientVersion = "V1.1"
            string versionedName = $"Client{NewstClientVersion}.exe";

            Console.WriteLine($"[ClientUpdate] Sending update ({binary.Length / 1024} KB) as '{versionedName}'.");

            net.SendEncryptedStringToServer(
                Protocol.FunctionalMessages.ClientUpdate.UpdateAvailable +
                Protocol.Delimiters.Program +
                versionedName);

            net.SendHeavyEncryptedMessageFromBytes(binary);
            Console.WriteLine("[ClientUpdate] Update binary sent successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ClientUpdate] Failed to send update: {ex.Message}");
        }
    }
}