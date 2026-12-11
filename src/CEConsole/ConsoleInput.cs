namespace CEConsole;

internal static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string input = ReadString(prompt) ?? throw new EndOfStreamException();
            if (int.TryParse(input, out int result))
            {
                return result;
            }

            ViewUtils.PrintError("Введите целое число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие [y/n]: ")
    {
        while (true)
        {
            switch (ReadString(prompt)?.ToLowerInvariant())
            {
                case "y" or "yes" or "да" or "д":
                    return true;
                case "n" or "no" or "нет" or "н" or null:
                    return false;
                default:
                    ViewUtils.PrintError("Введите y/n, yes/no, да/нет или д/н.");
                    break;
            }
        }
    }
}
