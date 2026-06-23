namespace Virtual_Account_Management_API.VirtualAccount.Application.Tools
{
    public class Constants
    {
        public const string Access = "2101";
        public const string GTB = "257Z";
        public const string Providus = "2057";
        public const string UBA = "2070";
        public const string Wema = "2071";
        public const string Zenith = "2FDL";
        public const string Peter = "2F0L";
        public const string Fadipe = "2FAD";
        public const string Bearer = "Bearer";

        public const string DefaultAccountName = "Virtual Account";


        public static IReadOnlyDictionary<string, string> BankCodeToNameMapping = new Dictionary<string, string>
        {
            { Constants.Access, "Access" },
            { Constants.GTB, "GTB" },
            { Constants.Fadipe, "Fadipe"},
            { Constants.Peter, "Web"},
            { Constants.Providus, "Providus" },
            { Constants.UBA, "UBA" },
            { Constants.Wema, "Wema" },
            { Constants.Zenith, "Zenith" }
        };
    }
}   