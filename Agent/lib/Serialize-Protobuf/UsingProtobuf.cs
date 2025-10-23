using Google.Protobuf;

namespace UsingProtobuf
{
    public class RuleIndicatorr { 

        private RuleIndicator ruleIndicator;
        public RuleIndicatorr(string Condition, string Action) { 
            ruleIndicator = new RuleIndicator {Condition = Condition, Action = Action};
        }
        public string GetCondition() {
            return ruleIndicator.Condition;
        }
        public void SetCondition(string condition) {
            ruleIndicator.Condition = condition;
        }
        public string GetAction() {
            return ruleIndicator.Action;
        }
        public void SetAction(string action) {
            ruleIndicator.Action = action;
        }
        public byte[] ToByteArray() {
            return ruleIndicator.ToByteArray();
        }
        public RuleIndicator GetRuleIndicator() { return ruleIndicator; }

        public void FromByteArray(byte[] data) {
            ruleIndicator = RuleIndicator.Parser.ParseFrom(data);
        }
    }
    public class SimpleStringOutputt {

        private SimpleStringOutput simpleStringOutput;
        public SimpleStringOutputt(RuleIndicatorr ruleIndicatorr, string Output) {
            simpleStringOutput = new SimpleStringOutput {RuleIndicator = ruleIndicatorr.GetRuleIndicator() , Output = Output };
        }
        public SimpleStringOutputt(RuleIndicator ruleIndicator, string Output)
        {
            simpleStringOutput = new SimpleStringOutput { RuleIndicator = ruleIndicator, Output = Output };
        }
        public string GetOutput() {
            return simpleStringOutput.Output;
        }
        public void SetOutput(string output) {
            simpleStringOutput.Output = output;
        }
        public byte[] ToByteArray() {
            return simpleStringOutput.ToByteArray();
        }
        public SimpleStringOutput GetSimpleStringOutput() { return simpleStringOutput; }
        public void FromByteArray(byte[] data) {
            simpleStringOutput = SimpleStringOutput.Parser.ParseFrom(data);
        }
    }
}
