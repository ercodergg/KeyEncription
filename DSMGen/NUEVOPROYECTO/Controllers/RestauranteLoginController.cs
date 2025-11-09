using Microsoft.AspNetCore.Mvc;
using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace NUEVOPROYECTO.Controllers
{
    public class RestauranteLoginController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public ActionResult Login(string correoElectronico, string password)
        {
            RestauranteRepository restauranteRepo = new RestauranteRepository();
            RestauranteCEN restauranteCEN = new RestauranteCEN(restauranteRepo);

            // Buscar restaurante por correo electrónico
            var restaurante = restauranteCEN.ReadAll(0, -1)
                                .FirstOrDefault(r => r.CorreoElectronico == correoElectronico);

            if (restaurante != null && password == "restaurante123") // Contraseña fija
            {
                // Guardar el ID del restaurante en sesión
                HttpContext.Session.SetInt32("RestauranteId", restaurante.Id);

                // Redirigir a la página de gestión de artículos del restaurante
                return RedirectToAction("GestionArticulos", "Articulo", new { id = restaurante.Id });
            }

            ViewBag.Error = "Correo electrónico o contraseña incorrectos.";
            return View();
        }

        public ActionResult Logout()
        {
            // Limpiar la sesión
            HttpContext.Session.Remove("RestauranteId");
            return RedirectToAction("Login");
        }
    }
}