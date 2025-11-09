
/*PROTECTED REGION ID(CreateDB_imports) ENABLED START*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using DSMGen.Infraestructure.CP;
using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.CP.DSM;
using DSMGen.Infraestructure.Repository;
using DSMGen.Infraestructure.EN.DSM;

/*PROTECTED REGION END*/
namespace InitializeDB
{
public class CreateDB
{
public static void Create (string databaseArg, string userArg, string passArg)
{
        String database = databaseArg;
        String user = userArg;
        String pass = passArg;

        // Conex DB
        SqlConnection cnn = new SqlConnection (@"Server=(local)\sqlexpress; database=master; integrated security=yes");

        // Order T-SQL create user
        String createUser = @"IF NOT EXISTS(SELECT name FROM master.dbo.syslogins WHERE name = '" + user + @"')
            BEGIN
                CREATE LOGIN ["                                                                                                                                     + user + @"] WITH PASSWORD=N'" + pass + @"', DEFAULT_DATABASE=[master], CHECK_EXPIRATION=OFF, CHECK_POLICY=OFF
            END"                                                                                                                                                                                                                                                                                    ;

        //Order delete user if exist
        String deleteDataBase = @"if exists(select * from sys.databases where name = '" + database + "') DROP DATABASE [" + database + "]";
        //Order create databas
        string createBD = "CREATE DATABASE " + database;
        //Order associate user with database
        String associatedUser = @"USE [" + database + "];CREATE USER [" + user + "] FOR LOGIN [" + user + "];USE [" + database + "];EXEC sp_addrolemember N'db_owner', N'" + user + "'";
        SqlCommand cmd = null;

        try
        {
                // Open conex
                cnn.Open ();

                //Create user in SQLSERVER
                cmd = new SqlCommand (createUser, cnn);
                cmd.ExecuteNonQuery ();

                //DELETE database if exist
                cmd = new SqlCommand (deleteDataBase, cnn);
                cmd.ExecuteNonQuery ();

                //CREATE DB
                cmd = new SqlCommand (createBD, cnn);
                cmd.ExecuteNonQuery ();

                //Associate user with db
                cmd = new SqlCommand (associatedUser, cnn);
                cmd.ExecuteNonQuery ();

                System.Console.WriteLine ("DataBase create sucessfully..");
        }
        catch (Exception)
        {
                throw;
        }
        finally
        {
                if (cnn.State == ConnectionState.Open) {
                        cnn.Close ();
                }
        }
}

public static void InitializeData ()
{
        try
        {
                // Initialising  CENs
                RestauranteRepository restauranterepository = new RestauranteRepository ();
                RestauranteCEN restaurantecen = new RestauranteCEN (restauranterepository);
                ComentarioRepository comentariorepository = new ComentarioRepository ();
                ComentarioCEN comentariocen = new ComentarioCEN (comentariorepository);
                UsuarioRepository usuariorepository = new UsuarioRepository ();
                UsuarioCEN usuariocen = new UsuarioCEN (usuariorepository);
                ArticuloRepository articulorepository = new ArticuloRepository ();
                ArticuloCEN articulocen = new ArticuloCEN (articulorepository);
                CategoriaRepository categoriarepository = new CategoriaRepository ();
                CategoriaCEN categoriacen = new CategoriaCEN (categoriarepository);
                LineadPedidoRepository lineadpedidorepository = new LineadPedidoRepository ();
                LineadPedidoCEN lineadpedidocen = new LineadPedidoCEN (lineadpedidorepository);
                PedidoRepository pedidorepository = new PedidoRepository ();
                PedidoCEN pedidocen = new PedidoCEN (pedidorepository);



                /*PROTECTED REGION ID(initializeDataMethod) ENABLED START*/

                int restaurante1 = restaurantecen.New_ ("Restaurante ABC", "Calle 45", "Italiana", "restaurante@abc.com", 98765);
                int restaurante2 = restaurantecen.New_ ("Gourmet 360", "Paseo de la Marina 101", "Española", "reservas@gourmet360.com", 987654321);
                int restaurante3 = restaurantecen.New_ ("New Wave", "Calle 9", "Americana", "huevos@gourmet360.com", 987653);
                int restaurante4 = restaurantecen.New_("El Rincón del Sabor", "Avenida del Sol 23", "Mediterránea", "contacto@rinconsabor.com", 654321987);
                int restaurante5 = restaurantecen.New_("Sushi Zen", "Calle Kyoto 12", "Japonesa", "reservas@sushizen.com", 912345678);
                int restaurante6 = restaurantecen.New_("Asador Pamplona", "Plaza Mayor 7", "Española", "info@asadorpamplona.com", 876543210);
                int restaurante7 = restaurantecen.New_("Green Delight", "Calle Verde 8", "Vegana", "hello@greendelight.com", 654987321);
                int restaurante8 = restaurantecen.New_("BBQ Grillhouse", "Carretera Nacional 5", "Americana", "bbq@grillhouse.com", 912987654);
                int restaurante9 = restaurantecen.New_("La Bella Tavola", "Calle 50", "Italiana", "labella@tavola.com", 123456789);
                int restaurante10 = restaurantecen.New_("Casa del Asador", "Avenida España 22", "Española", "info@casadelasador.com", 987321654);
                int restaurante11 = restaurantecen.New_("Burger Town", "Boulevard Central 10", "Americana", "contact@burgertown.com", 321987654);
                int restaurante12 = restaurantecen.New_("Sushi Master", "Calle Sakura 18", "Japonesa", "contact@sushimaster.com", 789456123);
                int restaurante13 = restaurantecen.New_("El Mediterráneo", "Paseo del Mar 15", "Mediterránea", "info@mediterraneo.com", 741852963);
                int restaurante14 = restaurantecen.New_("Vegan Feast", "Calle Plantas 77", "Vegana", "contact@veganfeast.com", 852963741);
                int restaurante15 = restaurantecen.New_("Smokehouse BBQ", "Ruta 66", "Americana", "info@smokehousebbq.com", 963852741);
                int restaurante16 = restaurantecen.New_("Taverna Romana", "Calle Pasta 8", "Italiana", "contact@tavernaromana.com", 159753486);
                int restaurante17 = restaurantecen.New_("Tapas y Más", "Plaza Real 12", "Española", "tapasymas@tapas.com", 456123789);
                int restaurante18 = restaurantecen.New_("Zen Garden", "Avenida Sakura 3", "Japonesa", "reservas@zengarden.com", 321654987);
                int restaurante19 = restaurantecen.New_("Mediterráneo Gourmet", "Calle del Sol 25", "Mediterránea", "gourmet@mediterraneo.com", 741963852);
                int restaurante20 = restaurantecen.New_("Eco Bites", "Avenida Verde 4", "Vegana", "info@ecobites.com", 258741963);
                Console.WriteLine (" ");
                Console.WriteLine ("Restaurante " + restaurante1 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante2 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante3 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante4 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante5 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante6 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante7 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante8 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante9 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante10 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante11 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante12 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante13 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante14 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante15 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante16 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante17 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante18 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante19 + " creado correctamente");
                Console.WriteLine ("Restaurante " + restaurante20 + " creado correctamente");
                Console.WriteLine (" ");
               
                int usuario1 = usuariocen.New_ ("Tomas", "tomas@", 12345, "Calle 23", "123");
                int usuario2 = usuariocen.New_ ("Maria", "maria@", 67890, "Calle 45", "abc123");
                int usuario3 = usuariocen.New_ ("Luis", "luis@", 11223, "Avenida 12", "pass456");
                int usuario4 = usuariocen.New_("Restaurante1", "Restaurante1@", 12345, "Calle 41", "1233");
                int usuario5 = usuariocen.New_("Restaurante2", "Restaurante2@", 1222, "Calle 45", "456");
                int usuario6 = usuariocen.New_("Restaurante3", "Restaurante3@", 1233, "Avenida 13", "678");
                int usuario7 = usuariocen.New_("admin", "admin@", 12345, "Admin", "admin");
                Console.WriteLine (" ");
                Console.WriteLine ("Usuario " + usuario1 + " creado correctamente");
                Console.WriteLine ("Usuario " + usuario2 + " creado correctamente");
                Console.WriteLine ("Usuario " + usuario3 + " creado correctamente");
                Console.WriteLine (" ");;

                // Creando pedidos
                int pedido1 = pedidocen.New_ (20.5f, new DateTime (2024, 11, 11), "Calle 23", DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.pagado, restaurante1, usuario1);
                int pedido2 = pedidocen.New_ (35.0f, new DateTime (2024, 12, 01), "Avenida 45", DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.preparando, restaurante2, usuario2);
                int pedido3 = pedidocen.New_ (50.75f, new DateTime (2024, 12, 15), "Plaza Mayor", DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.entregado, restaurante3, usuario3);
                Console.WriteLine (" ");
                Console.WriteLine ("Pedido " + pedido1 + " creado correctamente");
                Console.WriteLine ("Pedido " + pedido2 + " creado correctamente");
                Console.WriteLine ("Pedido " + pedido3 + " creado correctamente");
                Console.WriteLine (" ");

                int categoria1 = categoriacen.New_ ("Brasas", "Todo tipo de brasas");
                int categoria2 = categoriacen.New_ ("Pizzas", "Deliciosas pizzas al horno");
                int categoria3 = categoriacen.New_ ("Postres", "Postres variados y exquisitos");
                int categoria4 = categoriacen.New_("Pastas", "Deliciosas pastas italianas");
                int categoria5 = categoriacen.New_("Ensaladas", "Frescas y saludables ensaladas");

                // Imprimiendo confirmaci�n para las categor�as
                Console.WriteLine (" ");
                Console.WriteLine ("Categoria " + categoria1 + " creada correctamente");
                Console.WriteLine ("Categoria " + categoria2 + " creada correctamente");
                Console.WriteLine ("Categoria " + categoria3 + " creada correctamente");
                Console.WriteLine (" ");


                // Crear los artículos con la foto asociada
                int articulo1 = articulocen.New_("Hamburguesa", "Hamburguesa buenisima", 20.5f, "foto1.jpg", restaurante1, categoria1);
                int articulo2 = articulocen.New_("Pizza Margarita", "Pizza clasica con tomate y albahaca", 15.0f, "foto2.jpg", restaurante2, categoria2);
                int articulo3 = articulocen.New_("Tarta de Queso", "Tarta de queso con base de galleta", 8.75f, "foto1.jpg", restaurante3, categoria3);
                int articulo4 = articulocen.New_("Spaghetti Carbonara", "Spaghetti con salsa carbonara", 18.0f, "foto1.jpg", restaurante1, categoria4);
                int articulo5 = articulocen.New_("Raviolis de Espinaca", "Raviolis rellenos de espinaca y ricota", 20.0f, "foto1.jpg", restaurante2, categoria4);
                int articulo6 = articulocen.New_("Ensalada César", "Ensalada clásica con pollo, parmesano y crutones", 12.5f, "foto1.jpg", restaurante3, categoria5);
                int articulo7 = articulocen.New_("Ensalada Mediterránea", "Ensalada con aceitunas, tomate, y queso feta", 11.0f, "foto1.jpg", restaurante1, categoria5);
                int articulo8 = articulocen.New_("Costillas BBQ", "Jugosas costillas bañadas en salsa BBQ", 25.0f, "foto1.jpg", restaurante2, categoria1);
                int articulo9 = articulocen.New_("Pizza Cuatro Quesos", "Pizza con una mezcla de cuatro quesos", 16.0f, "foto1.jpg", restaurante3, categoria2);
                int articulo10 = articulocen.New_("Brownie con Helado", "Brownie tibio con helado de vainilla", 9.5f, "foto1.jpg", restaurante1, categoria3);
                int articulo11 = articulocen.New_("Lasaña Boloñesa", "Lasaña con carne y salsa de tomate", 19.5f, "foto1.jpg", restaurante2, categoria4);
                int articulo12 = articulocen.New_("Ensalada Tropical", "Ensalada con mango, piña y frutos secos", 13.0f, "foto1.jpg", restaurante3, categoria5);
                int articulo13 = articulocen.New_("Hamburguesa Doble", "Hamburguesa con doble carne y queso", 22.0f, "foto1.jpg", restaurante1, categoria1);
                int articulo14 = articulocen.New_("Pizza Pepperoni", "Pizza clásica de pepperoni", 14.0f, "foto1.jpg", restaurante2, categoria2);
                int articulo15 = articulocen.New_("Cheesecake de Limón", "Cheesecake refrescante con un toque de limón", 10.0f, "foto1.jpg", restaurante3, categoria3);


                // Imprimiendo confirmaci�n para los art�culos
                Console.WriteLine (" ");
                Console.WriteLine ("Art�culo " + articulo1 + " creado correctamente");
                Console.WriteLine ("Art�culo " + articulo2 + " creado correctamente");
                Console.WriteLine ("Art�culo " + articulo3 + " creado correctamente");
                Console.WriteLine (" ");

                // Crear comentarios adicionales
                int comentario1 = comentariocen.New_ ("No me ha gustado nada", 3, new DateTime (2024, 11, 11), usuario1);
                int comentario2 = comentariocen.New_ ("Excelente servicio y comida", 5, new DateTime (2024, 11, 12), usuario2);
                int comentario3 = comentariocen.New_ ("La comida estaba fr�a", 2, new DateTime (2024, 11, 13), usuario3);

                // Imprimiendo confirmaci�n para los comentarios
                Console.WriteLine ("Comentario " + comentario1 + " creado correctamente");
                Console.WriteLine ("Comentario " + comentario2 + " creado correctamente");
                Console.WriteLine ("Comentario " + comentario3 + " creado correctamente");
                Console.WriteLine (" ");

                // Crear l�neas de pedido adicionales
                int lineapedido1 = lineadpedidocen.New_ (3, "Elemento1", 12, articulo1, pedido1);
                int lineapedido2 = lineadpedidocen.New_ (1, "Elemento2", 20, articulo2, pedido2);
                int lineapedido3 = lineadpedidocen.New_ (2, "Elemento3", 15, articulo3, pedido3);

                // Imprimiendo confirmaci�n para las l�neas de pedido
                Console.WriteLine ("Linea de Pedido " + lineapedido1 + " creada correctamente");
                Console.WriteLine ("Linea de Pedido " + lineapedido2 + " creada correctamente");
                Console.WriteLine ("Linea de Pedido " + lineapedido3 + " creada correctamente");
                Console.WriteLine (" ");

                //OPERACIONES NO CRUD
                pedidocen.ChangeStatus (pedido1, 1);
                Console.WriteLine (" ");
                Console.WriteLine ("Se ha cambiado el estado del pedido");
                Console.WriteLine (" ");

                comentariocen.ChangeCalificacion (comentario1, 10);
                Console.WriteLine (" ");
                Console.WriteLine ("Se ha cambiado la calificacion");
                Console.WriteLine (" ");

                articulocen.ChangeDescripcion (articulo1, "La mejor de la zona");
                Console.WriteLine (" ");
                Console.WriteLine ("Se ha cambiado la descripcion");
                Console.WriteLine (" ");

                usuariocen.ModifyName (usuario2, "Jorge");
                Console.WriteLine (" ");
                Console.WriteLine ("Se ha cambiado el nombre");
                Console.WriteLine (" ");

                //LOGIN
                if (usuariocen.Login (usuario1, "123") != null) ;
                Console.WriteLine (" ");
                Console.WriteLine ("Login correcto");
                Console.WriteLine (" ");

                //OPERACIONES CRUD

                //

                IList<ArticuloEN> listArticulosRestaurante = articulocen.GetArticlesByRestaurant (restaurante1);
                Console.WriteLine (" ");
                Console.WriteLine ("Consulta los articulos del restaurante");

                foreach (ArticuloEN articulo in listArticulosRestaurante) { // recorrer la lista
                        Console.WriteLine ("Artículo " + articulo.Nombre + " con ID " + articulo.Id);
                }
                Console.WriteLine (" ");


                IList<PedidoEN> listaPedidosUsuario = pedidocen.GetPedidosUsu (usuario1);

                Console.WriteLine (" ");

                Console.WriteLine ("Consulta de los pedidos del usuario con dni: " + usuario1);

                foreach (PedidoEN pedido in listaPedidosUsuario) { // recorrer la lista
                        Console.WriteLine ("Pedido " + pedido.Id + " con estado " + pedido.Estado);
                }
                Console.WriteLine (" ");

                IList<PedidoEN> listaPedidoEstado = pedidocen.GetEstadoPedido (DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.entregado);

                Console.WriteLine (" ");
                Console.WriteLine ("Consulta de los usuarios con determinado estado ");

                foreach (PedidoEN pedido in listaPedidoEstado) { // recorrer la lista
                        Console.WriteLine ("El pedido: " + pedido.Id);
                }
                Console.WriteLine (" ");
                /*PROTECTED REGION END*/
        }
        catch (Exception ex)
        {
                System.Console.WriteLine (ex.InnerException);
                throw;
        }
}
}
}
