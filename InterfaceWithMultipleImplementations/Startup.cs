using InterfaceWithMultipleImplementations.Services.Banners;
using InterfaceWithMultipleImplementations.Services.Banners.Resolver;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace InterfaceWithMultipleImplementations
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
            services.AddControllersWithViews();

            AddServiceBanners(services);
            services.AddScoped<IServiceBannerResolver, ServiceBannerResolver>();
        }
        // Registra automáticamente en el contenedor de DI todas las clases que
        // implementen IServiceBanners<T>, sin tener que hacerlo manualmente
        // (p. ej. ServiceBannersA : IServiceBanners<BannerAccountA>,
        //         ServiceBannersB : IServiceBanners<BannerAccountB>, ...).
        public void AddServiceBanners(IServiceCollection services)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine(" AddServiceBanners: iniciando auto-registro por DI");
            Console.WriteLine("==================================================");

            // "Tipo abierto" IServiceBanners<> (sin TBannerOutput definido).
            // Sirve para comparar contra cualquier IServiceBanners<lo-que-sea>.
            Type openBannerInterface = typeof(IServiceBanners<>);
            Console.WriteLine($"[setup] Buscando implementaciones de: {openBannerInterface}");

            // Todos los assemblies cargados en el dominio actual: ahí buscaremos
            // las clases que implementan la interfaz.
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            Console.WriteLine($"[setup] Assemblies cargados en el dominio: {assemblies.Length}");

            // Aquí iremos juntando las clases concretas (las implementaciones)
            // que cumplen IServiceBanners<T>.
            List<Type> bannerImplementations = new List<Type>();

            // PASO 1: recorrer todos los tipos de todos los assemblies y quedarnos
            // con los que implementan IServiceBanners<algo>.
            Console.WriteLine();
            Console.WriteLine("--- PASO 1: escaneando assemblies ---");
            foreach (Assembly assembly in assemblies)
            {
                foreach (Type candidateType in assembly.GetTypes())
                {
                    // Interfaces que implementa la clase actual.
                    Type[] interfaces = candidateType.GetInterfaces();

                    foreach (Type implementedInterface in interfaces)
                    {
                        // Es genérica (ej. IServiceBanners<BannerAccountA>) y su
                        // "tipo abierto" coincide con IServiceBanners<> => match.
                        if (implementedInterface.IsGenericType &&
                            implementedInterface.GetGenericTypeDefinition() == openBannerInterface)
                        {
                            Console.WriteLine($"  [match] {candidateType.FullName}");
                            Console.WriteLine($"          implementa {implementedInterface}");
                            Console.WriteLine($"          (en assembly: {assembly.GetName().Name})");

                            bannerImplementations.Add(candidateType);
                            // break: ya sabemos que esta clase califica, no hace falta
                            // seguir mirando el resto de sus interfaces.
                            break;
                        }
                    }
                }
            }
            Console.WriteLine($"[paso 1] Total de implementaciones encontradas: {bannerImplementations.Count}");

            // PASO 2: por cada implementación encontrada, averiguar con qué
            // tipo concreto cerró el genérico (ej. IServiceBanners<BannerAccountA>)
            // y registrar la pareja interfaz -> implementación en el contenedor.
            Console.WriteLine();
            Console.WriteLine("--- PASO 2: registrando en el contenedor de DI ---");
            foreach (Type bannerImplementation in bannerImplementations)
            {
                Console.WriteLine($"  [impl] Procesando {bannerImplementation.Name}");

                // Aquí guardaremos la interfaz cerrada concreta, p. ej.
                // IServiceBanners<BannerAccountA>, que es la que se usa para inyectar.
                Type closedBannerInterface = null;

                foreach (Type interfaceType in bannerImplementation.GetInterfaces())
                {
                    if (interfaceType.IsGenericType &&
                        interfaceType.GetGenericTypeDefinition() == openBannerInterface)
                    {
                        closedBannerInterface = interfaceType;
                        Console.WriteLine($"         interfaz cerrada detectada: {interfaceType}");
                    }
                }

                // Si se encontró la interfaz cerrada, registrarla con scope por request:
                // cada request HTTP obtendrá una nueva instancia de la implementación.
                if (closedBannerInterface != null)
                {
                    services.AddScoped(closedBannerInterface, bannerImplementation);
                    Console.WriteLine($"         => AddScoped({closedBannerInterface.Name}, {bannerImplementation.Name})");
                }
                else
                {
                    Console.WriteLine("         (no se registró: no se encontró interfaz cerrada)");
                }
            }

            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine(" AddServiceBanners: finalizado");
            Console.WriteLine("==================================================");
        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
