using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUEVOPROYECTO.Models;
using System;
using System.Collections.Generic;
using WebApplication1.Assemblers;
using WebApplication1.Models;

namespace NUEVOPROYECTO.Controllers
{
    public class RestauranteController : BasicController
    {
        // GET: RestauranteController
        public ActionResult Index()
        {
            SessionInitialize();
            RestauranteRepository restRepository = new RestauranteRepository(session);
            RestauranteCEN restCEN = new RestauranteCEN(restRepository);

            IList<RestauranteEN> listEN = restCEN.ReadAll(0, -1);

            IEnumerable<RestauranteViewModel> listRest = new RestauranteAssembler().ConvertirListENToViewModel(listEN);
            SessionClose();
            return View(listRest);
        }


        // GET: RestauranteController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            RestauranteRepository restauranteRepository = new RestauranteRepository(session);
            RestauranteCEN restauranteCEN = new RestauranteCEN(restauranteRepository);

            RestauranteEN restauranteEN = restauranteCEN.ReadOID(id);
            RestauranteViewModel restauranteView = new RestauranteAssembler().ConvertirENToModel(restauranteEN);

            SessionClose();

            return View(restauranteView);
        }

        // POST: RestauranteController/Create

        public ActionResult Create(RestauranteViewModel rest)
        {
            try
            {
                RestauranteRepository restRepo = new RestauranteRepository();
                RestauranteCEN restCEN = new RestauranteCEN(restRepo);

                // Crear el restaurante y guardar su ID
                int id = restCEN.New_(rest.Nombre, rest.Direccion, rest.TipoCocina, rest.CorreoElectronico, rest.Telefono);

                // Recuperar los datos del restaurante creado
                RestauranteEN restauranteEN = restCEN.ReadOID(id);
                RestauranteViewModel restauranteView = new RestauranteAssembler().ConvertirENToModel(restauranteEN);

                // Pasar los datos a la vista de confirmación
                return View("Confirmation", restauranteView);
            }
            catch (Exception ex)
            {
                // Manejar errores de forma adecuada
                Console.WriteLine(ex.Message);
                return View(); // Aquí puedes decidir si redirigir o mostrar un mensaje de error
            }
        }



        // GET: RestauranteController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            RestauranteRepository RestauranteRepository = new RestauranteRepository(session);
            RestauranteCEN restauranteCEN = new RestauranteCEN(RestauranteRepository);

            RestauranteEN restauranteEN = restauranteCEN.ReadOID(id);
            RestauranteViewModel restauranteView = new RestauranteAssembler().ConvertirENToModel(restauranteEN);

            SessionClose();

            return View(restauranteView);
        }
        // POST: RestauranteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, RestauranteViewModel restaurante)
        {
            try
            {
                RestauranteRepository restRepo = new RestauranteRepository();
                RestauranteCEN restCEN = new RestauranteCEN(restRepo);
                restCEN.Modify(id, restaurante.Nombre, restaurante.Direccion, restaurante.TipoCocina, restaurante.CorreoElectronico, restaurante.Telefono);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: RestauranteController/Delete/5
        public ActionResult Delete(int id)
        {
            RestauranteRepository restRepo = new RestauranteRepository();
            RestauranteCEN restCEN = new RestauranteCEN(restRepo);
            restCEN.Destroy(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: RestauranteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
