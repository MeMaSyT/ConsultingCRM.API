namespace ConsultingCRM.Core.Results
{
    public class BuisnesException : Exception
    {
        public static readonly BuisnesException BUISNES_ERROR_BY_DB = new BuisnesException(0, "ErrorInDatabase");

        public string stacktrace;
        public int statusCode;

        public BuisnesException(int statusCode, string message, string stacktrace = "") : base(message)
        {
            this.statusCode = statusCode;
            this.stacktrace = stacktrace;
        }
        public BuisnesException(DbException dbEx) : base(BUISNES_ERROR_BY_DB.Message)
        {
            statusCode = dbEx.statusCode;
            stacktrace = "->:" + dbEx.Message;
        }
        public string GetInfo()
        {
            return $"Error {statusCode}: {Message} \n->: {stacktrace}";
        }
        public void AddStacktrace(string info)
        {
            stacktrace += $"\n->: {info}";
        }
    }
}
