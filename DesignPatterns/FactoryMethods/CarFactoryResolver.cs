using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.FactoryMethods
{
    public class CarFactoryResolver
    {
        private readonly IEnumerable<CarFactory> _factories;

        public CarFactoryResolver(IEnumerable<CarFactory> factories)
        {
            _factories = factories;
        }

        public CarFactory Resolve(string modelName)
        {
            var factory = _factories.FirstOrDefault(factory =>
                factory.ModelName.Equals(modelName, StringComparison.OrdinalIgnoreCase));

            if (factory == null)
            {
                throw new InvalidOperationException($"No factory found for model: {modelName}");
            }

            return factory;
        }
    }
}
