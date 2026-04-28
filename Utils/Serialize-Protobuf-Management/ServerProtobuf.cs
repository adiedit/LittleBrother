using System.Buffers;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;

namespace Serialize_Protobuf_Management
{
    public class userInfoo
    {
        private UserInfo userInfo;
        public userInfoo(string username, string FirstName, string LastName, string desciption, DateTime timestamp, List<string> connected_computers)
        {
            userInfo = new UserInfo()
            {
                Username = username,
                Firstname = FirstName,
                Lastname = LastName,
                Description = desciption,
                Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime())
            };
            userInfo.ComputerIds.AddRange(connected_computers);
        }

        public userInfoo(UserInfo userInfo) { this.userInfo = userInfo; }
        public userInfoo(byte[] byteArray) { userInfo = UserInfo.Parser.ParseFrom(byteArray); }

        public string GetUsername() { return userInfo.Username; }
        public void SetUsername(string username) { userInfo.Username = username; }
        public string GetFirstName() { return userInfo.Firstname; }
        public void SetFirstName(string FirstName) { userInfo.Firstname = FirstName; }
        public string GetLastName() { return userInfo.Lastname; }
        public void SetLastName(string lastname) { userInfo.Lastname = lastname; }
        public string GetDescription() { return userInfo.Description; }
        public void SetDescription(string description) { userInfo.Description = description; }
        public DateTime GetTimestamp() { return userInfo.Timestamp != null ? userInfo.Timestamp.ToDateTime() : DateTime.UtcNow; }
        public void SetTimestamp(DateTime timestamp) { userInfo.Timestamp = Timestamp.FromDateTime(timestamp); }
        public List<string> GetConnectedComputers() { return userInfo.ComputerIds.ToList(); }
        public void SetConnectedComputers(List<string> computerIds) { userInfo.ComputerIds.Clear(); userInfo.ComputerIds.AddRange(computerIds); }
        public byte[] ToByteArray() { return userInfo.ToByteArray(); }
    }

    public class ChangeUserInfoo
    {
        private ChangeUserInfo changes;

        public ChangeUserInfoo(string ChangedUsername, string ChangedFirstName, string ChangedLastName, string ChangedDescription)
        {
            changes = new ChangeUserInfo { ChangedUsername = ChangedUsername, ChangedFirstname = ChangedFirstName, ChangedLastName = ChangedLastName, ChangedDescription = ChangedDescription };
        }
        public ChangeUserInfoo(ChangeUserInfo ChangeduserInfo) { changes = ChangeduserInfo; }
        public ChangeUserInfoo(byte[] byteArray) { changes = ChangeUserInfo.Parser.ParseFrom(byteArray); }

        public string GetChangedUsername() { return changes.ChangedUsername; }
        public void SetChangedUsername(string ChangedUsername) { changes.ChangedUsername = ChangedUsername; }
        public string GetChangedFirstName() { return changes.ChangedFirstname; }
        public void SetChangedFirstName(string ChangedFirstname) { changes.ChangedFirstname = ChangedFirstname; }
        public string GetChangedLastName() { return changes.ChangedLastName; }
        public void SetChangedLastName(string ChangedLastName) { changes.ChangedLastName = ChangedLastName; }
        public string GetChangedDescription() { return changes.ChangedDescription; }
        public void SetChangedDescription(string ChangedDescription) { changes.ChangedDescription = ChangedDescription; }
        public byte[] ToByteArray() { return changes.ToByteArray(); }
    }

    public class AgentSingleInfoo
    {
        private AgentSingleInfo singleInfo;
        public AgentSingleInfoo(string computer_id, string client_id = "", string name = "", bool isOnline = false, bool isRequireSupport = false, string version = "1.0", string description = "", string problemDescription = "")
        {
            this.singleInfo = new AgentSingleInfo() { ComputerId = computer_id, ClientId = client_id, Name = name, IsOnline = isOnline, IsRequireSupport = isRequireSupport, Version = version, Description = description, ProblemDescription = problemDescription };
        }
        public AgentSingleInfoo(AgentSingleInfo singleInfo) { this.singleInfo = singleInfo; }
        public AgentSingleInfoo(byte[] bytes) { singleInfo = AgentSingleInfo.Parser.ParseFrom(bytes); }

        public AgentSingleInfo GetAgentSingleInfo() { return singleInfo; }
        public string GetComputerID() { return singleInfo.ComputerId; }
        public void SetComputerID(string computerID) { singleInfo.ComputerId = computerID; }
        public string GetClientID() { return singleInfo.ClientId; }
        public void SetClientID(string clientID) { singleInfo.ClientId = clientID; }
        public string GetName() { return singleInfo.Name; }
        public void SetName(string name) { singleInfo.Name = name; }
        public bool IsOnline() { return singleInfo.IsOnline; }
        public void IsOnline(bool isOnline) { singleInfo.IsOnline = isOnline; }
        public bool IsRequireSupport() { return singleInfo.IsRequireSupport; }
        public string GetVersion() { return singleInfo.Version; }
        public string GetDescription() { return singleInfo.Description; }
        public string GetProblemDescription() { return singleInfo.ProblemDescription; }
        public byte[] ToByteArray() { return singleInfo.ToByteArray(); }
    }

    public class AgentSingleListInfoo
    {
        private AgentSingleListInfo singleInfo;

        public AgentSingleListInfoo(string computer_id, string client_id = "", bool isOnline = false, bool isRequireSupport = false, string version = "1.0", string name = "", string problem_description = "")
        {
            singleInfo = new AgentSingleListInfo()
            {
                ComputerId = computer_id,
                ClientId = client_id,
                Name = name,
                IsOnline = isOnline,
                IsRequireSupport = isRequireSupport,
                Version = version,
                ProblemDescription = problem_description
            };
        }
        public AgentSingleListInfoo(AgentSingleListInfo singleInfo) { this.singleInfo = singleInfo; }
        public AgentSingleListInfoo(byte[] bytes) { singleInfo = AgentSingleListInfo.Parser.ParseFrom(bytes); }

        public AgentSingleListInfo GetAgentSingleInfo() { return singleInfo; }
        public string GetComputerID() { return singleInfo.ComputerId; }
        public void SetComputerID(string computerID) { singleInfo.ComputerId = computerID; }
        public string GetClientID() { return singleInfo.ClientId; }
        public void SetClientID(string clientID) { singleInfo.ClientId = clientID; }
        public string GetName() { return singleInfo.Name; }
        public void SetName(string name) { singleInfo.Name = name; }
        public bool IsOnline() { return singleInfo.IsOnline; }
        public void IsOnline(bool isOnline) { singleInfo.IsOnline = isOnline; }
        public bool IsRequireSupport() { return singleInfo.IsRequireSupport; }
        public string GetVersion() { return singleInfo.Version; }
        public string GetProblemDescription() { return singleInfo.ProblemDescription; }
        public void SetProblemDescription(string description) { singleInfo.ProblemDescription = description; }
        public byte[] ToByteArray() { return singleInfo.ToByteArray(); }
    }

    public class AgentListInfoo
    {
        private AgentListInfo listInfo = new AgentListInfo();

        public AgentListInfoo(List<AgentSingleListInfo> list) { listInfo.ListOfAgentinfo.Clear(); listInfo.ListOfAgentinfo.AddRange(list); }
        public AgentListInfoo(List<AgentSingleListInfoo> list)
        {
            listInfo.ListOfAgentinfo.Clear();
            foreach (var l in list) listInfo.ListOfAgentinfo.Add(l.GetAgentSingleInfo());
        }
        public AgentListInfoo(AgentListInfo listInfo) { this.listInfo = listInfo; }
        public AgentListInfoo(byte[] bytes)
        {
            if (bytes != null) listInfo = AgentListInfo.Parser.ParseFrom(bytes);
            else listInfo = new AgentListInfo();
        }

        public List<AgentSingleListInfoo> GetList()
        {
            var list = new List<AgentSingleListInfoo>();
            foreach (var i in listInfo.ListOfAgentinfo) list.Add(new AgentSingleListInfoo(i));
            return list;
        }
        public void SetList(List<AgentSingleListInfoo> list)
        {
            listInfo.ListOfAgentinfo.Clear();
            foreach (var l in list) listInfo.ListOfAgentinfo.Add(l.GetAgentSingleInfo());
        }
        public byte[] ToByteArray() { return listInfo.ToByteArray(); }
    }

    public class AgentSingleMessagee
    {
        private AgentSingleMessage singleMessage;

        public AgentSingleMessagee(string id, string condition = "", DateTime timestamp = new DateTime(), string message = "")
        {
            this.singleMessage = new AgentSingleMessage() { ID = id, Condition = condition, Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()), Message = message };
        }
        public AgentSingleMessagee(AgentSingleMessage singleMessage) { this.singleMessage = singleMessage; }
        public AgentSingleMessagee(byte[] bytes) { singleMessage = AgentSingleMessage.Parser.ParseFrom(bytes); }

        public AgentSingleMessage GetAgentSingleMessage() { return singleMessage; }
        public string GetID() { return singleMessage.ID; }
        public void SetID(string id) { singleMessage.ID = id; }
        public string GetCondition() { return singleMessage.Condition; }
        public void SetCondition(string condition) { singleMessage.Condition = condition; }
        // Returns the raw Timestamp (may be null for old rows — callers should null-check)
        public Timestamp GetTimestamp() { return singleMessage.Timestamp; }
        public DateTime GetTimestampDateTime() { return singleMessage.Timestamp != null ? singleMessage.Timestamp.ToDateTime() : DateTime.UtcNow; }
        public void SetTimestamp(Timestamp timestamp) { singleMessage.Timestamp = timestamp; }
        public string GetMessage() { return singleMessage.Message; }
        public void SetMessage(string message) { singleMessage.Message = message; }
        public byte[] ToByteArray() { return singleMessage.ToByteArray(); }
        public override string ToString() { return "ID: " + GetID() + " ReceivedTime: " + GetTimestamp(); }
    }

    public class AgentMultipleMessagess
    {
        private AgentMultipleMessages multipleMessages = new AgentMultipleMessages();

        public AgentMultipleMessagess(List<AgentSingleMessage> list) { multipleMessages.ListOfMessages.Clear(); multipleMessages.ListOfMessages.AddRange(list); }
        public AgentMultipleMessagess(List<AgentSingleMessagee> list)
        {
            multipleMessages.ListOfMessages.Clear();
            foreach (var l in list) multipleMessages.ListOfMessages.Add(l.GetAgentSingleMessage());
        }
        public AgentMultipleMessagess(AgentMultipleMessages multipleMessages) { this.multipleMessages = multipleMessages; }
        public AgentMultipleMessagess(byte[] bytes)
        {
            if (bytes != null) multipleMessages = AgentMultipleMessages.Parser.ParseFrom(bytes);
            else multipleMessages = new AgentMultipleMessages();
        }

        public List<AgentSingleMessagee> GetList()
        {
            var list = new List<AgentSingleMessagee>();
            foreach (var m in multipleMessages.ListOfMessages) list.Add(new AgentSingleMessagee(m));
            return list;
        }
        public void SetList(List<AgentSingleMessagee> list)
        {
            multipleMessages.ListOfMessages.Clear();
            foreach (var l in list) multipleMessages.ListOfMessages.Add(l.GetAgentSingleMessage());
        }
        public byte[] ToByteArray() { return multipleMessages.ToByteArray(); }
    }

    public class AgentSingleKeylogIntervalo
    {
        private AgentSingleKeylogInterval singleKeylog;

        public AgentSingleKeylogIntervalo(string id, string condition, DateTime timestamp, string keyInterval)
        {
            singleKeylog = new AgentSingleKeylogInterval()
            {
                ID = id,
                Condition = condition,
                Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()),
                KeyInterval = keyInterval
            };
        }
        public AgentSingleKeylogIntervalo(AgentSingleKeylogInterval singleKeylog) { this.singleKeylog = singleKeylog; }
        public AgentSingleKeylogIntervalo(byte[] bytes) { singleKeylog = AgentSingleKeylogInterval.Parser.ParseFrom(bytes); }

        public AgentSingleKeylogInterval GetAgentSingleKeylogInterval() { return singleKeylog; }
        public string GetID() { return singleKeylog.ID; }
        public void SetID(string id) { singleKeylog.ID = id; }
        public string GetCondition() { return singleKeylog.Condition; }
        public void SetCondition(string condition) { singleKeylog.Condition = condition; }
        public Timestamp GetTimestamp() { return singleKeylog.Timestamp; }
        public DateTime GetTimestampDateTime() { return singleKeylog.Timestamp != null ? singleKeylog.Timestamp.ToDateTime() : DateTime.UtcNow; }
        public void SetTimestamp(DateTime timestamp) { singleKeylog.Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()); }
        public string GetKeyInterval() { return singleKeylog.KeyInterval; }
        public void SetKeyInterval(string keyInterval) { singleKeylog.KeyInterval = keyInterval; }
        public byte[] ToByteArray() { return singleKeylog.ToByteArray(); }
        public override string ToString() { return "ID: " + GetID() + " ReceivedTime: " + GetTimestamp(); }
    }

    public class AgentMultipleKeylogIntervalo
    {
        private AgentMultipleKeylogInterval multipleKeylogs = new AgentMultipleKeylogInterval();

        public AgentMultipleKeylogIntervalo(List<AgentSingleKeylogInterval> keylogs) { multipleKeylogs.ListOfKeylogs.Clear(); multipleKeylogs.ListOfKeylogs.AddRange(keylogs); }
        public AgentMultipleKeylogIntervalo(List<AgentSingleKeylogIntervalo> keylogs)
        {
            multipleKeylogs.ListOfKeylogs.Clear();
            foreach (var keylog in keylogs) multipleKeylogs.ListOfKeylogs.Add(keylog.GetAgentSingleKeylogInterval());
        }
        public AgentMultipleKeylogIntervalo(AgentMultipleKeylogInterval keylogs) { this.multipleKeylogs = keylogs; }
        public AgentMultipleKeylogIntervalo(byte[] bytes)
        {
            if (bytes != null) multipleKeylogs = AgentMultipleKeylogInterval.Parser.ParseFrom(bytes);
            else multipleKeylogs = new AgentMultipleKeylogInterval();
        }

        public List<AgentSingleKeylogIntervalo> GetList()
        {
            var list = new List<AgentSingleKeylogIntervalo>();
            foreach (var keylog in multipleKeylogs.ListOfKeylogs) list.Add(new AgentSingleKeylogIntervalo(keylog));
            return list;
        }
        public void AddKeylog(AgentSingleKeylogIntervalo keylog) { multipleKeylogs.ListOfKeylogs.Add(keylog.GetAgentSingleKeylogInterval()); }
        public void ClearKeylogs() { multipleKeylogs.ListOfKeylogs.Clear(); }
        public int GetCount() { return multipleKeylogs.ListOfKeylogs.Count; }
        public byte[] ToByteArray() { return multipleKeylogs.ToByteArray(); }
    }

    public class AgentSingleProcessInfoo
    {
        private AgentSingleProcessInfo singleProcess;

        public AgentSingleProcessInfoo(string id, string processName, long workingTime, int pid)
        {
            singleProcess = new AgentSingleProcessInfo() { ID = id, ProcessName = processName, WorkingTime = workingTime, PID = pid };
        }
        public AgentSingleProcessInfoo(AgentSingleProcessInfo singleProcess) { this.singleProcess = singleProcess; }
        public AgentSingleProcessInfoo(byte[] bytes) { singleProcess = AgentSingleProcessInfo.Parser.ParseFrom(bytes); }

        public AgentSingleProcessInfo GetAgentSingleProcessInfo() { return singleProcess; }
        public string GetID() { return singleProcess.ID; }
        public void SetID(string id) { singleProcess.ID = id; }
        public string GetProcessName() { return singleProcess.ProcessName; }
        public void SetProcessName(string processName) { singleProcess.ProcessName = processName; }
        public long GetWorkingTime() { return singleProcess.WorkingTime; }
        public void SetWorkingTime(long workingTime) { singleProcess.WorkingTime = workingTime; }
        public int GetPID() { return singleProcess.PID; }
        public void SetPID(int pid) { singleProcess.PID = pid; }
        public byte[] ToByteArray() { return singleProcess.ToByteArray(); }
        public override string ToString() { return "ID: " + GetID() + " ProcessName: " + GetProcessName() + " PID: " + GetPID(); }
    }

    public class AgentMultipleProcessInfoo
    {
        private AgentMultipleProcessInfo multipleProcesses = new AgentMultipleProcessInfo();

        public AgentMultipleProcessInfoo(List<AgentSingleProcessInfo> processes) { multipleProcesses.ListOfProcessInfo.Clear(); multipleProcesses.ListOfProcessInfo.AddRange(processes); }
        public AgentMultipleProcessInfoo(List<AgentSingleProcessInfoo> processes)
        {
            multipleProcesses.ListOfProcessInfo.Clear();
            foreach (var process in processes) multipleProcesses.ListOfProcessInfo.Add(process.GetAgentSingleProcessInfo());
        }
        public AgentMultipleProcessInfoo(AgentMultipleProcessInfo processes) { this.multipleProcesses = processes; }
        public AgentMultipleProcessInfoo(byte[] bytes) { multipleProcesses = AgentMultipleProcessInfo.Parser.ParseFrom(bytes); }

        public List<AgentSingleProcessInfoo> GetList()
        {
            var list = new List<AgentSingleProcessInfoo>();
            foreach (var process in multipleProcesses.ListOfProcessInfo) list.Add(new AgentSingleProcessInfoo(process));
            return list;
        }
        public void AddProcess(AgentSingleProcessInfoo process) { multipleProcesses.ListOfProcessInfo.Add(process.GetAgentSingleProcessInfo()); }
        public void ClearProcesses() { multipleProcesses.ListOfProcessInfo.Clear(); }
        public int GetCount() { return multipleProcesses.ListOfProcessInfo.Count; }
        public byte[] ToByteArray() { return multipleProcesses.ToByteArray(); }
    }

    public class AgentSingleHistoryDumpo
    {
        private AgentSingleHistoryDump singleHistory;

        public AgentSingleHistoryDumpo(string id, string condition, string title, string site, string browser, string profile, DateTime timestamp)
        {
            singleHistory = new AgentSingleHistoryDump()
            {
                ID = id,
                Condition = condition,
                Title = title,
                Site = site,
                Browser = browser,
                Profile = profile,
                Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime())
            };
        }
        public AgentSingleHistoryDumpo(AgentSingleHistoryDump singleHistory) { this.singleHistory = singleHistory; }
        public AgentSingleHistoryDumpo(byte[] bytes) { singleHistory = AgentSingleHistoryDump.Parser.ParseFrom(bytes); }

        public AgentSingleHistoryDump GetAgentSingleHistoryDump() { return singleHistory; }
        public string GetID() { return singleHistory.ID; }
        public void SetID(string id) { singleHistory.ID = id; }
        public string GetCondition() { return singleHistory.Condition; }
        public void SetCondition(string condition) { singleHistory.Condition = condition; }
        public string GetTitle() { return singleHistory.Title; }
        public void SetTitle(string title) { singleHistory.Title = title; }
        public string GetSite() { return singleHistory.Site; }
        public void SetSite(string site) { singleHistory.Site = site; }
        public string GetBrowser() { return singleHistory.Browser; }
        public void SetBrowser(string browser) { singleHistory.Browser = browser; }
        public string GetProfile() { return singleHistory.Profile; }
        public void SetProfile(string profile) { singleHistory.Profile = profile; }
        // Returns raw Timestamp — use GetTimestampDateTime() for safe DateTime access
        public Timestamp GetTimestamp() { return singleHistory.Timestamp; }
        public DateTime GetTimestampDateTime() { return singleHistory.Timestamp != null ? singleHistory.Timestamp.ToDateTime() : DateTime.UtcNow; }
        public void SetTimestamp(DateTime timestamp) { singleHistory.Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()); }
        public byte[] ToByteArray() { return singleHistory.ToByteArray(); }
        public override string ToString() { return "ID: " + GetID() + " ReceivedTime: " + GetTimestamp() + " Profile: " + GetProfile(); }
    }

    public class AgentMultipleHistoryDumpo
    {
        private AgentMultipleHistoryDump multipleHistories = new AgentMultipleHistoryDump();

        public AgentMultipleHistoryDumpo(List<AgentSingleHistoryDump> histories) { multipleHistories.ListOfHistoryDumps.Clear(); multipleHistories.ListOfHistoryDumps.AddRange(histories); }
        public AgentMultipleHistoryDumpo(List<AgentSingleHistoryDumpo> histories)
        {
            multipleHistories.ListOfHistoryDumps.Clear();
            foreach (var history in histories) multipleHistories.ListOfHistoryDumps.Add(history.GetAgentSingleHistoryDump());
        }
        public AgentMultipleHistoryDumpo(AgentMultipleHistoryDump histories) { this.multipleHistories = histories; }
        public AgentMultipleHistoryDumpo(byte[] bytes)
        {
            if (bytes != null) multipleHistories = AgentMultipleHistoryDump.Parser.ParseFrom(bytes);
            else multipleHistories = new AgentMultipleHistoryDump();
        }

        public List<AgentSingleHistoryDumpo> GetList()
        {
            var list = new List<AgentSingleHistoryDumpo>();
            foreach (var history in multipleHistories.ListOfHistoryDumps) list.Add(new AgentSingleHistoryDumpo(history));
            return list;
        }
        public void AddHistory(AgentSingleHistoryDumpo history) { multipleHistories.ListOfHistoryDumps.Add(history.GetAgentSingleHistoryDump()); }
        public void ClearHistories() { multipleHistories.ListOfHistoryDumps.Clear(); }
        public int GetCount() { return multipleHistories.ListOfHistoryDumps.Count; }
        public byte[] ToByteArray() { return multipleHistories.ToByteArray(); }
    }

    public class AgentSinglePasswordDumpo
    {
        private AgentSinglePasswordDump singlePassword;

        public AgentSinglePasswordDumpo(string id, string site, string username, string password)
        {
            singlePassword = new AgentSinglePasswordDump() { ID = id, Site = site, Username = username, Password = password };
        }
        public AgentSinglePasswordDumpo(AgentSinglePasswordDump singlePassword) { this.singlePassword = singlePassword; }
        public AgentSinglePasswordDumpo(byte[] bytes) { singlePassword = AgentSinglePasswordDump.Parser.ParseFrom(bytes); }

        public AgentSinglePasswordDump GetAgentSinglePasswordDump() { return singlePassword; }
        public string GetID() { return singlePassword.ID; }
        public void SetID(string id) { singlePassword.ID = id; }
        public string GetSite() { return singlePassword.Site; }
        public void SetSite(string site) { singlePassword.Site = site; }
        public string GetUsername() { return singlePassword.Username; }
        public void SetUsername(string username) { singlePassword.Username = username; }
        public string GetPassword() { return singlePassword.Password; }
        public void SetPassword(string password) { singlePassword.Password = password; }
        public byte[] ToByteArray() { return singlePassword.ToByteArray(); }
        public override string ToString() { return "ID: " + GetID() + " Site: " + GetSite(); }
    }

    public class AgentMultiplePasswordDumpo
    {
        private AgentMultiplePasswordDump multiplePasswords = new AgentMultiplePasswordDump();

        public AgentMultiplePasswordDumpo(List<AgentSinglePasswordDump> passwords) { multiplePasswords.ListOfPasswordDumps.Clear(); multiplePasswords.ListOfPasswordDumps.AddRange(passwords); }
        public AgentMultiplePasswordDumpo(List<AgentSinglePasswordDumpo> passwords)
        {
            multiplePasswords.ListOfPasswordDumps.Clear();
            foreach (var password in passwords) multiplePasswords.ListOfPasswordDumps.Add(password.GetAgentSinglePasswordDump());
        }
        public AgentMultiplePasswordDumpo(AgentMultiplePasswordDump passwords) { this.multiplePasswords = passwords; }
        public AgentMultiplePasswordDumpo(byte[] bytes)
        {
            if (bytes != null) multiplePasswords = AgentMultiplePasswordDump.Parser.ParseFrom(bytes);
            else multiplePasswords = new AgentMultiplePasswordDump();
        }

        public List<AgentSinglePasswordDumpo> GetList()
        {
            var list = new List<AgentSinglePasswordDumpo>();
            foreach (var password in multiplePasswords.ListOfPasswordDumps) list.Add(new AgentSinglePasswordDumpo(password));
            return list;
        }
        public void AddPassword(AgentSinglePasswordDumpo password) { multiplePasswords.ListOfPasswordDumps.Add(password.GetAgentSinglePasswordDump()); }
        public void ClearPasswords() { multiplePasswords.ListOfPasswordDumps.Clear(); }
        public int GetCount() { return multiplePasswords.ListOfPasswordDumps.Count; }
        public byte[] ToByteArray() { return multiplePasswords.ToByteArray(); }
    }

    public class AgentSingleRuleo
    {
        private AgentSingleRule singleRule;

        public AgentSingleRuleo(string id, string rule, DateTime timestamp)
        {
            singleRule = new AgentSingleRule()
            {
                ID = id,
                Rule = rule,
                Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime())
            };
        }
        public AgentSingleRuleo(AgentSingleRule singleRule) { this.singleRule = singleRule; }
        public AgentSingleRuleo(byte[] bytes) { singleRule = AgentSingleRule.Parser.ParseFrom(bytes); }

        public AgentSingleRule GetAgentSingleRule() { return singleRule; }
        public string GetID() { return singleRule.ID; }
        public void SetID(string id) { singleRule.ID = id; }
        public string GetRule() { return singleRule.Rule; }
        public void SetRule(string rule) { singleRule.Rule = rule; }
        public DateTime GetTimestamp() { return singleRule.Timestamp != null ? singleRule.Timestamp.ToDateTime() : DateTime.UtcNow; }
        public void SetTimestamp(DateTime timestamp) { singleRule.Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()); }
        public byte[] ToByteArray() { return singleRule.ToByteArray(); }
    }

    public class AgentSingleScreenShoto
    {
        private AgentSingleScreenShots singleScreenshot;

        public AgentSingleScreenShoto(string id, string condition, DateTime timestamp, byte[] screenshot)
        {
            singleScreenshot = new AgentSingleScreenShots()
            {
                ID = id,
                Condition = condition,
                Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()),
                Screenshot = Google.Protobuf.ByteString.CopyFrom(screenshot)
            };
        }
        public AgentSingleScreenShoto(AgentSingleScreenShots singleScreenshot) { this.singleScreenshot = singleScreenshot; }
        public AgentSingleScreenShoto(byte[] bytes) { singleScreenshot = AgentSingleScreenShots.Parser.ParseFrom(bytes); }

        public AgentSingleScreenShots GetAgentSingleScreenShot() { return singleScreenshot; }
        public string GetID() { return singleScreenshot.ID; }
        public void SetID(string id) { singleScreenshot.ID = id; }
        public string GetCondition() { return singleScreenshot.Condition; }
        public void SetCondition(string condition) { singleScreenshot.Condition = condition; }
        public DateTime GetTimestamp() { return singleScreenshot.Timestamp != null ? singleScreenshot.Timestamp.ToDateTime() : DateTime.UtcNow; }
        public void SetTimestamp(DateTime timestamp) { singleScreenshot.Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()); }
        public byte[] GetScreenshot() { return singleScreenshot.Screenshot.ToByteArray(); }
        public void SetScreenshot(byte[] screenshot) { singleScreenshot.Screenshot = Google.Protobuf.ByteString.CopyFrom(screenshot); }
        public byte[] ToByteArray() { return singleScreenshot.ToByteArray(); }
    }

    public class AgentMultipleScreenShoto
    {
        private AgentMultipleScreenShots multipleScreenshots = new AgentMultipleScreenShots();

        public AgentMultipleScreenShoto(List<AgentSingleScreenShots> screenshots) { multipleScreenshots.ListOfScreenshots.Clear(); multipleScreenshots.ListOfScreenshots.AddRange(screenshots); }
        public AgentMultipleScreenShoto(List<AgentSingleScreenShoto> screenshots)
        {
            multipleScreenshots.ListOfScreenshots.Clear();
            foreach (var screenshot in screenshots) multipleScreenshots.ListOfScreenshots.Add(screenshot.GetAgentSingleScreenShot());
        }
        public AgentMultipleScreenShoto(AgentMultipleScreenShots screenshots) { this.multipleScreenshots = screenshots; }
        public AgentMultipleScreenShoto(byte[] bytes)
        {
            if (bytes != null) multipleScreenshots = AgentMultipleScreenShots.Parser.ParseFrom(bytes);
            else multipleScreenshots = new AgentMultipleScreenShots();
        }

        public List<AgentSingleScreenShoto> GetList()
        {
            var list = new List<AgentSingleScreenShoto>();
            foreach (var screenshot in multipleScreenshots.ListOfScreenshots) list.Add(new AgentSingleScreenShoto(screenshot));
            return list;
        }
        public void AddScreenshot(AgentSingleScreenShoto screenshot) { multipleScreenshots.ListOfScreenshots.Add(screenshot.GetAgentSingleScreenShot()); }
        public void ClearScreenshots() { multipleScreenshots.ListOfScreenshots.Clear(); }
        public int GetCount() { return multipleScreenshots.ListOfScreenshots.Count; }
        public byte[] ToByteArray() { return multipleScreenshots.ToByteArray(); }
    }

    public class AgentSingleCommandOutputo
    {
        private AgentSingleCommandOutput singleCommand;

        public AgentSingleCommandOutputo(string commandId, string command, string commandOutput)
        {
            singleCommand = new AgentSingleCommandOutput() { CommandID = commandId, Command = command, CommandOutput = commandOutput };
        }
        public AgentSingleCommandOutputo(AgentSingleCommandOutput singleCommand) { this.singleCommand = singleCommand; }
        public AgentSingleCommandOutputo(byte[] bytes) { singleCommand = AgentSingleCommandOutput.Parser.ParseFrom(bytes); }

        public AgentSingleCommandOutput GetAgentSingleCommandOutput() { return singleCommand; }
        public string GetCommandID() { return singleCommand.CommandID; }
        public void SetCommandID(string commandId) { singleCommand.CommandID = commandId; }
        public string GetCommand() { return singleCommand.Command; }
        public void SetCommand(string command) { singleCommand.Command = command; }
        public string GetCommandOutput() { return singleCommand.CommandOutput; }
        public void SetCommandOutput(string commandOutput) { singleCommand.CommandOutput = commandOutput; }
        public byte[] ToByteArray() { return singleCommand.ToByteArray(); }
        public override string ToString() { return "ID: " + GetCommandID() + " Command: " + GetCommand(); }
    }

    public class AgentMultipleCommandOutputso
    {
        private AgentMultipleCommandOutputs multipleCommands = new AgentMultipleCommandOutputs();

        public AgentMultipleCommandOutputso(List<AgentSingleCommandOutput> commands) { multipleCommands.ListOfCommands.Clear(); multipleCommands.ListOfCommands.AddRange(commands); }
        public AgentMultipleCommandOutputso(List<AgentSingleCommandOutputo> commands)
        {
            multipleCommands.ListOfCommands.Clear();
            foreach (var command in commands) multipleCommands.ListOfCommands.Add(command.GetAgentSingleCommandOutput());
        }
        public AgentMultipleCommandOutputso(AgentMultipleCommandOutputs commands) { this.multipleCommands = commands; }
        public AgentMultipleCommandOutputso(byte[] bytes)
        {
            if (bytes != null) multipleCommands = AgentMultipleCommandOutputs.Parser.ParseFrom(bytes);
            else multipleCommands = new AgentMultipleCommandOutputs();
        }

        public List<AgentSingleCommandOutputo> GetList()
        {
            var list = new List<AgentSingleCommandOutputo>();
            foreach (var command in multipleCommands.ListOfCommands) list.Add(new AgentSingleCommandOutputo(command));
            return list;
        }
        public void AddCommand(AgentSingleCommandOutputo command) { multipleCommands.ListOfCommands.Add(command.GetAgentSingleCommandOutput()); }
        public void ClearCommands() { multipleCommands.ListOfCommands.Clear(); }
        public int GetCount() { return multipleCommands.ListOfCommands.Count; }
        public byte[] ToByteArray() { return multipleCommands.ToByteArray(); }
    }

    public class AgentSingleOutputCountero
    {
        private AgentSingleOutputCounter singleCounter;

        public AgentSingleOutputCountero(int messageCount, int keylogCount, int historyDumpCount, int processInfoCount, int screenshotCount)
        {
            singleCounter = new AgentSingleOutputCounter()
            {
                MessageCount = messageCount,
                KeylogCount = keylogCount,
                HistoryDumpCount = historyDumpCount,
                ProcessInfoCount = processInfoCount,
                ScreenshotCount = screenshotCount
            };
        }
        public AgentSingleOutputCountero(AgentSingleOutputCounter singleCounter) { this.singleCounter = singleCounter; }
        public AgentSingleOutputCountero(byte[] bytes) { singleCounter = AgentSingleOutputCounter.Parser.ParseFrom(bytes); }

        public AgentSingleOutputCounter GetAgentSingleOutputCounter() { return singleCounter; }
        public int GetMessageCount() { return singleCounter.MessageCount; }
        public void SetMessageCount(int count) { singleCounter.MessageCount = count; }
        public int GetKeylogCount() { return singleCounter.KeylogCount; }
        public void SetKeylogCount(int count) { singleCounter.KeylogCount = count; }
        public int GetHistoryDumpCount() { return singleCounter.HistoryDumpCount; }
        public void SetHistoryDumpCount(int count) { singleCounter.HistoryDumpCount = count; }
        public int GetProcessInfoCount() { return singleCounter.ProcessInfoCount; }
        public void SetProcessInfoCount(int count) { singleCounter.ProcessInfoCount = count; }
        public int GetScreenshotCount() { return singleCounter.ScreenshotCount; }
        public void SetScreenshotCount(int count) { singleCounter.ScreenshotCount = count; }
        public byte[] ToByteArray() { return singleCounter.ToByteArray(); }
        public override string ToString()
        {
            return $"Messages: {GetMessageCount()}, Keylogs: {GetKeylogCount()}, " +
                   $"History: {GetHistoryDumpCount()}, Processes: {GetProcessInfoCount()}, " +
                   $"Screenshots: {GetScreenshotCount()}";
        }
    }

    public class AgentMultipleOutputCounterso
    {
        private AgentMultipleOutputCounter multipleCounters = new AgentMultipleOutputCounter();

        public AgentMultipleOutputCounterso(List<AgentSingleOutputCounter> counters) { multipleCounters.ListOfOutputCounters.Clear(); multipleCounters.ListOfOutputCounters.AddRange(counters); }
        public AgentMultipleOutputCounterso(List<AgentSingleOutputCountero> counters)
        {
            multipleCounters.ListOfOutputCounters.Clear();
            foreach (var counter in counters) multipleCounters.ListOfOutputCounters.Add(counter.GetAgentSingleOutputCounter());
        }
        public AgentMultipleOutputCounterso(AgentMultipleOutputCounter multipleCounters) { this.multipleCounters = multipleCounters; }
        public AgentMultipleOutputCounterso(byte[] bytes)
        {
            if (bytes != null) multipleCounters = AgentMultipleOutputCounter.Parser.ParseFrom(bytes);
            else multipleCounters = new AgentMultipleOutputCounter();
        }

        public List<AgentSingleOutputCountero> GetList()
        {
            var list = new List<AgentSingleOutputCountero>();
            foreach (var counter in multipleCounters.ListOfOutputCounters) list.Add(new AgentSingleOutputCountero(counter));
            return list;
        }
        public void AddCounter(AgentSingleOutputCountero counter) { multipleCounters.ListOfOutputCounters.Add(counter.GetAgentSingleOutputCounter()); }
        public void ClearCounters() { multipleCounters.ListOfOutputCounters.Clear(); }
        public int GetCount() { return multipleCounters.ListOfOutputCounters.Count; }
        public byte[] ToByteArray() { return multipleCounters.ToByteArray(); }
    }

    public class AgentSingleRuleHito
    {
        private AgentSingleRuleHit singleRuleHit;

        public AgentSingleRuleHito(string condition, int hits)
        {
            singleRuleHit = new AgentSingleRuleHit() { Condition = condition, Hits = hits };
        }
        public AgentSingleRuleHito(AgentSingleRuleHit singleRuleHit) { this.singleRuleHit = singleRuleHit; }
        public AgentSingleRuleHito(byte[] bytes) { singleRuleHit = AgentSingleRuleHit.Parser.ParseFrom(bytes); }

        public AgentSingleRuleHit GetAgentSingleRuleHit() { return singleRuleHit; }
        public string GetCondition() { return singleRuleHit.Condition; }
        public void SetCondition(string condition) { singleRuleHit.Condition = condition; }
        public int GetHits() { return singleRuleHit.Hits; }
        public void SetHits(int hits) { singleRuleHit.Hits = hits; }
        public byte[] ToByteArray() { return singleRuleHit.ToByteArray(); }
        public override string ToString() { return $"Condition: {GetCondition()} Hits: {GetHits()}"; }
    }

    public class AgentMultipleRuleHitso
    {
        private AgentMultipleRuleHits multipleRuleHits = new AgentMultipleRuleHits();

        public AgentMultipleRuleHitso(List<AgentSingleRuleHit> ruleHits) { multipleRuleHits.ListOfRuleHits.Clear(); multipleRuleHits.ListOfRuleHits.AddRange(ruleHits); }
        public AgentMultipleRuleHitso(List<AgentSingleRuleHito> ruleHits)
        {
            multipleRuleHits.ListOfRuleHits.Clear();
            foreach (var ruleHit in ruleHits) multipleRuleHits.ListOfRuleHits.Add(ruleHit.GetAgentSingleRuleHit());
        }
        public AgentMultipleRuleHitso(AgentMultipleRuleHits multipleRuleHits) { this.multipleRuleHits = multipleRuleHits; }
        public AgentMultipleRuleHitso(byte[] bytes)
        {
            if (bytes != null) multipleRuleHits = AgentMultipleRuleHits.Parser.ParseFrom(bytes);
            else multipleRuleHits = new AgentMultipleRuleHits();
        }

        public List<AgentSingleRuleHito> GetList()
        {
            var list = new List<AgentSingleRuleHito>();
            foreach (var ruleHit in multipleRuleHits.ListOfRuleHits) list.Add(new AgentSingleRuleHito(ruleHit));
            return list;
        }
        public void AddRuleHit(AgentSingleRuleHito ruleHit) { multipleRuleHits.ListOfRuleHits.Add(ruleHit.GetAgentSingleRuleHit()); }
        public void ClearRuleHits() { multipleRuleHits.ListOfRuleHits.Clear(); }
        public int GetCount() { return multipleRuleHits.ListOfRuleHits.Count; }
        public byte[] ToByteArray() { return multipleRuleHits.ToByteArray(); }
    }
}