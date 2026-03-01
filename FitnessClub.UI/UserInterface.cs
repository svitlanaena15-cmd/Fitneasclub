using System;
using System.Threading.Tasks;
using FitnessClub.BLL.Services;
using FitnessClub.BLL.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace FitnessClub.UI
{
    public class UserInterface
    {
        private readonly IServiceProvider _serviceProvider;

        public UserInterface(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task RunAsync()
                {
                    while (true)
                    {
                        Console.WriteLine("\n1. Add Client");
                        Console.WriteLine("2. Add Location");
                        Console.WriteLine("3. Purchase Membership");
                        Console.WriteLine("4. Make Reservation");
                        Console.WriteLine("5. Register Visit");
                        Console.WriteLine("6. List Clients");
                        Console.WriteLine("7. List Locations");
                        Console.WriteLine("9. Add Schedule");           // новий
                        Console.WriteLine("10. List Schedules");        // новий
                        Console.WriteLine("8. Exit");
                        var choice = Console.ReadLine()?.Trim();

                        try
                        {
                            switch (choice)
                            {
                                case "1": await AddClientAsync(); break;
                                case "2": await AddLocationAsync(); break;
                                case "3": await PurchaseMembershipAsync(); break;
                                case "4": await MakeReservationAsync(); break;
                                case "5": await RegisterVisitAsync(); break;
                                case "6": await ListClientsAsync(); break;
                                case "7": await ListLocationsAsync(); break;
                                case "9": await AddScheduleAsync(); break;          // новий
                                case "10": await ListSchedulesAsync(); break;       // новий
                                case "8": return;
                                default: Console.WriteLine("Invalid choice"); break;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}. Try again.");
                        }
                    }
                }

        private async Task AddClientAsync()
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();
            var service = _serviceProvider.GetService<IClientService>();
            var added = await service.AddClientAsync(new ClientDto { Name = name });
            Console.WriteLine($"Client added with ID: {added.Id}");
        }

        private async Task PurchaseMembershipAsync()
        {
            Console.Write("Client ID: ");
            int clientId = int.Parse(Console.ReadLine());
            Console.Write("Is Network (true/false): ");
            bool isNetwork = bool.Parse(Console.ReadLine());
            Console.Write("Expiry Date (yyyy-mm-dd): ");
            DateTime expiry = DateTime.Parse(Console.ReadLine());
            Console.Write("Home Location ID (or 0 for network): ");
            int homeLoc = int.Parse(Console.ReadLine());
            var dto = new MembershipDto { ClientId = clientId, IsNetwork = isNetwork, ExpiryDate = expiry, HomeLocationId = homeLoc == 0 ? null : homeLoc };
            var service = _serviceProvider.GetService<IMembershipService>();
            await service.PurchaseMembershipAsync(dto);
            Console.WriteLine("Membership purchased");
        }

        private async Task MakeReservationAsync()
        {
            Console.Write("Client ID: ");
            int clientId = int.Parse(Console.ReadLine());
            Console.Write("Schedule ID: ");
            int scheduleId = int.Parse(Console.ReadLine());
            var dto = new ReservationDto { ClientId = clientId, ScheduleId = scheduleId };
            var service = _serviceProvider.GetService<IReservationService>();
            await service.MakeReservationAsync(dto);
            Console.WriteLine("Reservation made");
        }

        private async Task RegisterVisitAsync()
        {
            Console.Write("Client ID: ");
            int clientId = int.Parse(Console.ReadLine());
            Console.Write("Schedule ID: ");
            int scheduleId = int.Parse(Console.ReadLine());
            Console.Write("Is One-Time (true/false): ");
            bool isOneTime = bool.Parse(Console.ReadLine());
            var dto = new VisitDto { ClientId = clientId, ScheduleId = scheduleId, IsOneTime = isOneTime };
            var service = _serviceProvider.GetService<IVisitService>();
            await service.RegisterVisitAsync(dto);
            Console.WriteLine("Visit registered");
        }

        private async Task AddLocationAsync()
        {
            Console.Write("Enter address: ");
            var address = Console.ReadLine();
            Console.Write("Enter city: ");
            var city = Console.ReadLine();

            var dto = new ClubLocationDto { Address = address, City = city };
            var service = _serviceProvider.GetService<IClubLocationService>();
            var added = await service.AddLocationAsync(dto);
            Console.WriteLine($"Location added with ID: {added.Id}");
        }

        private async Task AddScheduleAsync()
        {
            Console.Write("Class type (e.g. Yoga, Gym): ");
            var classType = Console.ReadLine();

            Console.Write("Start time (yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime startTime))
            {
                Console.WriteLine("Invalid date format.");
                return;
            }

            Console.Write("Duration in minutes: ");
            if (!int.TryParse(Console.ReadLine(), out int duration))
            {
                Console.WriteLine("Invalid duration.");
                return;
            }

            Console.Write("Location ID: ");
            if (!int.TryParse(Console.ReadLine(), out int locationId))
            {
                Console.WriteLine("Invalid location ID.");
                return;
            }

            var dto = new ClassScheduleDto
            {
                ClassType = classType,
                StartTime = startTime,
                DurationMinutes = duration,
                LocationId = locationId
            };

            var service = _serviceProvider.GetService<IClassScheduleService>();
            var added = await service.AddScheduleAsync(dto);
            Console.WriteLine($"Schedule added with ID: {added.Id}");
        }

        private async Task ListSchedulesAsync()
        {
            var service = _serviceProvider.GetService<IClassScheduleService>();
            var schedules = await service.GetAllSchedulesAsync();

            if (!schedules.Any())
            {
                Console.WriteLine("No schedules found.");
                return;
            }

            Console.WriteLine("Schedules:");
            foreach (var sch in schedules)
            {
                Console.WriteLine($"ID: {sch.Id} | {sch.ClassType} at {sch.StartTime:yyyy-MM-dd HH:mm} ({sch.DurationMinutes} min) | Location ID: {sch.LocationId}");
            }
        }

        private async Task ListLocationsAsync()
        {
            var service = _serviceProvider.GetService<IClubLocationService>();
            var locations = await service.GetAllLocationsAsync();

            if (!locations.Any())
            {
                Console.WriteLine("No locations found.");
                return;
            }

            Console.WriteLine("Locations:");
            foreach (var loc in locations)
            {
                Console.WriteLine($"ID: {loc.Id} | {loc.City}, {loc.Address}");
            }
        }

        private async Task ListClientsAsync()  // New method
        {
            var service = _serviceProvider.GetService<IClientService>();
            var clients = await service.GetAllClientsAsync();
            if (!clients.Any())
            {
                Console.WriteLine("No clients found.");
                return;
            }
            Console.WriteLine("Clients:");
            foreach (var client in clients)
            {
                Console.WriteLine($"ID: {client.Id}, Name: {client.Name}");
            }
        }
    }
}