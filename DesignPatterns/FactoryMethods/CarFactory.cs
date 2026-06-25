using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    public abstract class CarFactory
    {
        public abstract string ModelName { get; }

        public abstract Car Create();
    }
}
