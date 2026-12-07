namespace CEConsole
{
    public static class ConsoleInput
    {
        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int result;
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                ViewUtils.PrintError("Введите целое число.");
                Console.Write(prompt);
            }

            return result;
        }

        public static string? ReadString(string prompt)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            return string.IsNullOrEmpty(input) ? null : input;
        }

        public static bool Confirm(string prompt = "Подтвердите (y/n): ")
        {
            while (true)
            {
                Console.Write(prompt);
                var answer = Console.ReadLine()?.Trim().ToLowerInvariant();

                switch (answer)
                {
                    case "y":
                    case "yes":
                    case "да":
                    case "д":
                        return true;
                    case "n":
                    case "no":
                    case "нет":
                    case "н":
                        return false;
                    default:
                        ViewUtils.PrintError("Введите y (да) или n (нет).");
                        break;
                }
            }
        }
    }
}
