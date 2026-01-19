using Npgsql;
using System.Data;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

public static class AgentDatabaseUsage {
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
    public static void InsertMessage(PostgresUsage postgres, string message) {
        NpgsqlCommand cmd = postgres.GetCmdObject();
        cmd.Parameters.Clear();
        cmd.CommandText = "INSERT INTO messages(message) VALUES(@msg)";
        cmd.Parameters.AddWithValue("msg", message);
        cmd.ExecuteNonQuery();
    }
    public static void PrintAllMessages(PostgresUsage postgres) {
        try
        {
            var reader = postgres.GetOutputFromExecution("SELECT message FROM messages;");
            Console.WriteLine(reader.GetValue(0));
            while (reader.Read())
            {
                Console.WriteLine(reader.GetValue(0));
            }
            reader.Close();

        }
        catch(Exception ex) { 
            Console.WriteLine("There's a problem in message reading :\n" + ex.ToString());
        }
    }

    private static void CreateAgentDatabase(PostgresUsage postgres)
    {
        postgres.ExecuteWithOutOutput("CREATE TABLE messages (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "condition VARCHAR(50)," +
                                      "received_time timestamp default current_timestamp," +
                                      "message TEXT NOT NULL" +
                                      ");");
        postgres.ExecuteWithOutOutput("CREATE TABLE history_dump (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "condition VARCHAR(50)," +
                                      "site VARCHAR(50) NOT NULL," +
                                      "browser VARCHAR(20) NOT NULL," +
                                      "profile VARCHAR(30) NOT NULL," +
                                      "visit_time timestamp" +
                                      ");");
        postgres.ExecuteWithOutOutput("CREATE TABLE screenshots (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "condition VARCHAR(50)," +
                                      "received_time timestamp default current_timestamp," +
                                      "file BYTEA NOT NULL" +
                                      ");");
        postgres.ExecuteWithOutOutput("CREATE TABLE rules (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "rules TEXT NOT NULL," +
                                      "received_time timestamp default current_timestamp" +
                                      ");");
        postgres.ExecuteWithOutOutput("CREATE TABLE keylog (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "condition VARCHAR(50)," +
                                      "received_time timestamp default current_timestamp," +
                                      "key_interval TEXT NOT NULL" +
                                      ");");
        postgres.ExecuteWithOutOutput("CREATE TABLE password_dump (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "site VARCHAR(50) NOT NULL," +
                                      "username VARCHAR(30) NOT NULL," +
                                      "password VARCHAR(30) NOT NULL" +
                                      ");");
        postgres.ExecuteWithOutOutput("CREATE TABLE system_info (" +
                                      "id BIGSERIAL UNIQUE NOT NULL PRIMARY KEY," +
                                      "process_name VARCHAR(40) NOT NULL," +
                                      "working_time timestamp NOT NULL," +
                                      "hostname VARCHAR(40)" +
                                      ");");
    }
    public static PostgresUsage SetupConnection()
    {

        string database = "wdad1";
        try
        {
            PostgresUsage postgres = new PostgresUsage($"Host=localhost;Username=postgres;Password=postgres;Database={database}");
            return postgres;
        }
        catch (Exception ex)
        {
            if (ex.HResult == -2147467259) {
                Console.WriteLine("No data base Exist");
                Console.WriteLine("Trying to create new Database for that Agent");
                PostgresUsage postgres = null;
                try
                {
                    postgres = new PostgresUsage("Host=localhost;Username=postgres;Password=postgres;Database=management");
                    postgres.ExecuteWithOutOutput($"CREATE DATABASE {database};");
                    postgres.CloseAll();
                    postgres.Reconnect($"Host=localhost;Username=postgres;Password=postgres;Database={database}");

                }
                catch(Exception exFatal)
                {
                    if (ex.HResult == -2147467259)
                    {
                        Console.WriteLine("Fatal error, There's no management database");
                        postgres.CloseAll();
                        return null;
                    }
                    else { 
                        Console.WriteLine(exFatal.ToString());
                        postgres.CloseAll();
                        return null;
                    }
                }
                if (postgres != null) {
                    try
                    {
                        CreateAgentDatabase(postgres);
                        return postgres;
                    }
                    catch(Exception exFatal) {
                        Console.WriteLine(exFatal);
                        postgres.CloseAll();
                        return null;
                    }
                }
            }
        }
        return null;
    }
}
public class PostgresUsage {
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

    public void Reconnect(string connStr) {
        conn = new NpgsqlConnection(connStr);
        SetupCmdAndOpenConn();
    }

    private void SetupCmdAndOpenConn() {
        conn.Open();
        cmd.CommandType = CommandType.Text;
        cmd.Connection = conn;
    }
    public NpgsqlCommand GetCmdObject() {
        return cmd;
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
    public void CloseAll() {
        if (dataReader != null)
        {
            dataReader.Close();
        }
        conn.Close();
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        PostgresUsage postgres = AgentDatabaseUsage.SetupConnection();
        Console.WriteLine("What Message you want to add:");
        string msg = Console.ReadLine();
        AgentDatabaseUsage.InsertMessage(postgres, msg);
        AgentDatabaseUsage.PrintAllMessages(postgres);
        Console.WriteLine("Deleting the message you just added...");
        AgentDatabaseUsage.DeleteMessage(postgres, msg);
        AgentDatabaseUsage.PrintAllMessages(postgres);
    }
}