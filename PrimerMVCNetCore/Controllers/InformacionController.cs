using Microsoft.AspNetCore.Mvc;
using PrimerMVCNetCore.Models;

namespace PrimerMVCNetCore.Controllers
{
    public class InformacionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ControladorVista()
        {
            ViewData["NOMBRE"] = "Alumno";
            ViewData["EDAD"] = 25;
            ViewBag.DiaSemana = "Juernes";
            return View();
        }

        public IActionResult ControladorVistaModel()
        {
            Persona persona = new Persona();
            persona.Nombre = "Alumno";
            persona.Email = "alumno@gmail.com";
            persona.Edad = 88;
            return View(persona);
        }

        public IActionResult VistaControladorGet(string saludo, int year)
        {
            ViewData["MENSAJE"] = saludo + " en el año " + year;
            return View();
        }

        public IActionResult VistaControllerPost()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VistaControllerPost(Persona persona, string aficiones)
        {
            ViewData["MENSAJE"] = $"Nombre: {persona.Nombre}, Email: {persona.Email}, Edad: {persona.Edad}, Aficiones: {aficiones}";
            return View();
        }


    }
}
