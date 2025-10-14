using Base62;

namespace NodeManager
{
    public class ReadingRules
    {
        public static string betweenStrings(string text, string start, string end)
        {
            int p1 = text.IndexOf(start) + start.Length;
            int p2 = text.IndexOf(end, p1);

            if (end == "") return (text.Substring(p1));
            else return text.Substring(p1, p2 - p1);
        }
        public static void ifThread(List<Func<bool>> conditions, List<Action> actions)
        {
            while (true)
            {
                bool boolean = true;
                Thread.Sleep(1000);
                for (int i = 0; i < conditions.Count; i++)
                {
                    boolean = boolean && conditions[i]();
                }
                if (boolean)
                {
                    for (int j = 0; j < actions.Count; j++)
                    {
                        actions[j]();
                    }
                }
            }
        }
        // later we are going to make a new classes for those types of functions
        private static bool ClockChecker(string[] argss, string required)
        {
            switch (argss[0])
            {
                case "Hour":
                    int currentHour = DateTime.Now.Hour;
                    int requiredHour = int.Parse(required);
                    return currentHour == requiredHour;
                case "Minute":
                    int currentMinute = DateTime.Now.Minute;
                    int requiredMinute = int.Parse(required);
                    return currentMinute == requiredMinute;;
                case "Second":
                    int currentSecond = DateTime.Now.Second;
                    int requiredSecond = int.Parse(required);
                    return currentSecond == requiredSecond;
                case "FullTime":
                    string currentTime = DateTime.Now.ToString("HH:mm:ss");
                    return currentTime == required;
                default:
                    Console.WriteLine("Unknown time argument");
                    return false;
            }
        }
        //public static void EveryChecking(string everyString) {
        //    string everyCondition = betweenStrings(everyString, "[", "]");
        //    int seconds = 0;
        //    if (everyCondition.StartsWith("Timer"))
        //    {
        //        seconds = int.Parse(betweenStrings(everyCondition, "Timer(", ")"));
        //        Console.WriteLine("Timer seconds: " + seconds);
        //    }
        //    Console.WriteLine("every: " + everyCondition);
        //    string doEvery = betweenStrings(everyString, "{", "}");
        //    Console.WriteLine("doEvery: " + doEvery);
        //    if (doEvery.StartsWith("print"))
        //    {
        //        string toPrint = betweenStrings(doEvery, "print(", ")");
        //        Thread printThread = new Thread(() => RunEverySeconds(seconds, , toPrint));
        //        printThread.Start();
        //    }
        //}
        public static void IfChecking(string ifString, bool conditionMet)
        {
            
            string condition = betweenStrings(ifString, "[", "]");

            List<Func<bool>> ConditionsActions = new List<Func<bool>>();
            List<Action> ActionsForActions = new List<Action>();

            Console.WriteLine("condition: " + condition);
            if (condition.Contains('='))
            {
                string[] varible = condition.Split(" == ");
                Console.WriteLine(varible[0]);
                string[] dataArg = varible[0].Split(".");
                switch (dataArg[0])
                {
                    case "Clock":
                        ConditionsActions.Add(() => ClockChecker(dataArg.Skip(1).ToArray(), varible[1]));
                        //if (conditionMet)
                        //{
                        //    Console.WriteLine("Clock Condition Met");
                        //}
                        //else
                        //{
                        //    Console.WriteLine("Clock Condition Not Met");
                        //    return;
                        //}
                        break;
                    default:

                        // if there will be some special cases that will require that if like Browser.CurrentSite 
                        if (varible[1].Contains('"'))
                        {
                            var base62Converter = new Base62Converter();

                            Console.WriteLine(base62Converter.Decode(betweenStrings(condition, '"'.ToString(), '"'.ToString())));
                        }
                        else
                        {
                            Console.WriteLine(varible[1]);
                        }
                        break;

                }
            }
            string dos = betweenStrings(ifString, "{", "}");
            string[] actions = dos.Split("; ");
            foreach (string action in actions)
            {
                Console.WriteLine(action);
                string[] subactions = action.Split(".");
                string category = subactions[0];
                switch (category)
                {
                    case "Test":
                        ActionsForActions.Add(new Action(() => Test(subactions.Skip(1).ToArray())));
                        break;
                }
            }
            Thread Thread = new Thread(() => ifThread(ConditionsActions, ActionsForActions));
            Thread.Start();

        }

        public static void RunEverySeconds(int seconds, Action<string> action, string output)
        {
            while (true)
            {
                action(output);
                Thread.Sleep(seconds * 1000);
            }
        }
        public static void Test(string[] argss)
        {
            string[] temp = argss[0].Split("(");
            string FuncName = temp[0];
            string FuncArg = betweenStrings(argss[0], "(", ")");
            Console.WriteLine(FuncName);
            switch (FuncName)
            {
                case "Print":
                    Console.WriteLine(FuncArg);
                    break;
            }
        }
    }
}
