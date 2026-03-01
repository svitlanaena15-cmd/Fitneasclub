using System;
using System.Threading.Tasks;
using FitnessClub.DAL;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.UI
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // DI setup (simple for console)
            var serviceProvider = new ServiceCollection()
                .AddDbContext<FitnessDbContext>(options => options.UseSqlite("Data Source=fitness.db"))
                .AddScoped<IUnitOfWork, UnitOfWork>()
                .AddScoped<IClientService, ClientService>()
                .AddScoped<IMembershipService, MembershipService>()
                .AddScoped<IVisitService, VisitService>()
                .AddScoped<IReservationService, ReservationService>()
                .AddScoped<IClubLocationService, ClubLocationService>()
                .AddScoped<IClassScheduleService, ClassScheduleService>()
                .BuildServiceProvider();

            // Migrate DB
            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<FitnessDbContext>();
                await db.Database.MigrateAsync();
            }

            var ui = new UserInterface(serviceProvider);
            await ui.RunAsync();
        }
    }
}