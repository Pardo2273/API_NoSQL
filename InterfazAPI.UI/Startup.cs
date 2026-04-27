using InterfazAPI.UI.Data;
using InterfazAPI.UI.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InterfazAPI.UI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();
            services.AddServerSideBlazor();
            //services.AddSingleton<WeatherForecastService>(); podemos eliminarlo, solo lo comento por cualquier posible fallo que se pueda presentar
            //como toda inyeccion de dependencias se debe de colocar aqui...
            services.AddHttpClient<IAvionService, AvionService>(client => { client.BaseAddress = new Uri("https://localhost:44328/"); });
            services.AddHttpClient<IClienteService, ClienteService>(client => { client.BaseAddress = new Uri("https://localhost:44328/"); });
            services.AddHttpClient<IOpinionService, OpinionService>(client => { client.BaseAddress = new Uri("https://localhost:44328/"); });
            //la direccion sale del archivo que esta en el api en la parte de las propiedades en la linea 7 y 8 la union de esas 2 lineas me otorgan la direccion    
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
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
