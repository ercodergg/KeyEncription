using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.Enumerated.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NUEVOPROYECTO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using WebApplication1.Assemblers;
using WebApplication1.Models;

namespace NUEVOPROYECTO.Controllers
{
    public class PedidoController : BasicController
    {
        // GET: PedidoController
        public ActionResult Index()
        {
            SessionInitialize();
            PedidoRepository pedidoRepository = new PedidoRepository(session);
            PedidoCEN pedidoCEN = new PedidoCEN(pedidoRepository);

            IList<PedidoEN> listEN = pedidoCEN.ReadAll(0, -1);

            IEnumerable<PedidoViewModel> listPedido = new PedidoAssembler().ConvertirListENToViewModel(listEN);
            SessionClose();
            return View(listPedido);
        }

        // GET: PedidoController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            PedidoRepository pedidoRepository = new PedidoRepository(session);
            PedidoCEN pedidoCEN = new PedidoCEN(pedidoRepository);

            PedidoEN pedidoEN = pedidoCEN.ReadOID(id);
            PedidoViewModel pedidoView = new PedidoAssembler().ConvertirENToModel(pedidoEN);

            SessionClose();

            return View(pedidoView);
        }

        // POST: PedidoController/Create
        public ActionResult Create()
        {
            // Lógica para Usuario
            UsuarioRepository usuarioRepository = new UsuarioRepository();
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository);

            IList<UsuarioEN> listaUsuarios = usuarioCEN.ReadAll(0, -1);

            IList<SelectListItem> usuarioItems = new List<SelectListItem>();

            foreach (UsuarioEN usuarioEN in listaUsuarios)
            {
                usuarioItems.Add(new SelectListItem { Text = usuarioEN.Nombre, Value = usuarioEN.Dni.ToString() });
            }

            ViewData["usuarioItems"] = usuarioItems;

            // Lógica para Restaurante (sin cambios)
            RestauranteRepository restauranteRepository = new RestauranteRepository();
            RestauranteCEN restauranteCEN = new RestauranteCEN(restauranteRepository);

            IList<RestauranteEN> listaRestaurantes = restauranteCEN.ReadAll(0, -1);

            IList<SelectListItem> restauranteItems = new List<SelectListItem>();

            foreach (RestauranteEN restauranteEN in listaRestaurantes)
            {
                restauranteItems.Add(new SelectListItem { Text = restauranteEN.Nombre, Value = restauranteEN.Id.ToString() });
            }

            ViewData["restauranteItems"] = restauranteItems;

            // Lógica para Estado
            var estadoItems = Enum.GetValues(typeof(EstadoPedidoEnum))
                                  .Cast<EstadoPedidoEnum>()
                                  .Select(e => new SelectListItem
                                  {
                                      Text = e.ToString(),           // Nombre del estado (ej: "cesta")
                                      Value = ((int)e).ToString()    // Valor (ej: "1")
                                  })
                                  .ToList();

            // Usamos ViewBag en lugar de ViewData
            ViewBag.EstadoItems = estadoItems;



            return View();

        }


        // GET: PedidoController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            PedidoRepository pedidoRepository = new PedidoRepository(session);
            PedidoCEN pedidoCEN = new PedidoCEN(pedidoRepository);

            PedidoEN pedidoEN = pedidoCEN.ReadOID(id);
            PedidoViewModel pedidoView = new PedidoAssembler().ConvertirENToModel(pedidoEN);

            SessionClose();

            return View(pedidoView);
        }

        // POST: PedidoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PedidoViewModel pedido)
        {
            try
            {
                PedidoRepository pedidoRepo = new PedidoRepository();
                PedidoCEN pedidoCEN = new PedidoCEN(pedidoRepo);
                pedidoCEN.Modify(id,pedido.Precio, pedido.FechaCreacion, pedido.DireccionEntrega, pedido.Estado);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PedidoController/Delete/5
        public ActionResult Delete(int id)
        {
            PedidoRepository pedidoRepo = new PedidoRepository();
            PedidoCEN pedidoCEN = new PedidoCEN(pedidoRepo);
            pedidoCEN.Destroy(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: PedidoController/Delete/5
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
