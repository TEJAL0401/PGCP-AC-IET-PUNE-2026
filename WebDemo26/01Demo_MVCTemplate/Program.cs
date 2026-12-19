using static System.Net.Mime.MediaTypeNames;

namespace _01Demo_MVCTemplate
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Read Configuration files like: appSetting.json / launchSetting.json
            //prpare DI and hosting.
            var builder = WebApplication.CreateBuilder(args);

            // Services bind - Application need
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Now ASP.NET creates the actual application.
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            // Middlewares- helper C# Classes , handles every HTTP request.

            // It checks the URL.
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // Application: gets configured based on dependency services and middlewares, host your application on IIS/ Kestrel web server and also it strats the web application.. just like app.listen() from node application
            app.Run();
        }
    }
}
