using Network;
using PostgresUsageClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandleCommandProtoBufMSG
{
    public class Sender
    {
        public static void GetInputCommandsAndSend(PostgresUsage postgres, Net net) {
            int i = 1;
            while (true)
            {
                Console.Write("Enter Command to send to Agent: ");
                string command = Console.ReadLine();
                try
                {
                    string[] split = command.Split(Protocol.Delimiters.Field);
                    if (split.Length > 2)
                    {
                        Console.WriteLine("Invalid command format. Use: <Type>:<Command> Example: cmd:whoami");
                    }
                    else
                    {
                        switch (split[0])
                        {
                            case "cmd":
                                AgentDatabaseUsage.InsertCommandToLog(postgres, i, command);
                                net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.ObeyToServer + Protocol.Delimiters.Interrupt + i + Protocol.Delimiters.Interrupt + split[1]);
                                break;
                            case "Power":
                                switch (split[1])
                                {
                                    case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Shutdown:
                                        AgentDatabaseUsage.InsertCommandToLog(postgres, i, command);
                                        net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Power + Protocol.Delimiters.Interrupt + i + Protocol.Delimiters.Interrupt + Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Shutdown);
                                        break;
                                }
                                break;
                            case "Agent":
                                switch (split[1])
                                {
                                    case "GetBrowserHistory":
                                    case "Restart":
                                        AgentDatabaseUsage.InsertCommandToLog(postgres, i, command);
                                        net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Agent + Protocol.Delimiters.Interrupt + i + Protocol.Delimiters.Interrupt + split[1].ToUpper());
                                        break;
                                    default:
                                        Console.WriteLine("Unknown Agent command. Use 'Restart'. " + command);
                                        break;
                                }
                                break;


                            default:
                                Console.WriteLine("Unknown command type. Use 'cmd' or 'Power'.");
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error sending command: " + ex.ToString());
                }
            }
        }
    }
}
