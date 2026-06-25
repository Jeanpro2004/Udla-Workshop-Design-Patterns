using DesignPatterns.Infraestructure.Singleton;
using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.Repositories
{
    
    public class MyVehiclesRepository : IVehicleRepository
    {
        private readonly MemoryCollection _memoryCollection = MemoryCollection.Instance;

        public void AddVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle));
            }

            _memoryCollection.Vehicles.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
            if (!Guid.TryParse(id, out Guid vehicleId))
            {
                throw new ArgumentException("Invalid vehicle id");
            }

            var vehicle = _memoryCollection.Vehicles.FirstOrDefault(v => v.ID.Equals(vehicleId));

            if (vehicle == null)
            {
                throw new KeyNotFoundException("Vehicle not found");
            }

            return vehicle;
        }

        public ICollection<Vehicle> GetVehicles()
        {
            return _memoryCollection.Vehicles;
        }
    }
}
