using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUEVOPROYECTO.Models;
using System.Collections.Generic;
using WebApplication1.Assemblers;
using WebApplication1.Models;

namespace NUEVOPROYECTO.Controllers
{
    public class UsuarioController : BasicController
    {
        // GET: UsuarioController
        public ActionResult Index()
        {
            SessionInitialize();
            UsuarioRepository usuarioRepository = new UsuarioRepository(session);
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository);

            IList<UsuarioEN> listEN = usuarioCEN.ReadAll(0, -1);

            IEnumerable<UsuarioViewModel> listUsuario = new UsuarioAssembler().ConvertirListENToViewModel(listEN);
            SessionClose();
            return View(listUsuario);
        }

        // GET: UsuarioController/Details/5
        public ActionResult Details(int id)
        {
            SessionInitialize();
            UsuarioRepository usuarioRepository = new UsuarioRepository(session);
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository);

            UsuarioEN usuarioEN = usuarioCEN.ReadOID(id);
            UsuarioViewModel usuarioView = new UsuarioAssembler().ConvertirENToModel(usuarioEN);

            SessionClose();

            return View(usuarioView);
        }

        // POST: UsuarioController/Create
        public ActionResult Create(UsuarioViewModel usuario)
        {
            try
            {
                UsuarioRepository usuarioRepo = new UsuarioRepository();
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepo);
                usuarioCEN.New_(usuario.Nombre, usuario.CorreoElectronico, usuario.Telefono, usuario.Direccion, usuario.Pass);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UsuarioController/Edit/5
        public ActionResult Edit(int id)
        {
            SessionInitialize();
            UsuarioRepository usuarioRepository = new UsuarioRepository(session);
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepository);

            UsuarioEN usuarioEN = usuarioCEN.ReadOID(id);
            UsuarioViewModel usuarioView = new UsuarioAssembler().ConvertirENToModel(usuarioEN);

            SessionClose();

            return View(usuarioView);
        }

        // POST: UsuarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, UsuarioViewModel usuario)
        {
            try
            {
                UsuarioRepository usuarioRepo = new UsuarioRepository();
                UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepo);
                usuarioCEN.Modify(id, usuario.Nombre, usuario.CorreoElectronico, usuario.Telefono, usuario.Direccion, usuario.Pass);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UsuarioController/Delete/5
        public ActionResult Delete(int id)
        {
            UsuarioRepository usuarioRepo = new UsuarioRepository();
            UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepo);
            usuarioCEN.Destroy(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: UsuarioController/Delete/5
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
