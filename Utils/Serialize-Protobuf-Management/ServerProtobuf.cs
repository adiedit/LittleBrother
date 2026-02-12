using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;

namespace Serialize_Protobuf_Management
{
    public class BasicInfoo {
        private BasicInfo basicInfo;
        public BasicInfoo(string username,string FirstName,string LastName, string desciption, DateTime timestamp, List<string> connected_computers) {
            basicInfo = new BasicInfo() {
                Username = username,
                Firstname = FirstName,
                Lastname = LastName,
                Description = desciption,
                Timestamp = Timestamp.FromDateTime(timestamp.ToUniversalTime())
            };
            basicInfo.ComputerIds.AddRange(connected_computers);
        }

        public BasicInfoo(BasicInfo basicInfo)
        {
            this.basicInfo = basicInfo;
        }

        public BasicInfoo(byte[] byteArray)
        {
            basicInfo = BasicInfo.Parser.ParseFrom(byteArray);
        }

        public string GetUsername() { return basicInfo.Username; }

        public void SetUsername(string username) { basicInfo.Username = username; }

        public string GetFirstName() { return basicInfo.Firstname; }

        public void SetFirstName(string FirstName) { basicInfo.Firstname = FirstName; }

        public string GetLastName() { return basicInfo.Lastname; }

        public void SetLastName(string lastname) { basicInfo.Lastname = lastname; }

        public string GetDescription() { return basicInfo.Description; }

        public void SetDescription(string description) { basicInfo.Description = description; }

        public DateTime GetTimestamp() { return basicInfo.Timestamp.ToDateTime(); }

        public void SetTimestamp(DateTime timestamp) { basicInfo.Timestamp = Timestamp.FromDateTime(timestamp); }
        public List<string> GetConnectedComputers() { return basicInfo.ComputerIds.ToList(); }

        public void SetConnectedComputers(List<string> computerIds) {
            basicInfo.ComputerIds.Clear();
            basicInfo.ComputerIds.AddRange(computerIds);
        }

        public byte[] ToByteArray() {
            return basicInfo.ToByteArray();
        }
    }
}
