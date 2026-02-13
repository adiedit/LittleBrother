using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;

namespace Serialize_Protobuf_Management
{
    public class userInfoo {
        private UserInfo userInfo;
        public userInfoo(string username,string FirstName,string LastName, string desciption, DateTime timestamp, List<string> connected_computers) {
            userInfo = new UserInfo() {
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

        public void SetConnectedComputers(List<string> computerIds) {
            userInfo.ComputerIds.Clear();
            userInfo.ComputerIds.AddRange(computerIds);
        }

        public byte[] ToByteArray() {
            return userInfo.ToByteArray();
        }
    }
    public class ChangeUserInfoo {
        private ChangeUserInfo changes;

        public ChangeUserInfoo(string ChangedUsername, string ChangedFirstName, string ChangedLastName, string ChangedDescription) {
            changes = new ChangeUserInfo { ChangedUsername = ChangedUsername, ChangedFirstname = ChangedFirstName, ChangedLastName = ChangedLastName, ChangedDescription = ChangedDescription };
        }
        public ChangeUserInfoo(ChangeUserInfo ChangeduserInfo) {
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
}
