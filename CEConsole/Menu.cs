using libCompEmp;

namespace CEConsole
{
    public class Menu
    {
        private readonly Repository _repo;
        private bool _running = true;

        public Menu(Repository repository)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public void Run()
        {
            while (_running)
            {
                ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
                Console.WriteLine("1. Управление компаниями");
                Console.WriteLine("2. Управление сотрудниками");
                Console.WriteLine("3. Просмотр данных");
                Console.WriteLine("4. Очистка всех данных");
                Console.WriteLine("5. Выход");

                var choice = ConsoleInput.ReadInt("Выберите пункт: ");
                switch (choice)
                {
                    case 1:
                        ShowCompaniesMenu();
                        break;
                    case 2:
                        ShowEmployeesMenu();
                        break;
                    case 3:
                        ShowData();
                        break;
                    case 4:
                        ClearAllData();
                        break;
                    case 5:
                        _running = false;
                        break;
                    default:
                        ViewUtils.PrintError("Нет такого пункта меню.");
                        break;
                }
            }
        }

        private void ShowCompaniesMenu()
        {
            var back = false;
            while (!back)
            {
                ViewUtils.PrintHeader("Управление компаниями");
                Console.WriteLine("1. Добавить компанию");
                Console.WriteLine("2. Показать список компаний");
                Console.WriteLine("3. Обновить компанию");
                Console.WriteLine("4. Удалить компанию");
                Console.WriteLine("5. Назад");

                var choice = ConsoleInput.ReadInt("Выберите пункт: ");
                switch (choice)
                {
                    case 1:
                        AddCompany();
                        break;
                    case 2:
                        ListCompanies();
                        break;
                    case 3:
                        UpdateCompany();
                        break;
                    case 4:
                        DeleteCompany();
                        break;
                    case 5:
                        back = true;
                        break;
                    default:
                        ViewUtils.PrintError("Нет такого пункта меню.");
                        break;
                }
            }
        }

        private void AddCompany()
        {
            ViewUtils.PrintHeader("Добавить компанию");

            var name = ConsoleInput.ReadString("Введите название компании: ");
            if (name is null)
            {
                ViewUtils.PrintError("Название не может быть пустым.");
                ViewUtils.Pause();
                return;
            }

            try
            {
                var company = _repo.AddCompany(name);
                if (company is null)
                {
                    ViewUtils.PrintError("Не удалось создать компанию (фабрика не зарегистрирована).");
                    ViewUtils.Pause();
                    return;
                }

                ViewUtils.PrintMessage($"Компания создана: [ID: {company.Id}] {company.Name}");
            }
            catch (ArgumentException)
            {
                ViewUtils.PrintError("Название не может быть пустым.");
            }

            ViewUtils.Pause();
        }

        private void ListCompanies()
        {
            ViewUtils.PrintHeader("Список компаний");

            var companies = _repo.GetCompanies().ToList();
            if (companies.Count == 0)
            {
                ViewUtils.PrintMessage("Компаний пока нет.");
                ViewUtils.Pause();
                return;
            }

            foreach (var company in companies)
            {
                ViewUtils.PrintCompanyInfo(company);
            }

            ViewUtils.Pause();
        }

        private void UpdateCompany()
        {
            ViewUtils.PrintHeader("Обновить компанию");

            var id = ConsoleInput.ReadInt("Введите ID компании: ");
            var existing = _repo.GetCompany(id);
            if (existing is null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                ViewUtils.Pause();
                return;
            }

            var name = ConsoleInput.ReadString($"Новое название (текущее: {existing.Name}): ");
            if (name is null)
            {
                ViewUtils.PrintMessage("Действие отменено.");
                ViewUtils.Pause();
                return;
            }

            try
            {
                var result = _repo.UpdateCompany(new Company(name, existing.Id));
                if (result is null)
                {
                    ViewUtils.PrintError("Компания не найдена.");
                    ViewUtils.Pause();
                    return;
                }

                ViewUtils.PrintMessage($"Компания обновлена: [ID: {result.Id}] {result.Name}");
            }
            catch (ArgumentException)
            {
                ViewUtils.PrintError("Название не может быть пустым.");
            }

            ViewUtils.Pause();
        }

        private void DeleteCompany()
        {
            ViewUtils.PrintHeader("Удалить компанию");

            var id = ConsoleInput.ReadInt("Введите ID компании: ");
            var existing = _repo.GetCompany(id);
            if (existing is null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                ViewUtils.Pause();
                return;
            }

            ViewUtils.PrintMessage($"Компания: [ID: {existing.Id}] {existing.Name} (сотрудников: {existing.Employees.Count})");
            if (!ConsoleInput.Confirm("Удалить компанию вместе с сотрудниками? (y/n): "))
            {
                ViewUtils.PrintMessage("Действие отменено.");
                ViewUtils.Pause();
                return;
            }

            _repo.RemoveCompany(existing);
            ViewUtils.PrintMessage("Компания удалена.");

            ViewUtils.Pause();
        }

        private void ShowEmployeesMenu()
        {
            var back = false;
            while (!back)
            {
                ViewUtils.PrintHeader("Управление сотрудниками");
                Console.WriteLine("1. Добавить сотрудника");
                Console.WriteLine("2. Показать сотрудников");
                Console.WriteLine("3. Обновить сотрудника");
                Console.WriteLine("4. Удалить сотрудника");
                Console.WriteLine("5. Назад");

                var choice = ConsoleInput.ReadInt("Выберите пункт: ");
                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        ListEmployees();
                        break;
                    case 3:
                        UpdateEmployee();
                        break;
                    case 4:
                        DeleteEmployee();
                        break;
                    case 5:
                        back = true;
                        break;
                    default:
                        ViewUtils.PrintError("Нет такого пункта меню.");
                        break;
                }
            }
        }

        private void AddEmployee()
        {
            ViewUtils.PrintHeader("Добавить сотрудника");

            var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);
            if (company is null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                ViewUtils.Pause();
                return;
            }

            var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
            if (name is null)
            {
                ViewUtils.PrintError("Имя не может быть пустым.");
                ViewUtils.Pause();
                return;
            }

            var employee = _repo.AddEmployee(name, companyId);
            if (employee is null)
            {
                ViewUtils.PrintError("Не удалось создать сотрудника.");
                ViewUtils.Pause();
                return;
            }

            ViewUtils.PrintMessage($"Сотрудник создан: [Emp.ID: {employee.Id}] {employee.Name} -> Компания: [{company.Name}]");
            ViewUtils.Pause();
        }

        private void ListEmployees()
        {
            ViewUtils.PrintHeader("Список сотрудников");

            var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);
            if (company is null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                ViewUtils.Pause();
                return;
            }

            var employees = _repo.GetEmployees(company).ToList();
            if (employees.Count == 0)
            {
                ViewUtils.PrintMessage("Сотрудников пока нет.");
                ViewUtils.Pause();
                return;
            }

            foreach (var employee in employees)
            {
                ViewUtils.PrintEmployeeInfo(employee);
            }

            ViewUtils.Pause();
        }

        private void UpdateEmployee()
        {
            ViewUtils.PrintHeader("Обновить сотрудника");

            var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);
            if (company is null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                ViewUtils.Pause();
                return;
            }

            var employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
            var existing = _repo.GetEmployee(employeeId, companyId);
            if (existing is null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                ViewUtils.Pause();
                return;
            }

            var name = ConsoleInput.ReadString($"Новое имя (текущее: {existing.Name}): ");
            if (name is null)
            {
                ViewUtils.PrintMessage("Действие отменено.");
                ViewUtils.Pause();
                return;
            }

            try
            {
                var result = _repo.UpdateEmployee(new Employee(name, existing.Id, company.Id), company);
                if (result is null)
                {
                    ViewUtils.PrintError("Сотрудник не найден.");
                    ViewUtils.Pause();
                    return;
                }

                ViewUtils.PrintMessage($"Сотрудник обновлён: [Emp.ID: {result.Id}] {result.Name}");
            }
            catch (ArgumentException)
            {
                ViewUtils.PrintError("Имя не может быть пустым.");
            }

            ViewUtils.Pause();
        }

        private void DeleteEmployee()
        {
            ViewUtils.PrintHeader("Удалить сотрудника");

            var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);
            if (company is null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                ViewUtils.Pause();
                return;
            }

            var employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
            var existing = _repo.GetEmployee(employeeId, companyId);
            if (existing is null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                ViewUtils.Pause();
                return;
            }

            if (!ConsoleInput.Confirm($"Удалить сотрудника [{existing.Name}]? (y/n): "))
            {
                ViewUtils.PrintMessage("Действие отменено.");
                ViewUtils.Pause();
                return;
            }

            _repo.RemoveEmployee(existing, company);
            ViewUtils.PrintMessage("Сотрудник удалён.");
            ViewUtils.Pause();
        }

        private void ShowData()
        {
            ViewUtils.PrintHeader("Просмотр данных");

            var companies = _repo.GetCompanies().ToList();
            Console.WriteLine($"Всего компаний: {companies.Count}");
            ViewUtils.PrintSeparator();

            foreach (var company in companies)
            {
                ViewUtils.PrintCompanyInfo(company);
                foreach (var employee in company.Employees)
                {
                    ViewUtils.PrintEmployeeInfo(employee);
                }
                ViewUtils.PrintSeparator();
            }

            ViewUtils.Pause();
        }

        private void ClearAllData()
        {
            ViewUtils.PrintHeader("Очистка всех данных");

            if (!ConsoleInput.Confirm("Удалить все компании и сотрудников? (y/n): "))
            {
                ViewUtils.PrintMessage("Действие отменено.");
                ViewUtils.Pause();
                return;
            }

            foreach (var company in _repo.GetCompanies().ToList())
            {
                _repo.RemoveCompany(company);
            }

            ViewUtils.PrintMessage("Все данные удалены.");
            ViewUtils.Pause();
        }
    }
}
