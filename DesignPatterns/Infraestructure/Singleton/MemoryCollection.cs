using DesignPatterns.Models;
using System;
using System.Collections.Generic;

namespace DesignPatterns.Infraestructure.Singleton
{
    
    public sealed class MemoryCollection
    {
        private static readonly Lazy<MemoryCollection> _instance =
            new Lazy<MemoryCollection>(() => new MemoryCollection());

        private MemoryCollection()
        {
            Vehicles = new List<Vehicle>();
        }

        public static MemoryCollection Instance => _instance.Value;

        public ICollection<Vehicle> Vehicles { get; }
    }
}
