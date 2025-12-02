using CIToolkit4.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CIToolkit4.Data;
using CIToolkit4.Models;

namespace CIToolkit4
{
   
        public static class MauiProgram
        {
            public static MauiApp CreateMauiApp()
            {
                var builder = MauiApp.CreateBuilder();
                builder
                    .UseMauiApp<App>();


                builder.Services.AddDbContextFactory<AppDbContext>(options =>
                {
                    options.UseSqlite("Filename=software.db");
                });

                builder.Services.AddSingleton<SoftwareRepository>();

                builder.Services.AddMauiBlazorWebView();

#if DEBUG
                builder.Services.AddBlazorWebViewDeveloperTools();
#endif

                return builder.Build();
            }
        }
    
}
