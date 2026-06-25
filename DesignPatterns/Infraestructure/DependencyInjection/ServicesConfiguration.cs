using DesignPatterns.FactoryMethods;
using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
           
            services.AddTransient<IVehicleRepository, MyVehiclesRepository>();


            services.AddTransient<CarFactory, MustangFactory>();
            services.AddTransient<CarFactory, ExplorerFactory>();
            services.AddTransient<CarFactory, FordEscapeFactory>();
            services.AddTransient<CarFactoryResolver>();
        }
    }
}
