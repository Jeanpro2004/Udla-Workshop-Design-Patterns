using DesignPatterns.ModelBuilders;
using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    public class FordEscapeFactory : CarFactory
    {
        public override string ModelName => "Escape";

        public override Car Create()
        {
            return new CarBuilder()
                .SetColor("red")
                .SetBrand("Ford")
                .SetModel("Escape")
                .Build();
        }
    }
}
