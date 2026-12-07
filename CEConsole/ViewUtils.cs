using libCompEmp;

namespace CEConsole
{
    public static class ViewUtils
    {
        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine("========================");
            Console.WriteLine(title);
            Console.WriteLine("========================");
        }

        public static void PrintSeparator()
        {
            Console.WriteLine("------------------------");
        }

        public static void PrintCompanyInfo(Company company)
        {
            Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
        }

        public static void PrintEmployeeInfo(Employee employee)
        {
            Console.WriteLine($"[Emp.ID: {employee.Id}] {employee.Name} -> Компания: [{employee.Company?.Name ?? "-"}]");
        }

        public static void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        public static void PrintError(string message)
        {
            Console.WriteLine($"Ошибка: {message}");
        }

        public static void Pause()
        {
            Console.WriteLine("\nНажмите Enter, чтобы продолжить...");
            Console.ReadLine(); 
        }
    }
}
