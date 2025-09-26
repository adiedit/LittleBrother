using Google.Protobuf;

namespace UsingProtobuf
{
    public class ProgramInfoClass
    {
        private ProgramInfo program;
        public ProgramInfoClass()
        { 
            program = new ProgramInfo();
        }

        public ProgramInfoClass(ProgramInfo program)
        {
            this.program = program;
        }

        public ProgramInfoClass(string name,string fullPath,int lunchTime)
        {
            program = new ProgramInfo() { Name = name, FullPath = fullPath, LunchTime = lunchTime};
        }

        public string GetName()
        {
            return program.Name;
        }
        public string GetFullPath()
        {
            return program.FullPath;
        }
        public long GetLunchTime()
        {
            return program.LunchTime;
        }

        public void SetName(string name)
        {
            program.Name = name;
        }
        public void SetFullPath(string fullPath)
        {
            program.FullPath = fullPath;
        }
        public void SetLunchTime(int lunchTime)
        {
            program.LunchTime = lunchTime;
        }
        public byte[] ToByteArray()
        {
            return program.ToByteArray();
        }
        public override string ToString()
        {
            return program.ToString();
        }
    }
}
