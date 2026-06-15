namespace Virtual_Account_Management_API.VirtualAccount.Application.Tools
{
    public class BankHelpers
    {
        public static string GetBankName(string bankCode)
        {
            Constants.BankCodeToNameMapping.TryGetValue(bankCode, out var bankName);
            return bankName;
        }
    }
}
