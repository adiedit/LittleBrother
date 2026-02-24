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

        public userInfoo(UserInfo userInfo)
        {
            this.userInfo = userInfo;
        }

        public userInfoo(byte[] byteArray)
        {
            userInfo = UserInfo.Parser.ParseFrom(byteArray);
        }

        public string GetUsername() { return userInfo.Username; }

        public void SetUsername(string username) { userInfo.Username = username; }

        public string GetFirstName() { return userInfo.Firstname; }

        public void SetFirstName(string FirstName) { userInfo.Firstname = FirstName; }

        public string GetLastName() { return userInfo.Lastname; }

        public void SetLastName(string lastname) { userInfo.Lastname = lastname; }

        public string GetDescription() { return userInfo.Description; }

        public void SetDescription(string description) { userInfo.Description = description; }

        public DateTime GetTimestamp() { return userInfo.Timestamp.ToDateTime(); }

        public void SetTimestamp(DateTime timestamp) { userInfo.Timestamp = Timestamp.FromDateTime(timestamp); }
        public List<string> GetConnectedComputers() { return userInfo.ComputerIds.ToList(); }

        public void SetConnectedComputers(List<string> computerIds)
        {
            userInfo.ComputerIds.Clear();
            userInfo.ComputerIds.AddRange(computerIds);
        }

        public byte[] ToByteArray()
        {
            return userInfo.ToByteArray();
        }
    }
    public class ChangeUserInfoo
    {
        private ChangeUserInfo changes;

        public ChangeUserInfoo(string ChangedUsername, string ChangedFirstName, string ChangedLastName, string ChangedDescription)
        {
            changes = new ChangeUserInfo { ChangedUsername = ChangedUsername, ChangedFirstname = ChangedFirstName, ChangedLastName = ChangedLastName, ChangedDescription = ChangedDescription };
        }
        public ChangeUserInfoo(ChangeUserInfo ChangeduserInfo)
        {
            changes = ChangeduserInfo;
        }

        public ChangeUserInfoo(byte[] byteArray)
        {
            changes = ChangeUserInfo.Parser.ParseFrom(byteArray);
        }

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

        public AgentSingleInfoo(AgentSingleInfo singleInfo)
        {
            this.singleInfo = singleInfo;
        }

        public AgentSingleInfoo(byte[] bytes)
        {
            singleInfo = AgentSingleInfo.Parser.ParseFrom(bytes);
        }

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
        public AgentSingleListInfoo(string computer_id, string client_id = "", bool isOnline = false, bool isRequireSupport = false, string version = "1.0")
        {
            this.singleInfo = new AgentSingleListInfo() { ComputerId = computer_id, ClientId = client_id, IsOnline = isOnline, IsRequireSupport = isRequireSupport, Version = version };
        }

        public AgentSingleListInfoo(AgentSingleListInfo singleInfo)
        {
            this.singleInfo = singleInfo;
        }

        public AgentSingleListInfoo(byte[] bytes)
        {
            singleInfo = AgentSingleListInfo.Parser.ParseFrom(bytes);
        }

        public AgentSingleListInfo GetAgentSingleInfo() { return singleInfo; }

        public string GetComputerID() { return singleInfo.ComputerId; }
        public void SetComputerID(string computerID) { singleInfo.ComputerId = computerID; }
        public string GetClientID() { return singleInfo.ClientId; }
        public void SetClientID(string clientID) { singleInfo.ClientId = clientID; }

        public bool IsOnline() { return singleInfo.IsOnline; }
        public void IsOnline(bool isOnline) { singleInfo.IsOnline = isOnline; }

        public bool IsRequireSupport() { return singleInfo.IsRequireSupport; }

        public string GetVersion() { return singleInfo.Version; }
        public byte[] ToByteArray() { return singleInfo.ToByteArray(); }

    }
    public class AgentListInfoo
    {
        private AgentListInfo listInfo = new AgentListInfo();

        public AgentListInfoo(List<AgentSingleListInfo> list)
        {
            listInfo.ListOfAgentinfo.Clear();
            listInfo.ListOfAgentinfo.AddRange(list);
        }

        public AgentListInfoo(List<AgentSingleListInfoo> list)
        {
            listInfo.ListOfAgentinfo.Clear();
            foreach (var l in list)
            {
                listInfo.ListOfAgentinfo.Add(l.GetAgentSingleInfo());
            }
        }

        public AgentListInfoo(AgentListInfo listInfo)
        {
            this.listInfo = listInfo;
        }

        public AgentListInfoo(byte[] bytes)
        {
            listInfo = AgentListInfo.Parser.ParseFrom(bytes);
        }

        public List<AgentSingleListInfoo> GetList()
        {
            List<AgentSingleListInfoo> list = new List<AgentSingleListInfoo>();
            foreach (var i in listInfo.ListOfAgentinfo)
            {
                list.Add(new AgentSingleListInfoo(i));
            }
            return list;
        }
        public void SetList(List<AgentSingleListInfoo> list)
        {
            listInfo.ListOfAgentinfo.Clear();
            foreach (var l in list)
            {
                listInfo.ListOfAgentinfo.Add(l.GetAgentSingleInfo());
            }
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

        public AgentSingleMessagee(AgentSingleMessage singleMessage)
        {
            this.singleMessage = singleMessage;
        }

        public AgentSingleMessagee(byte[] bytes)
        {
            singleMessage = AgentSingleMessage.Parser.ParseFrom(bytes);
        }

        public AgentSingleMessage GetAgentSingleMessage() { return singleMessage; }

        public string GetID() { return singleMessage.ID; }
        public void SetID(string id) { singleMessage.ID = id; }

        public string GetCondition() { return singleMessage.Condition; }
        public void SetCondition(string condition) { singleMessage.Condition = condition; }

        public Google.Protobuf.WellKnownTypes.Timestamp GetTimestamp() { return singleMessage.Timestamp; }
        public void SetTimestamp(Google.Protobuf.WellKnownTypes.Timestamp timestamp) { singleMessage.Timestamp = timestamp; }

        public string GetMessage() { return singleMessage.Message; }
        public void SetMessage(string message) { singleMessage.Message = message; }

        public byte[] ToByteArray() { return singleMessage.ToByteArray(); }

        public override string ToString()
        {
            return "ID: " + GetID() + " ReceivedTime: " + GetTimestamp();
        }
    }
    public class AgentMultipleMessagess
    {
        private AgentMultipleMessages multipleMessages = new AgentMultipleMessages();

        public AgentMultipleMessagess(List<AgentSingleMessage> list)
        {
            multipleMessages.ListOfMessages.Clear();
            multipleMessages.ListOfMessages.AddRange(list);
        }

        public AgentMultipleMessagess(List<AgentSingleMessagee> list)
        {
            multipleMessages.ListOfMessages.Clear();
            foreach (var l in list)
            {
                multipleMessages.ListOfMessages.Add(l.GetAgentSingleMessage());
            }
        }

        public AgentMultipleMessagess(AgentMultipleMessages multipleMessages)
        {
            this.multipleMessages = multipleMessages;
        }

        public AgentMultipleMessagess(byte[] bytes)
        {
            multipleMessages = AgentMultipleMessages.Parser.ParseFrom(bytes);
        }

        public List<AgentSingleMessagee> GetList()
        {
            List<AgentSingleMessagee> list = new List<AgentSingleMessagee>();
            foreach (var m in multipleMessages.ListOfMessages)
            {
                list.Add(new AgentSingleMessagee(m));
            }
            return list;
        }

        public void SetList(List<AgentSingleMessagee> list)
        {
            multipleMessages.ListOfMessages.Clear();
            foreach (var l in list)
            {
                multipleMessages.ListOfMessages.Add(l.GetAgentSingleMessage());
            }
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

        public AgentSingleKeylogIntervalo(AgentSingleKeylogInterval singleKeylog)
        {
            this.singleKeylog = singleKeylog;
        }

        public AgentSingleKeylogIntervalo(byte[] bytes)
        {
            singleKeylog = AgentSingleKeylogInterval.Parser.ParseFrom(bytes);
        }

        public AgentSingleKeylogInterval GetAgentSingleKeylogInterval() { return singleKeylog; }

        public string GetID() { return singleKeylog.ID; }
        public void SetID(string id) { singleKeylog.ID = id; }

        public string GetCondition() { return singleKeylog.Condition; }
        public void SetCondition(string condition) { singleKeylog.Condition = condition; }

        public Timestamp GetTimestamp() { return singleKeylog.Timestamp; }
        public void SetTimestamp(DateTime timestamp) { singleKeylog.Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime()); }

        public string GetKeyInterval() { return singleKeylog.KeyInterval; }
        public void SetKeyInterval(string keyInterval) { singleKeylog.KeyInterval = keyInterval; }

        public byte[] ToByteArray() { return singleKeylog.ToByteArray(); }

        public override string ToString()
        {
            return "ID: " + GetID() + " ReceivedTime: " + GetTimestamp();
        }
    }

    public class AgentMultipleKeylogIntervalo
    {
        private AgentMultipleKeylogInterval multipleKeylogs = new AgentMultipleKeylogInterval();

        public AgentMultipleKeylogIntervalo(List<AgentSingleKeylogInterval> keylogs)
        {
            multipleKeylogs.ListOfKeylogs.Clear();
            multipleKeylogs.ListOfKeylogs.AddRange(keylogs);
        }

        public AgentMultipleKeylogIntervalo(List<AgentSingleKeylogIntervalo> keylogs)
        {
            multipleKeylogs.ListOfKeylogs.Clear();
            foreach (var keylog in keylogs)
            {
                multipleKeylogs.ListOfKeylogs.Add(keylog.GetAgentSingleKeylogInterval());
            }
        }

        public AgentMultipleKeylogIntervalo(AgentMultipleKeylogInterval keylogs)
        {
            this.multipleKeylogs = keylogs;
        }

        public AgentMultipleKeylogIntervalo(byte[] bytes)
        {
            multipleKeylogs = AgentMultipleKeylogInterval.Parser.ParseFrom(bytes);
        }

        public List<AgentSingleKeylogIntervalo> GetList()
        {
            List<AgentSingleKeylogIntervalo> list = new List<AgentSingleKeylogIntervalo>();
            foreach (var keylog in multipleKeylogs.ListOfKeylogs)
            {
                list.Add(new AgentSingleKeylogIntervalo(keylog));
            }
            return list;
        }

        public void AddKeylog(AgentSingleKeylogIntervalo keylog)
        {
            multipleKeylogs.ListOfKeylogs.Add(keylog.GetAgentSingleKeylogInterval());
        }

        public void ClearKeylogs()
        {
            multipleKeylogs.ListOfKeylogs.Clear();
        }

        public int GetCount()
        {
            return multipleKeylogs.ListOfKeylogs.Count;
        }

        public byte[] ToByteArray()
        {
            return multipleKeylogs.ToByteArray();
        }
    }
}
