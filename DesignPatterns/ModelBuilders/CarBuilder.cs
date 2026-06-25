using DesignPatterns.Models;
using System;
using System.Collections.Generic;

namespace DesignPatterns.ModelBuilders
{
   
    public class CarBuilder
    {
        private string _color = "red";
        private string _model = "Mustang";
        private string _brand = "Ford";
        private int _year = DateTime.Now.Year;
        private IDictionary<string, string> _defaultProperties = VehicleDefaultProperties.Create();

        public CarBuilder SetColor(string color)
        {
            _color = color;
            return this;
        }

        public CarBuilder SetBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public CarBuilder SetYear(int year)
        {
            _year = year;
            return this;
        }

        public CarBuilder SetDefaultProperty(string key, string value)
        {
            _defaultProperties[key] = value;
            return this;
        }

        public Car Build()
        {
            // Orden correcto del constructor: color, brand, model.
            var car = new Car(_color, _brand, _model)
            {
                Year = _year,
                DefaultProperties = new Dictionary<string, string>(_defaultProperties)
            };

            return car;
        }
    }
}
