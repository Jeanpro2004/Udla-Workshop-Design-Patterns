using DesignPatterns.FactoryMethods;
using DesignPatterns.Models;
using DesignPatterns.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace DesignPatterns.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly CarFactoryResolver _carFactoryResolver;

        public HomeController(
            IVehicleRepository vehicleRepository,
            ILogger<HomeController> logger,
            CarFactoryResolver carFactoryResolver)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
            _carFactoryResolver = carFactoryResolver;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel();
            model.Vehicles = _vehicleRepository.GetVehicles();
            string error = Request.Query.ContainsKey("error") ? Request.Query["error"].ToString() : null;
            ViewBag.ErrorMessage = error;

            return View(model);
        }

        [HttpGet]
        public IActionResult AddMustang()
        {
            return AddCar("Mustang");
        }

        [HttpGet]
        public IActionResult AddExplorer()
        {
            return AddCar("Explorer");
        }

        [HttpGet]
        public IActionResult AddEscape()
        {
            return AddCar("Escape");
        }

        private IActionResult AddCar(string modelName)
        {
            var factory = _carFactoryResolver.Resolve(modelName);
            var vehicle = factory.Create();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting vehicle engine");
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding gas to vehicle");
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error stopping vehicle engine");
                return Redirect($"/?error={ex.Message}");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
