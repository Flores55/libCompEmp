namespace CEConsole
{
    public class Program
    {
        public static void Main()
        {
            var repository = AppContextInitializer.CreateRepository();
            var app = new Menu(repository);
            app.Run();
        }
    }
}
