using Microsoft.Extensions.Logging;
using Miniprojekt_Sparz.ViewModels;
using CommunityToolkit.Maui;
using Miniprojekt_Sparz.Data.Services;
using Syncfusion.Maui.Core.Hosting;
using Syncfusion.Maui.Core;
using Syncfusion.Maui.Scheduler;
using Miniprojekt_Sparz.Core.ViewModels;
using Miniprojekt_Sparz.Pages;

namespace Miniprojekt_Sparz
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionCore()
                
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<MainPage>();

            builder.Services.AddSingleton<ReportViewModel>();
            builder.Services.AddSingleton<ReportPage>();

            string path = FileSystem.AppDataDirectory;
            string filename = "data.sqlite";

            string fullpath = System.IO.Path.Combine(path, filename);
            System.Diagnostics.Debug.WriteLine("Pfad:");
            System.Diagnostics.Debug.WriteLine(path);

            builder.Services.AddSingleton<IRepository>(new SqLiteRepository(fullpath));

            
            
#if DEBUG
            builder.Logging.AddDebug();
           


#endif

            return builder.Build();
        }
    }
}
