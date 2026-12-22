using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Bank_Services;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Implementation;
using Virtual_Account_Management_API.VirtualAccount.Application.Services.Business_Logic.Interfaces;

namespace Virtual_Account_Management_API.VirtualAccount.Infrastructure.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddHttpClient();

            services.AddScoped<IHttpClientService,HttpClientService>();
            services.AddScoped<ISpiderService, SpiderService>();
            //services.AddScoped<ILogger>();

            return services;
        }

        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAccountService, AccountService>();

            return services;
        }
    }
    
}
