using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using System;

namespace NUEVOPROYECTO
{

    public class Startup
    {

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            // Agregar soporte para caché en memoria y sesiones
            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Registrar los servicios de UsuarioCEN y UsuarioRepository
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<UsuarioCEN>();

            // Registrar el repositorio de artículos
            services.AddScoped<IArticuloRepository, ArticuloRepository>();

            // Agregar soporte para controladores y vistas
            services.AddControllersWithViews();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage(); // Página detallada para errores en desarrollo
            }
            else
            {
                app.UseExceptionHandler("/Home/Error"); // Página de error en producción
            }

            app.UseStaticFiles(); // Permitir servir archivos estáticos

            app.UseRouting(); // Configurar el enrutamiento

            app.UseSession(); // Habilitar sesiones (IMPORTANTE: Colócalo antes de Authorization)

            app.UseAuthorization(); // Habilitar autorización

            // Configurar rutas
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
