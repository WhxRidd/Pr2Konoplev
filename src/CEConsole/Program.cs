using System.Text;

namespace CEConsole;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        using var dependencies = new AppContextInitializer();
        var menu = new Menu(dependencies.Repository);

        try
        {
            menu.Run();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }
    }
}
