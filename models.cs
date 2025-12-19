using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiPark.Models
{
    public class Trip
    {
        public int Id { get; set; }

        public int DriverId { get; set; }

        public int CarId { get; set; }

        public string StartLocation { get; set; } = string.Empty;

        public string EndLocation { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public decimal Distance { get; set; }

        public decimal Price { get; set; }

        public TripStatus Status { get; set; }


        public Driver Driver { get; set; } = null!;

        public Car Car { get; set; } = null!;
    }

        public class Car
    {
        public int Id { get; set; }

        public string LicensePlate { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public int Year { get; set; }

        public CarType Type { get; set; }

        public decimal Mileage { get; set; }

        public DateTime LastMaintenanceDate { get; set; }

        public bool IsAvailable { get; set; }

        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
        public class Driver
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string LicenseNumber { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        public decimal Salary { get; set; }

        public DriverStatus Status { get; set; }

        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
        public enum CarType
    {
        Sedan,
        Minivan,
        SUV,
        Business,
        Economy
    }

    public enum DriverStatus
    {
        Available,
        OnTrip,
        Offline,
        Vacation
    }

    public enum TripStatus
    {
        Created,
        InProgress,
        Completed,
        Cancelled
    }
}