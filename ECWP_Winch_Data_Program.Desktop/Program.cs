using Avalonia;
using ViewModels;
using System;
using System.Globalization;

namespace ECWP_Winch_Data_Program.Desktop;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    //original Void Main
    //public static void Main(string[] args) => BuildAvaloniaApp()
    //    .StartWithClassicDesktopLifetime(args);

    //Updated Void Main to include Exception Logger
    public static void Main(string[] args)
    {
        // Winch data, settings and logs are written and read with a "." decimal point and
        // commas between fields, whatever the computer's regional settings: a locale with a
        // decimal comma (most of Europe) would otherwise misread and miswrite every number.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        ExceptionLogger.RegisterUnhandledExceptionLogging(); // Register the logger

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }
    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
         .With(new X11PlatformOptions
         {
             // Set your X11 options here
             UseDBusFilePicker = false
         })
            .WithInterFont()
            .LogToTrace();



}
