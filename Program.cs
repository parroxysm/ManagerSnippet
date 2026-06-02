using Avalonia;
using Avalonia.ReactiveUI;
using System;

namespace ManagerSnippet;

sealed class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            // Încercăm să pornim aplicația normal
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            // Dacă ceva crapă silențios, îl prindem aici și îl printăm
            Console.WriteLine("\n=======================================");
            Console.WriteLine(" ❌ EROARE FATALĂ LA PORNIREA APLICAȚIEI:");
            Console.WriteLine("=======================================");
            Console.WriteLine(ex.ToString());
            Console.WriteLine("=======================================");
            Console.WriteLine("Apasă tasta ENTER pentru a închide...");
            Console.ReadLine(); 
        }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}