using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using StudentGradeProjectMAUI.Data.Interfaces;
using StudentGradeProjectMAUI.Data.Services;
using StudentGradeProjectMAUI.ViewModels;

namespace StudentGradeProjectMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddScoped<IStudentApiClient, StudentApiClient>();
            builder.Services.AddScoped<IDataRepository, ApiDataRepository>();

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddScoped<GradesPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<GradesPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
