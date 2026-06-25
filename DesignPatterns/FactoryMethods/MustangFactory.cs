using DesignPatterns.ModelBuilders;
using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    public class MustangFactory : CarFactory
    {
        public override string ModelName => "Mustang";

        public override Car Create()
        {
            return new CarBuilder()
                .SetColor("red")
                .SetBrand("Ford")
                .SetModel("Mustang")
                .Build();
        }
    }
}
