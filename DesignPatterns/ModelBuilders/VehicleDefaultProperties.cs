using System.Collections.Generic;

namespace DesignPatterns.ModelBuilders
{
   
    public static class VehicleDefaultProperties
    {
        public static IDictionary<string, string> Create()
        {
            var properties = new Dictionary<string, string>();

            
            for (int index = 1; index <= 20; index++)
            {
                properties.Add($"Property{index:00}", "Pending definition");
            }

            return properties;
        }
    }
}
