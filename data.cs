using Microsoft.EntityFrameworkCore;
using TaxiPark.Models;
using static TaxiPark.Data.ApplicationDbContext;

namespace TaxiPark.Data
{
    public static class DBInit
    {
        public static void Initialize(ApplicationDbContext context)
        {
                context.Database.EnsureCreated();
                Console.WriteLine("База данных создана");

            if (!context.Drivers.Any())
            {
                var drivers = new[]
                {
                    new Driver 
                    { 
                        FullName = "Иванов Иван Иванович", 
                        PhoneNumber = "+7-999-123-45-67", 
                        LicenseNumber = "AB123456", 
                        HireDate = DateTime.UtcNow.AddYears(-2),  
                        Salary = 45000, 
                        Status = DriverStatus.Available 
                    },
                    new Driver 
                    { 
                        FullName = "Петров Петр Петрович", 
                        PhoneNumber = "+7-999-987-65-43", 
                        LicenseNumber = "CD654321", 
                        HireDate = DateTime.UtcNow.AddYears(-2),  
                        Salary = 40000, 
                        Status = DriverStatus.OnTrip 
                    }
                };

                context.Drivers.AddRange(drivers);
                context.SaveChanges();
            }

            if (!context.Cars.Any())
            {
                var cars = new[]
                {
                    new Car 
                    { 
                        LicensePlate = "А123БВ777", 
                        Model = "Camry", 
                        Brand = "Toyota", 
                        Year = 2020, 
                        Type = CarType.Sedan, 
                        Mileage = 45000, 
                        LastMaintenanceDate = DateTime.UtcNow.AddMonths(-1), 
                        IsAvailable = true 
                    },
                    new Car 
                    { 
                        LicensePlate = "В456ОР178", 
                        Model = "Vito", 
                        Brand = "Mercedes", 
                        Year = 2021, 
                        Type = CarType.Minivan, 
                        Mileage = 30000, 
                        LastMaintenanceDate = DateTime.UtcNow.AddMonths(-1), 
                        IsAvailable = false 
                    }
                };

                context.Cars.AddRange(cars);
                context.SaveChanges();
            }

            if (!context.Trips.Any())
            {
                var driver = context.Drivers.First();
                var car = context.Cars.First();

                var trip = new Trip
                {
                    DriverId = driver.Id,
                    CarId = car.Id,
                    StartLocation = "ул. Ленина, д. 1",
                    EndLocation = "Аэропорт",
                    StartTime = DateTime.UtcNow.AddHours(-2),
                    EndTime = DateTime.UtcNow.AddHours(-1),
                    Distance = 25.5m,
                    Price = 850.00m,
                    Status = TripStatus.Completed
                };

                context.Trips.Add(trip);
                context.SaveChanges();
            }
        }
    }

        public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Trip> Trips { get; set; }
    

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Driver)
                .WithMany(d => d.Trips)
                .HasForeignKey(t => t.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Car)
                .WithMany(c => c.Trips)
                .HasForeignKey(t => t.CarId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}