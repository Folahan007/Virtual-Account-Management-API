using Microsoft.EntityFrameworkCore;
using Virtual_Account_Management_API.VirtualAccount.Domain.Entities;

namespace Virtual_Account_Management_API.Infrastructure.Database
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<MerchantAccountEntity> MerchantAccounts  { get; set;}
        public DbSet<BankDetails> BankDetails { get; set; }
 
       // public DbSet<Transaction> Transactions { get; set; }

    }
}
