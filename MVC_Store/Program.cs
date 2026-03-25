using Entites.Models;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Contracts;
using Services;
using Services.Contracts;

namespace MVC_Store
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            //Böylece sayfaya razorPage Mantığını oluşturduk böylece Controller olmadan da Geliştirme yapabileceğiz...
            builder.Services.AddRazorPages();
            builder.Services.AddDbContext<RepositoryContext>(
                options =>
                {
                    options.UseSqlite(builder.Configuration.GetConnectionString("sqlConnection")
                        ,b=>b.MigrationsAssembly("MVC_Store")
                        );
                }
                );
            //Repository
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IRepositoryManager, RepositoryManager>();

            //Services
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddScoped<IProductService, ProductManager>();
            builder.Services.AddScoped<ICategoryService, CategoryManager>();

            //Cart kaydını Oluşturduk
            builder.Services.AddSingleton<Cart>();

            //AutoMapper Kaydı Oluşturduk...
            builder.Services.AddAutoMapper(typeof(Program));

            var app = builder.Build();

            app.UseStaticFiles();//Statik dosyaları(Html,Css,Javascript) kullanmamızı sağlar.
            app.UseHttpsRedirection();
            app.UseRouting();
            //Eğer sayfamız birden fazla yönlendirme içeriyorsa Bu şekilde tanımlamak en iyi yöntemdir.
            app.UseEndpoints(
                endpoints =>
                {
                    endpoints.MapAreaControllerRoute(name:"Admin",areaName:"Admin",pattern:"Admin/{controller=Dashboard}/{action=Index}/{id?}");
                    app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

                    //RazorPages ile endpoint yapımız bozulmasın diye ekledik.
                    endpoints.MapRazorPages();
                }
                );
           

            app.Run();
        }
    }
}
