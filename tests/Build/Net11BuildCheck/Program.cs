using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.Versioning;
using iNKORE.UI.WPF.Modern;
using iNKORE.UI.WPF.Modern.Controls;

var assemblies = new[]
{
    typeof(ThemeResources).Assembly,
    typeof(NavigationView).Assembly,
    Assembly.Load("iNKORE.UI.WPF")
};

foreach (var assembly in assemblies)
{
    var framework = assembly.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName;
    if (framework != ".NETCoreApp,Version=v11.0")
    {
        Console.Error.WriteLine($"{assembly.GetName().Name} targets {framework ?? "<unknown>"}, expected .NET 11.");
        return 1;
    }

    Console.WriteLine($"{assembly.GetName().Name}: {framework}");
}

var resources = new ResourceManager("iNKORE.UI.WPF.Modern.Controls.Windows.NavigationView.Strings.Resources", typeof(NavigationView).Assembly);
var settings = resources.GetString("SettingsButtonName", CultureInfo.GetCultureInfo("zh-TW"));
if (settings != "\u8a2d\u5b9a")
{
    Console.Error.WriteLine($"Traditional Chinese settings label was '{settings}', expected '\u8a2d\u5b9a'.");
    return 1;
}
Console.WriteLine("Traditional Chinese resources loaded successfully.");

return 0;
