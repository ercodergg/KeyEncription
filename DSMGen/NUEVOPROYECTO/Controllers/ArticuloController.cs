using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NUEVOPROYECTO.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using WebApplication1.Assemblers;
using WebApplication1.Models;

namespace NUEVOPROYECTO.Controllers
{
    public class ArticuloController : BasicController
    {
        private readonly ArticuloCEN _articuloCen;
        private readonly ArticuloAssembler _articuloAssembler;

        public ActionResult FiltrarPorRestaurante(int? restauranteId)
        {
            SessionInitialize();

            RestauranteRepository restRepo = new RestauranteRepository(session);
            ArticuloRepository artRepo = new ArticuloRepository(session);

            RestauranteCEN restCEN = new RestauranteCEN(restRepo);
            ArticuloCEN artCEN = new ArticuloCEN(artRepo);

            // Obtener la lista de restaurantes
            IList<RestauranteEN> restaurantes = restCEN.ReadAll(0, -1);

            // Filtrar artículos por restaurante
            IList<ArticuloEN> articulos;
            if (restauranteId.HasValue)
            {
                articulos = artCEN.ReadAll(0, -1).Where(a => a.Restaurante.Id == restauranteId).ToList();
            }
            else
            {
                articulos = artCEN.ReadAll(0, -1);
            }

            // Convertir a ViewModels
            IEnumerable<RestauranteViewModel> restaurantesVM = new RestauranteAssembler().ConvertirListENToViewModel(restaurantes);
            IEnumerable<ArticuloViewModel> articulosVM = new ArticuloAssembler().ConvertirListENToViewModel(articulos);

            var model = new FiltrarArticulosViewModel
            {
                Restaurantes = restaurantesVM.ToList(),
                Articulos = articulosVM.ToList(),
                RestauranteSeleccionadoId = restauranteId
            };

            SessionClose();

            return View(model);
        }

        public ActionResult GestionArticulos(int id)
        {
            System.Diagnostics.Debug.WriteLine($"RestauranteId recibido: {id}");

            SessionInitialize();

            ArticuloRepository articuloRepo = new ArticuloRepository(session);
            ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepo);

            var articulos = articuloCEN.ReadAll(0, -1).Where(a => a.Restaurante.Id == id).ToList();

            if (!articulos.Any())
            {
                System.Diagnostics.Debug.WriteLine("No se encontraron artículos para el restaurante.");
            }

            var articulosVM = new ArticuloAssembler().ConvertirListENToViewModel(articulos);

            SessionClose();

            ViewBag.RestauranteId = id;
            ViewBag.CurrentView = "Articulos";

            return View(articulosVM);
        }




        public ArticuloController(IArticuloRepository articuloRepository)
        {
            _articuloCen = new ArticuloCEN(articuloRepository);
            _articuloAssembler = new ArticuloAssembler();
        }

        // GET: ArticuloController
        public ActionResult Index()
        {
            ArticuloRepository articuloRepo = new ArticuloRepository();
            ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepo);
            IList<ArticuloEN> listaArt = articuloCEN.ReadAll(0, -1);
            return View(listaArt);
        }

        // GET: ArticuloController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            ArticuloRepository articuloRepository = new ArticuloRepository(session);
            ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepository);

            ArticuloEN articuloEN = articuloCEN.ReadOID(id);
            ArticuloViewModel articuloView = new ArticuloAssembler().ConvertirENToModel(articuloEN);

            SessionClose();

            return View(articuloView);
        }

        // POST: ArticuloController/Details

        // GET: ArticuloController/Create
        public ActionResult Create()
        {
            CategoriaRepository categoriaRepository = new CategoriaRepository();
            CategoriaCEN categoriaCEN = new CategoriaCEN(categoriaRepository);

            IList<CategoriaEN> listaCategorias = categoriaCEN.ReadAll(0, -1);

            IList<SelectListItem> categoriaItems = new List<SelectListItem>();

            foreach (CategoriaEN categoriaEN in listaCategorias)
            {
                categoriaItems.Add(new SelectListItem { Text = categoriaEN.Nombre, Value = categoriaEN.Id.ToString() });
            }

            ViewData["categoriaItems"] = categoriaItems;

            RestauranteRepository restauranterepository = new RestauranteRepository();
            RestauranteCEN restauranteCEN = new RestauranteCEN(restauranterepository);

            IList<RestauranteEN> listaRestaurantes = restauranteCEN.ReadAll(0, -1);

            IList<SelectListItem> restauranteItems = new List<SelectListItem>();

            foreach (RestauranteEN restauranteEN in listaRestaurantes)
            {
                restauranteItems.Add(new SelectListItem { Text = restauranteEN.Nombre, Value = restauranteEN.Id.ToString() });
            }

            ViewData["restauranteItems"] = restauranteItems;

            return View(); ;
        }

        // POST: ArticuloController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ArticuloViewModel art)
        {
            try
            {
                // Crear una instancia del repositorio y CEN de Articulo
                ArticuloRepository artRepo = new ArticuloRepository();
                ArticuloCEN artCEN = new ArticuloCEN(artRepo);

                // Verificar si la foto ha sido subida
                string fotoPath = null;
                if (art.Foto != null && art.Foto.Length > 0)
                {
                    // Generar una ruta única para la foto en la carpeta wwwroot/images
                    string fileName = Path.GetFileName(art.Foto.FileName);
                    fotoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    // Guardar la foto en el sistema de archivos
                    using (var stream = new FileStream(fotoPath, FileMode.Create))
                    {
                        art.Foto.CopyTo(stream);
                    }
                }

                // Llamar al método New_ con los parámetros necesarios
                artCEN.New_(art.Nombre, art.Descripcion, art.Pvp, fotoPath, art.RestauranteId ?? 0, art.CategoriaId ?? 0);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ArticuloController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            ArticuloRepository articuloRepository = new ArticuloRepository(session);
            ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepository);

            ArticuloEN articuloEN = articuloCEN.ReadOID(id);
            ArticuloViewModel articuloView = new ArticuloAssembler().ConvertirENToModel(articuloEN);

            SessionClose();

            return View(articuloView);
        }

        // POST: ArticuloController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection, ArticuloViewModel articulo)
        {
            try
            {
                ArticuloRepository artRepo = new ArticuloRepository();
                ArticuloCEN artCEN = new ArticuloCEN(artRepo);
                artCEN.Modify(id, articulo.Nombre, articulo.Descripcion, articulo.Pvp);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ArticuloController/Delete/5
        public ActionResult Delete(int id)
        {
            ArticuloRepository artRepo = new ArticuloRepository();
            ArticuloCEN artCEN = new ArticuloCEN(artRepo);
            artCEN.Destroy(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: ArticuloController/Delete/5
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