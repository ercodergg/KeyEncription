using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using System.Linq;

namespace NUEVOPROYECTO.Controllers
{
    public class AdminController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string nombre, string password)
        {
            UsuarioRepository usuarioRepo = new UsuarioRepository();
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepo);

            // Buscar al usuario en la base de datos
            var usuario = usuarioCEN.ReadAll(0, -1).FirstOrDefault(u => u.Nombre == nombre);

            if (usuario != null && usuario.Nombre == "admin" && password == "admin")
            {
                // Guardar sesión de administrador
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Nombre o contraseña incorrectos.";
            return View();
        }

        public ActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Login");
        }
    }
}