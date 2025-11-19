using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartExpenseTracker.Domain.Interfaces;
using SmartExpenseTracker.Infrastructure.Data;
using SmartExpenseTracker.Infrastructure.Repositories;

namespace SmartExpenseTracker.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,IConfiguration configuration)
        {
            //Database configuration can be added here using the configuration parameter
            services.AddDbContext<ApplicationDbContext>(options=>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Register infrastructure services, database contexts, repositories, etc.
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<ICategoryRepository, CategoryRespository>();
            services.AddScoped<IBudgetRepository, BudgetRepository>();
            services.AddScoped<IReceiptRepository, ReceiptRepository>();
            services.AddScoped<IUnitOfWorks, UnitOfWork>();

            // Add other infrastructure services as needed

            return services;
        }
    }
}
