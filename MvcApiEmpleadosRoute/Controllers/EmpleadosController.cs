using Microsoft.AspNetCore.Mvc;
using MvcApiEmpleadosRoute.Services;
using NugetApiModels.Models;
using System.Threading.Tasks;

namespace MvcApiEmpleadosRoute.Controllers
{
    public class EmpleadosController : Controller
    {
        private ServiceEmpleados service;

        public EmpleadosController(ServiceEmpleados service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<string> oficios = await this.service.GetOficiosAsync();
            List<Empleado> empleados = await this.service.GetEmpleadosAsync();
            ViewData["OFICIOS"] = oficios;
            return View(empleados);
        }

        [HttpPost]
        public async Task<IActionResult> Index(string oficio)
        {
            List<string> oficios = await this.service.GetOficiosAsync();
            List<Empleado> empleados = await this.service.FindEmpleadosOficioAsync(oficio);
            ViewData["OFICIOS"] = oficios;
            return View(empleados);
        }
    }
}
