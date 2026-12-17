namespace Lab3_Hunter
{
    public class HuntResult
    {
        public bool Executed { get; }
        public bool IsSuccess { get; }
        public string PreyName { get; }
        public int GoldEarned { get; }
        public int HealthLost { get; }
        public string Message { get; }

        public HuntResult(bool executed, bool isSuccess, string preyName, int goldEarned, int healthLost, string message)
        {
            Executed = executed;
            IsSuccess = isSuccess;
            PreyName = preyName;
            GoldEarned = goldEarned;
            HealthLost = healthLost;
            Message = message;
        }
    }
}
