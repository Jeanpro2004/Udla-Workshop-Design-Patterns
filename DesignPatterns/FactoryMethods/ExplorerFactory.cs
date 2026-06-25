using DesignPatterns.ModelBuilders;
using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    public class ExplorerFactory : CarFactory
    {
        public override string ModelName => "Explorer";

        public override Car Create()
        {
            return new CarBuilder()
                .SetColor("red")
                .SetBrand("Ford")
                .SetModel("Explorer")
                .Build();
        }
    }
}
