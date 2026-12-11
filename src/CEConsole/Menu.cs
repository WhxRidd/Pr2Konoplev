using libCompEmp;

namespace CEConsole;

internal sealed class Menu(IRepository repository)
{
    public void Run() => RunMenu(
        "Менеджмент компаний и сотрудников", "Выход",
        ("Управление компаниями", ManageCompanies),
        ("Управление сотрудниками", ManageEmployees),
        ("Просмотр данных", ShowData),
        ("Очистка всех данных", ClearData));

    private void ManageCompanies() => RunMenu(
        "Управление компаниями", "Назад",
        ("Добавить компанию", AddCompany),
        ("Показать список компаний", ListCompanies),
        ("Обновить компанию", UpdateCompany),
        ("Удалить компанию", RemoveCompany));

    private void ManageEmployees() => RunMenu(
        "Управление сотрудниками", "Назад",
        ("Добавить сотрудника", AddEmployee),
        ("Показать сотрудников", ListEmployees),
        ("Обновить сотрудника", UpdateEmployee),
        ("Удалить сотрудника", RemoveEmployee));

    private void AddCompany()
    {
        string? name = ReadName("Название компании: ");
        if (name is null)
        {
            return;
        }

        Company? company = repository.AddCompany(name);
        if (company is null)
        {
            ViewUtils.PrintError("Не удалось добавить компанию.");
            return;
        }

        ViewUtils.PrintMessage($"Компания «{company.Name}» добавлена. ID: {company.Id}.");
    }

    private void ListCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        Company[] companies = repository.GetCompanies().ToArray();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Length}");

        foreach (Company company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
        }
    }

    private void UpdateCompany()
    {
        Company? company = ReadCompany();
        if (company is null)
        {
            return;
        }

        string? name = ReadName("Новое название компании: ");
        if (name is null)
        {
            return;
        }

        if (repository.UpdateCompany(new Company(name, company.Id)) is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        ViewUtils.PrintMessage("Компания обновлена.");
    }

    private void RemoveCompany()
    {
        Company? company = ReadCompany();
        if (company is null || !ConfirmAction($"Удалить компанию «{company.Name}» и её сотрудников [y/n]? "))
        {
            return;
        }

        repository.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания и её сотрудники удалены.");
    }

    private void AddEmployee()
    {
        Company? company = ReadCompany();
        if (company is null)
        {
            return;
        }

        string? name = ReadName("Имя сотрудника: ");
        if (name is null)
        {
            return;
        }

        Employee? employee = repository.AddEmployee(name, company);
        if (employee is null)
        {
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
            return;
        }

        ViewUtils.PrintMessage($"Сотрудник «{employee.Name}» добавлен. ID: {employee.Id}.");
    }

    private void ListEmployees()
    {
        ViewUtils.PrintHeader("Список сотрудников");
        Employee[] employees = repository.GetCompanies().SelectMany(repository.GetEmployees).ToArray();
        ViewUtils.PrintMessage($"Всего сотрудников: {employees.Length}");

        foreach (Employee employee in employees)
        {
            ViewUtils.PrintEmployeeInfo(employee);
        }
    }

    private void UpdateEmployee()
    {
        Company? company = ReadCompany();
        if (company is null)
        {
            return;
        }

        Employee? employee = ReadEmployee(company);
        if (employee is null)
        {
            return;
        }

        string? name = ReadName("Новое имя сотрудника: ");
        if (name is null)
        {
            return;
        }

        if (repository.UpdateEmployee(new Employee(name, employee.Id, company), company) is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        ViewUtils.PrintMessage("Сотрудник обновлён.");
    }

    private void RemoveEmployee()
    {
        Company? company = ReadCompany();
        if (company is null)
        {
            return;
        }

        Employee? employee = ReadEmployee(company);
        if (employee is null || !ConfirmAction($"Удалить сотрудника «{employee.Name}» [y/n]? "))
        {
            return;
        }

        repository.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
    }

    private void ShowData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        Company[] companies = repository.GetCompanies().ToArray();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Length}");

        foreach (Company company in companies)
        {
            Console.WriteLine();
            ViewUtils.PrintCompanyInfo(company);

            foreach (Employee employee in repository.GetEmployees(company))
            {
                ViewUtils.PrintEmployeeInfo(employee);
            }
        }
    }

    private void ClearData()
    {
        if (ConfirmAction("Очистить все данные [y/n]? "))
        {
            repository.AddCompanies([]);
            ViewUtils.PrintMessage("Все данные удалены.");
        }
    }

    private Company? ReadCompany()
    {
        int? companyId = ReadId("ID компании: ");
        if (companyId is null)
        {
            return null;
        }

        Company? company = repository.GetCompany(companyId.Value);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
        }

        return company;
    }

    private Employee? ReadEmployee(Company company)
    {
        int? employeeId = ReadId("ID сотрудника: ");
        if (employeeId is null)
        {
            return null;
        }

        Employee? employee = repository.GetEmployee(employeeId.Value, company.Id);
        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
        }

        return employee;
    }

    private static void RunMenu(string title, string exitLabel, params (string Label, Action Execute)[] items)
    {
        int exitChoice = items.Length + 1;
        while (true)
        {
            ViewUtils.PrintHeader(title);
            for (int index = 0; index < items.Length; index++)
            {
                ViewUtils.PrintMessage($"{index + 1}. {items[index].Label}");
            }

            ViewUtils.PrintMessage($"{exitChoice}. {exitLabel}");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");
            while (choice < 1 || choice > exitChoice)
            {
                ViewUtils.PrintError($"Выберите пункт от 1 до {exitChoice}.");
                choice = ConsoleInput.ReadInt("Выберите пункт: ");
            }

            if (choice == exitChoice)
            {
                return;
            }

            items[choice - 1].Execute();
        }
    }

    private static int? ReadId(string prompt)
    {
        int id = ConsoleInput.ReadInt(prompt);
        if (id > 0)
        {
            return id;
        }

        ViewUtils.PrintError("ID должен быть положительным числом.");
        return null;
    }

    private static string? ReadName(string prompt)
    {
        string name = ConsoleInput.ReadString(prompt) ?? throw new EndOfStreamException();
        if (name.Length > 0)
        {
            return name;
        }

        ViewUtils.PrintError("Введите непустое название или имя.");
        return null;
    }

    private static bool ConfirmAction(string prompt)
    {
        if (ConsoleInput.Confirm(prompt))
        {
            return true;
        }

        ViewUtils.PrintMessage("Действие отменено.");
        return false;
    }
}
