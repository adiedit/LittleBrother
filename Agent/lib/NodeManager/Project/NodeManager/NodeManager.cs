using Base62;
using System;
using System.Data;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NodeManager
{
    public class ReadingRules
    {
        private static List<List<byte[]>> ListOfListMessages = new List<List<byte[]>>();
        public static void readAndExecuteRules(string ruleString) {
            string rule = betweenStrings(ruleString, "<rule>", "</rule>");
            var ifs = Regex.Matches(rule, @"<if>(.*?)</if>");
            foreach (Match iff in ifs) {
                IfChecking(iff.Groups[1].Value);
            }
            string temp = Regex.Replace(rule, @"<if>.*?</if>", "", RegexOptions.Singleline);
            var everys = Regex.Matches(temp, @"<every>(.*?)</every>");
            foreach (Match every in everys) {
                EveryChecking(every.Groups[1].Value);
            }
        }

        public static string betweenStrings(string text, string start, string end)
        {
            int p1 = text.IndexOf(start) + start.Length;
            int p2 = text.IndexOf(end, p1);

            if (end == "") return (text.Substring(p1));
            else return text.Substring(p1, p2 - p1);
        }
        public static void ifThread(List<Func<bool>> conditions, List<Action> actions)
        {
            bool ThreadIsRunning = false;
            while (true)
            {
                bool boolean = true;
                Thread.Sleep(1000);
                for (int i = 0; i < conditions.Count; i++)
                {
                    boolean = boolean && conditions[i]();
                }
                if (!ThreadIsRunning)
                {
                    Thread Threadd = new Thread(() => ifActionThread(actions, boolean));
                    Threadd.Start();
                    ThreadIsRunning = true;
                }
                if(!boolean)
                    ThreadIsRunning = false;
            }
        }
        private static void ifActionThread(List<Action> actions, bool boolean) {
            bool isRunned = false;
            while (boolean)
            {
                if (!isRunned) {
                    for (int j = 0; j < actions.Count; j++)
                    {
                        actions[j]();
                    }
                    isRunned = true;
                }
            }
        }
         
        public static void EveryThread(int seconds, List<Action> actions)
        {
            while (true)
            {
                Thread.Sleep(seconds * 1000);
                for (int j = 0; j < actions.Count; j++)
                {
                    actions[j]();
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
        private static void ActionsChecking(List<Action> ActionsForActions, string ActionString, string Condition) { 
            string[] actions = ActionString.Split("; ");
            foreach (string action in actions)
            {
                Console.WriteLine(action);
                string[] subactions = action.Split(".");
                string category = subactions[0];
                switch (category)
                {
                    case "Test":
                        ActionsForActions.Add(new Action(() => Test(subactions.Skip(1).ToArray(), Condition)));
                        break;
                }
            }
        }

        public static void EveryChecking(string everyString, string AdditionalCondition = "")
        {
            List<Action> ActionsForActions = new List<Action>();

            string everySeconds = betweenStrings(everyString, "[", "]");
            int seconds = int.Parse(everySeconds);
            
            string doEvery = betweenStrings(everyString, "{", "}");
            ActionsChecking(ActionsForActions, doEvery, $"{AdditionalCondition} every[{everySeconds}]");
                
            Thread Thread = new Thread(() => EveryThread(seconds, ActionsForActions));
            Thread.Start();
            
        }

        
        public static void IfChecking(string ifString)
        {
            string ConditionsString = betweenStrings(ifString, "[", "]");
            string[] conditions = ConditionsString.Split(" && ");

            List<Func<bool>> ConditionsActions = new List<Func<bool>>();
            List<Action> ActionsForActions = new List<Action>();
            foreach (string condition in conditions)
            {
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
            }
            if (ifString.Contains("<every>"))
            {
                var everys = Regex.Matches(ifString, @"<every>(.*?)</every>");
                foreach (Match every in everys)
                {
                    ActionsForActions.Add(() => EveryChecking(every.Groups[1].Value, ConditionsString));
                }
                string temp = Regex.Replace(ifString, @"<every>.*?</every>", "", RegexOptions.Singleline);
                string dos1 = betweenStrings(ifString, "{", "}");
                ActionsChecking(ActionsForActions, dos1, ConditionsString);
                Thread Thread1 = new Thread(() => ifThread(ConditionsActions, ActionsForActions));
                Thread1.Start();
            }
            else
            {
                string dos = betweenStrings(ifString, "{", "}");
                ActionsChecking(ActionsForActions, dos, ConditionsString);
                Thread Thread = new Thread(() => ifThread(ConditionsActions, ActionsForActions));
                Thread.Start();
            }
        }

        public static void Test(string[] argss, string Condition)
        {
            string[] temp = argss[0].Split("(");
            string FuncName = temp[0];
            string FuncArg = betweenStrings(argss[0], "(", ")");
            string FullActionName = "Test.";
            switch (FuncName)
            {
                case "Print":
                    FullActionName += "Print";
                    Console.WriteLine($"RuleIndicator: {Condition}:{FullActionName}");
                    Console.WriteLine(FuncArg);
                    break;
            }
        }
    }
}
