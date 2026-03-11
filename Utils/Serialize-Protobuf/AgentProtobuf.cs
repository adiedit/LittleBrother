using Google.Protobuf;

namespace UsingProtobuf
{
    public struct ProtobufMessage
    {
        public string ProtobufType;
        public byte[] ProtobufData;
    }
    public class SharedBool
    {
        private int _value = 0; // 0 = false, 1 = true

        public SharedBool(bool boolean)
        {
            _value = boolean ? 1 : 0;
        }
        public SharedBool()
        {

        }
        public bool Value
        {
            get => Interlocked.CompareExchange(ref _value, 0, 0) == 1;
            set => Interlocked.Exchange(ref _value, value ? 1 : 0);
        }
    }
    public class RuleIndicatorr
    {

        private RuleIndicator ruleIndicator;
        public RuleIndicatorr(string Condition, string Action)
        {
            ruleIndicator = new RuleIndicator { Condition = Condition, Action = Action };
        }
        public string GetCondition()
        {
            return ruleIndicator.Condition;
        }
        public void SetCondition(string condition)
        {
            ruleIndicator.Condition = condition;
        }
        public string GetAction()
        {
            return ruleIndicator.Action;
        }
        public void SetAction(string action)
        {
            ruleIndicator.Action = action;
        }
        public byte[] ToByteArray()
        {
            return ruleIndicator.ToByteArray();
        }
        public RuleIndicator GetRuleIndicator() { return ruleIndicator; }

        public void FromByteArray(byte[] data)
        {
            ruleIndicator = RuleIndicator.Parser.ParseFrom(data);
        }
    }
    public class SimpleStringOutputt
    {

        private SimpleStringOutput simpleStringOutput;
        public SimpleStringOutputt(RuleIndicatorr ruleIndicator, string Output)
        {
            simpleStringOutput = new SimpleStringOutput { RuleIndicator = ruleIndicator.GetRuleIndicator(), Output = Output };
        }
        public SimpleStringOutputt(RuleIndicator ruleIndicator, string Output)
        {
            simpleStringOutput = new SimpleStringOutput { RuleIndicator = ruleIndicator, Output = Output };
        }
        public SimpleStringOutputt(string Condition, string action, string Output)
        {
            simpleStringOutput = new SimpleStringOutput { RuleIndicator = new RuleIndicator() { Condition = Condition, Action = action }, Output = Output };
        }
        public SimpleStringOutputt(byte[] byteArray)
        {
            simpleStringOutput = SimpleStringOutput.Parser.ParseFrom(byteArray);
        }

        public string GetCondition()
        {
            return simpleStringOutput.RuleIndicator.Condition;
        }

        public void SetCondition(string condition)
        {
            simpleStringOutput.RuleIndicator.Condition = condition;
        }

        public string GetOutput()
        {
            return simpleStringOutput.Output;
        }
        public void SetOutput(string output)
        {
            simpleStringOutput.Output = output;
        }
        public byte[] ToByteArray()
        {
            return simpleStringOutput.ToByteArray();
        }
        public SimpleStringOutput GetSimpleStringOutput() { return simpleStringOutput; }
        public void FromByteArray(byte[] data)
        {
            simpleStringOutput = SimpleStringOutput.Parser.ParseFrom(data);
        }
    }
    public class HistoryDumpOutputt
    {
        private HistoryDumpOutput simpleDumpOutput;

        public HistoryDumpOutputt(RuleIndicator ruleIndicator, string BrowserName, string UserProfile, byte[] bytes)
        {
            simpleDumpOutput = new HistoryDumpOutput() { RuleIndicator = ruleIndicator, BrowserName = BrowserName, UserProfile = UserProfile, HistoryFile = ByteString.CopyFrom(bytes) };
        }

        public HistoryDumpOutputt(RuleIndicatorr ruleIndicator, string BrowserName, string UserProfile, byte[] bytes)
        {
            simpleDumpOutput = new HistoryDumpOutput() { RuleIndicator = ruleIndicator.GetRuleIndicator(), BrowserName = BrowserName, UserProfile = UserProfile, HistoryFile = ByteString.CopyFrom(bytes) };
        }

        public HistoryDumpOutputt(string Condition, string Action, string BrowserName, string UserProfile, byte[] bytes)
        {
            simpleDumpOutput = new HistoryDumpOutput() { RuleIndicator = new RuleIndicator() { Condition = Condition, Action = Action }, BrowserName = BrowserName, UserProfile = UserProfile, HistoryFile = ByteString.CopyFrom(bytes) };
        }
        public HistoryDumpOutputt(byte[] byteArray)
        {
            simpleDumpOutput = HistoryDumpOutput.Parser.ParseFrom(byteArray);
        }
        public RuleIndicator GetRuleIndicator()
        {
            return simpleDumpOutput.RuleIndicator;
        }
        public void SetRuleIndicator(RuleIndicator ruleIndicator)
        {
            simpleDumpOutput.RuleIndicator = ruleIndicator;
        }

        public string GetCondition()
        {
            return simpleDumpOutput.RuleIndicator.Condition;
        }
        public void SetCondition(string condition)
        {
            simpleDumpOutput.RuleIndicator.Condition = condition;
        }

        public string GetAction()
        {
            return simpleDumpOutput.RuleIndicator.Action;
        }

        public void SetAction(string action)
        {
            simpleDumpOutput.RuleIndicator.Action = action;
        }

        public string GetBrowserName()
        {
            return simpleDumpOutput.BrowserName;
        }

        public void SetBrowserName(string browserName)
        {
            simpleDumpOutput.BrowserName = browserName;
        }
        public string GetUserProfile()
        {
            return simpleDumpOutput.UserProfile;
        }

        public void SetUserProfile(string userProfile)
        {
            simpleDumpOutput.UserProfile = userProfile;
        }

        public byte[] GetHistoryFile()
        {
            return simpleDumpOutput.HistoryFile.ToByteArray();
        }

        public void SetHistoryFile(byte[] bytes)
        {
            simpleDumpOutput.HistoryFile = ByteString.CopyFrom(bytes);
        }

        public byte[] ToByteArray()
        {
            return simpleDumpOutput.ToByteArray();
        }
    }
    public class ScreenShotOutputt
    {
        private ScreenShotOutput screenShotOutput;
        public ScreenShotOutputt(RuleIndicator ruleIndicator, byte[] bytes)
        {
            screenShotOutput = new ScreenShotOutput() { RuleIndicator = ruleIndicator, ScreenshotFile = ByteString.CopyFrom(bytes) };
        }
        public ScreenShotOutputt(RuleIndicatorr ruleIndicator, byte[] bytes)
        {
            screenShotOutput = new ScreenShotOutput() { RuleIndicator = ruleIndicator.GetRuleIndicator(), ScreenshotFile = ByteString.CopyFrom(bytes) };
        }
        public ScreenShotOutputt(string Condition, string Action, byte[] bytes)
        {
            screenShotOutput = new ScreenShotOutput() { RuleIndicator = new RuleIndicator() { Condition = Condition, Action = Action }, ScreenshotFile = ByteString.CopyFrom(bytes) };
        }
        public string GetConditon()
        {
            return screenShotOutput.RuleIndicator.Condition;
        }
        public void SetCondition(string condition)
        {
            screenShotOutput.RuleIndicator.Condition = condition;
        }
        public ScreenShotOutputt(byte[] byteArray)
        {
            screenShotOutput = ScreenShotOutput.Parser.ParseFrom(byteArray);
        }

        public byte[] GetScreenshotFile()
        {
            return screenShotOutput.ScreenshotFile.ToByteArray();
        }
        public void SetScreenshotFile(byte[] bytes)
        {
            screenShotOutput.ScreenshotFile = ByteString.CopyFrom(bytes);
        }
        public byte[] ToByteArray()
        {
            return screenShotOutput.ToByteArray();
        }
    }

    public class KeyLoggerOutputt
    {
        private KeyLoggerOutput keyLoggerOutput;
        public KeyLoggerOutputt(RuleIndicator ruleIndicator, string CurrentWindowName, string log)
        {
            keyLoggerOutput = new KeyLoggerOutput() { RuleIndicator = ruleIndicator, WindowTitle = CurrentWindowName, Log = log };
        }
        public KeyLoggerOutputt(RuleIndicatorr ruleIndicator, string CurrentWindowName, string log)
        {
            keyLoggerOutput = new KeyLoggerOutput() { RuleIndicator = ruleIndicator.GetRuleIndicator(), WindowTitle = CurrentWindowName, Log = log };
        }
        public KeyLoggerOutputt(string Condition, string Action, string CurrentWindowName, string log)
        {
            keyLoggerOutput = new KeyLoggerOutput() { RuleIndicator = new RuleIndicator() { Condition = Condition, Action = Action }, WindowTitle = CurrentWindowName, Log = log };
        }
        public KeyLoggerOutputt(byte[] byteArray)
        {
            keyLoggerOutput = KeyLoggerOutput.Parser.ParseFrom(byteArray);
        }

        public string GetConditon()
        {
            return keyLoggerOutput.RuleIndicator.Condition;
        }
        public void SetCondition(string condition)
        {
            keyLoggerOutput.RuleIndicator.Condition = condition;
        }
        public string GetWindowTitle()
        {
            return keyLoggerOutput.WindowTitle;
        }
        public void SetWindowTitle(string windowTitle)
        {
            keyLoggerOutput.WindowTitle = windowTitle;
        }
        public string GetLog()
        {
            return keyLoggerOutput.Log;
        }
        public void SetLog(string log)
        {
            keyLoggerOutput.Log = log;
        }
        public byte[] ToByteArray()
        {
            return keyLoggerOutput.ToByteArray();
        }
    }
    public class PasswordDumpOutputt
    {
        private PasswordDumpOutput passwordDumpOutput;
        public PasswordDumpOutputt(string PasswordDumpstring)
        {
            passwordDumpOutput = new PasswordDumpOutput() { PasswordDumpString = PasswordDumpstring };
        }
        public PasswordDumpOutputt(byte[] byteArray)
        {
            passwordDumpOutput = PasswordDumpOutput.Parser.ParseFrom(byteArray);
        }
        public string GetPasswordDumpString()
        {
            return passwordDumpOutput.PasswordDumpString;
        }
        public void SetPasswordDumpString(string passwordDumpString)
        {
            passwordDumpOutput.PasswordDumpString = passwordDumpString;
        }
        public byte[] ToByteArray()
        {
            return passwordDumpOutput.ToByteArray();
        }
    }
    public class CurrentWorkingProcessess
    {
        private CurrentWorkingProcesses currentWorkingProcesses;

        public CurrentWorkingProcessess(List<string> NameOfProcesses, List<long> ProcessesWorkingTime, List<int> Pids)
        {
            currentWorkingProcesses = new CurrentWorkingProcesses();
            currentWorkingProcesses.NameOfProcesses.AddRange(NameOfProcesses);
            currentWorkingProcesses.WorkingSeconds.AddRange(ProcessesWorkingTime);
            currentWorkingProcesses.Pids.AddRange(Pids);
        }
        public CurrentWorkingProcessess(byte[] byteArray)
        {
            currentWorkingProcesses = CurrentWorkingProcesses.Parser.ParseFrom(byteArray);
        }
        public void SetNameOfProcesses(List<string> NameOfProcesses)
        {
            currentWorkingProcesses.NameOfProcesses.AddRange(NameOfProcesses);
        }
        public List<string> GetNameOfProcesses()
        {
            return currentWorkingProcesses.NameOfProcesses.ToList();
        }
        public void SetWorkingSeconds(List<long> ProcessesWorkingTime)
        {
            currentWorkingProcesses.WorkingSeconds.AddRange(ProcessesWorkingTime);
        }
        public List<long> GetWorkingSeconds()
        {
            return currentWorkingProcesses.WorkingSeconds.ToList();
        }
        public void SetPids(List<int> Pids)
        {
            currentWorkingProcesses.Pids.AddRange(Pids);
        }
        public List<int> GetPids()
        {
            return currentWorkingProcesses.Pids.ToList();
        }
        public byte[] ToByteArray()
        {
            return currentWorkingProcesses.ToByteArray();
        }
    }
}
