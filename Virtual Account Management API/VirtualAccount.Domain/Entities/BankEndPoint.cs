using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Virtual_Account_Management_API.VirtualAccount.Domain.Entities
{
    public class BankEndPoint
    {        
        public int Id { get; set; }
        public string BankCode { get; set; }
        public string Type { get; set; }
        public string EndPoint { get; set; }
        
        [ForeignKey(nameof(BankCode))]
        public virtual BankDetails BankDetails { get; set; }
    }
      
}

