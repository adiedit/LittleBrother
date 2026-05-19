namespace Protocol
{
    public static class PrefixSuffix
    {
        public const string MessagePrefix = "|Little->";
        public const string MessageSuffix = "<-Brother|";
    }

    public static class Delimiters
    {
        public const string Interrupt = "<|:|>";
        public const string Output = "|<:>|";
        public const string Field = ":";
        public const string Program = "<|>";
    }

    public static class MessageTypes
    {
        public const string Command = "Command";
        public const string Protobuf = "ProtoBuf";
    }

    public static class FunctionalMessages
    {
        public static class KeyExchange
        {
            public const string PublicKeySent = "Public:";
            public const string GotSymmetricKey = "GOT_SYMMETRIC_KEY";
            public const string VerifedSymmetricKey = "VERIFIED_CLIENT_SERVER_SYMMETRIC_KEY";
        }

        public static class UpdateProcess
        {
            public const string FirstMessage = $"Hello Server!\nMy Version is {Settings.Version}";
            public const string Update = "update";
            public const string None = "none";
            public const string ReplaceOldArgument = "REPLACE_OLD";
            public const string OldKeyConfirm = "SERVER_OLD_KEY_CONFIRM";
        }
        public static class HandleInterrupt
        {
            public static class StartUpCheck
            {
                public const string ReadyForCommand = "INTERRUPT_READY_FOR_COMMAND";
                public const string Test = "INTERRUPT_TEST";
                public const string WaitToConfirm = "INTERRUPT_TEST_WAIT_FOR_CONFIRM";
                public const string ServerConfirm = "INTERRUPT_TEST_SERVER_CONFIRM";
                public const string Fail = "INTERRUPT_TEST_FAIL";
            }

            public static class Interrupts
            {
                public const string ObeyToServer = "INTERRUPT_OBEY_TO_SERVER";
                public const string Power = "INTERRUPT_POWER";
                public static class PowerCommands
                {
                    public const string Shutdown = "SHUTDOWN";
                    public const string Restart = "RESTART";
                }
                public const string Agent = "INTERRUPT_AGENT";
                public const string MessageValid = "INTERRUPT_MESSAGE_VALID";
                public const string MessageInvalid = "INTERRUPT_MESSAGE_INVALID";
                public const string CommandIdNotExist = "COMMAND_ID_DONT_EXIST";
                public const string InterruptDoesNotExist = "INTERRUPT_DOESNT_EXIST";
            }
        }

        public static class RuleProcess
        {
            public const string AskRules = "rules?";
            public const string YesAnswer = "yes";
        }

        public static class ClientUpdate
        {
            public const string CheckForUpdate = "CHECK_CLIENT_UPDATE";
            public const string UpdateAvailable = "UPDATE_AVAILABLE";
            public const string NoUpdate = "NO_UPDATE";
            public const string ReplaceOldArgument = "REPLACE_OLD";
        }

        public static class VersionCheck
        {
            public const string Ok = "VERSION_OK";
            public const string Outdated = "VERSION_OUTDATED";
        }

        public static class ClientVersionHello
        {
            // Mirrors the agent's UpdateProcess.FirstMessage pattern.
            // The server parses the version string out of this message.
            public const string Message = $"Hello Server!\nClient Version is {Settings.ClientVersion}";
        }
    }


    public static class Settings
    {
        public const string Version = "V1.1";
        public const string ClientVersion = "V1.1"; // bump when releasing a new Client.exe
        public const string AppName = "Agent.exe";
        public const string ReplacementAppName = "Agent_Old.exe";
        public static class NetworkSettings
        {
            public const int DefaultServerPort = 8999;
            public const int ClientPort = 7778;
            public const int InstallerPort = 8989;
            public const int AdministrationPort = 9888;
            public const int SocketBufferSize = 1024;
            public const int MaxChunkSize = 1000 * 1024; // 1000 KB
            public const int PollingIntervalMs = 50;
        }

        public static class CryptoSettings
        {
            public const int RsaKeySizeBits = 2048;
        }

        public static class ClientUpdateSettings
        {
            public const string ClientBinaryName = "Client.exe";
            public const string ClientTempBinaryName = "Client_New.exe";
            public const string UpdateFolderName = "client_updates";
        }

    }
}