using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.Enumerated.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NUEVOPROYECTO.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using WebApplication1.Assemblers;

public class HomeController : Controller
{
    private readonly ArticuloCEN _articuloCen;
    private readonly ArticuloAssembler _articuloAssembler;

    private readonly RestauranteCEN _restuaranteCen;
    private readonly RestauranteAssembler _restauranteAssembler;

    private readonly UsuarioCEN _usuarioCEN;
    private readonly PedidoCEN _pedidoCEN; // Añadir PedidoCEN
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger, UsuarioCEN usuarioCEN, IArticuloRepository articuloRepository, IPedidoRepository pedidoRepository)
    {
        _logger = logger;
        _usuarioCEN = usuarioCEN;

        _articuloCen = new ArticuloCEN(articuloRepository);
        _articuloAssembler = new ArticuloAssembler();

        // Inicializar PedidoCEN
        _pedidoCEN = new PedidoCEN(pedidoRepository);
    }

    public IActionResult Index()
    {
        string token = HttpContext.Session.GetString("AuthToken");
        if (!string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Index_R");
        }

        ArticuloRepository articuloRepo = new ArticuloRepository();
        ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepo);
        IList<ArticuloEN> listaArt = articuloCEN.ReadAll(0, -1);
        return View(listaArt);
    }
    public IActionResult Restaurantes()
    {
        string token = HttpContext.Session.GetString("AuthToken");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }

        RestauranteRepository restauranteRepo = new RestauranteRepository();
        RestauranteCEN restauranteCEN = new RestauranteCEN(restauranteRepo);
        IList<RestauranteEN> listaRestaurantes = restauranteCEN.ReadAll(0, -1);
        return View(listaRestaurantes);
    }


    public IActionResult Index_R()
    {
        string token = HttpContext.Session.GetString("AuthToken");
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }

        ArticuloRepository articuloRepo = new ArticuloRepository();
        ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepo);
        IList<ArticuloEN> listaArt = articuloCEN.ReadAll(0, -1);
        return View(listaArt);
    }

    public IActionResult Pagar()
    {
        // Recuperar datos de la cesta y del usuario
        float precio = RecuperarPrecioCesta(); // Función auxiliar
        string direccionEntrega = "Dirección de entrega predeterminada"; // Ajustar a tu lógica
        int usuarioDNI = ObtenerDNIUsuario(); // Obtener DNI del usuario desde la sesión
        int p_restaurante = ObtenerDNIUsuario(); //Corregir

        DateTime fechaCreacion = DateTime.Now;

        // Crear pedido con PedidoCEN
        try
        {
            int nuevoPedidoId = _pedidoCEN.New_(
                precio,
                fechaCreacion,
                direccionEntrega,
                EstadoPedidoEnum.preparando, // Estado inicial
                p_restaurante,
                usuarioDNI
            );

            ViewBag.PedidoId = nuevoPedidoId;
            ViewBag.Mensaje = "Pedido creado exitosamente.";
            Console.WriteLine("Juan");
        }
        catch (Exception ex)
        {
            _logger.LogError("Error al crear el pedido: " + ex.Message);
            ViewBag.Mensaje = "Ocurrió un error al crear el pedido.";
        }

        return View();
    }

    private float RecuperarPrecioCesta()
    {
        // Simula la recuperación del precio desde Session o cualquier otro medio
        string precioStr = HttpContext.Session.GetString("PrecioCesta");
        return float.TryParse(precioStr, out float precio) ? precio : 0.0f;
    }

    private int ObtenerDNIUsuario()
    {
        // Recupera el DNI desde la sesión
        string dniStr = TempData["DNI"] as string;
        return int.TryParse(dniStr, out int dni) ? dni : -1;
    }

    [HttpGet("Home/Usuario/{dni}")]
    public IActionResult Usuario(int? dni)
    {
        if (dni == null)
        {
            ViewBag.Message = "No se proporcionó el DNI.";
            return View();
        }

        var usuarioEN = _usuarioCEN.ReadOID(dni.Value);

        if (usuarioEN == null)
        {
            ViewBag.Message = $"No se encontró el usuario con DNI: {dni.Value}";
            return View();
        }

        var usuarioViewModel = new UsuarioViewModel
        {
            Dni = usuarioEN.Dni,
            Nombre = usuarioEN.Nombre,
            CorreoElectronico = usuarioEN.CorreoElectronico,
            Telefono = usuarioEN.Telefono,
            Direccion = usuarioEN.Direccion,
            Pass = usuarioEN.Pass,
            Foto = null,
        };

        return View(usuarioViewModel);
    }

    public IActionResult Register()
    {
        return View();
    }

    public IActionResult Confirmar()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Cesta()
    {
        return View(new List<ArticuloEN>());
    }

    [HttpPost]
    public IActionResult Cesta([FromBody] List<int> cestaIds)
    {
        ArticuloRepository articuloRepo = new ArticuloRepository();
        ArticuloCEN articuloCEN = new ArticuloCEN(articuloRepo);

        IList<ArticuloEN> listaArt = articuloCEN.ReadAll(0, -1);
        var articulosEnCesta = listaArt.Where(a => cestaIds.Contains(a.Id)).ToList();

        return PartialView("_CestaArticulos", articulosEnCesta);
    }

    [HttpPost]
    public IActionResult Login(int dni, string pass)
    {
        string token = _usuarioCEN.Login(dni, pass);

        if (!string.IsNullOrEmpty(token))
        {
            HttpContext.Session.SetString("AuthToken", token);
            TempData["DNI"] = dni.ToString();
            return RedirectToAction("Index_R");
        }
        else
        {
            ViewBag.Error = "DNI o contraseña incorrectos.";
            return View();
        }
    }

    public ActionResult getUsuarios()
    {
        UsuarioRepository usuarioRepo = new UsuarioRepository();
        UsuarioCEN usuarioCEN = new UsuarioCEN(usuarioRepo);
        IList<UsuarioEN> listaUsu = usuarioCEN.ReadAll(0, -1);
        return View(listaUsu);
    }

    public ActionResult Details(int id)
    {
        var articuloEN = _articuloCen.ReadOID(id);
        if (articuloEN == null)
        {
            return NotFound();
        }

        var articuloViewModel = _articuloAssembler.ConvertirENToModel(articuloEN);
        return View(articuloViewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}