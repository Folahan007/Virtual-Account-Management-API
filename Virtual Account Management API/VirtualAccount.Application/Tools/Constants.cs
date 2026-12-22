namespace Virtual_Account_Management_API.VirtualAccount.Application.Tools
{
    public class Constants
    {
        public const string SpiderBank = "2Web";
        public const string Fadipe = "2FAD";
        public const string Bearer = "Bearer";

        public const string DefaultAccountName = "Virtual Account";


        public static IReadOnlyDictionary<string, string> BankCodeToNameMapping = new Dictionary<string, string>
        {
            { Constants.Fadipe, "Fadipe"},
            { Constants.SpiderBank, "Web"},
        };
    }
}   