namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Context = context;
    }

    public void FactoryRegistration(CEFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        return _factory?.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        ArgumentNullException.ThrowIfNull(companieslist);

        var companies = companieslist.ToArray();
        foreach (var removedCompany in Context.Companies.Except(companies))
        {
            ClearEmployees(removedCompany);
        }

        Context.Companies.Clear();
        foreach (var company in companies)
        {
            foreach (var employee in company.Employees)
            {
                employee.CompanyId = company.Id;
                employee.Company = company;
            }

            Context.Companies.Add(company);
        }

        return companies.Length;
    }

    public Company? UpdateCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);
        EntityValidation.RequireName(company.Name, nameof(company));

        var storedCompany = GetCompany(company.Id);
        if (storedCompany is not null)
        {
            storedCompany.Name = company.Name;
        }

        return storedCompany;
    }

    public void RemoveCompany(Company? company)
    {
        var storedCompany = company is null ? null : GetCompany(company.Id);
        if (storedCompany is null)
        {
            return;
        }

        ClearEmployees(storedCompany);
        Context.Companies.Remove(storedCompany);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToArray();
    }

    public Company? GetCompany(int id)
    {
        return id > 0 ? Context.Companies.FirstOrDefault(company => company.Id == id) : null;
    }

    public Employee? AddEmployee(string employeeName, Company? company)
    {
        return _factory?.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        return _factory?.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);

        var storedCompany = GetCompany(company.Id);
        if (storedCompany is null)
        {
            return 0;
        }

        // The input may be the same list as the company's current employees.
        var employees = emplist.ToArray();
        ClearEmployees(storedCompany);

        foreach (var employee in employees)
        {
            var previousCompany = GetCompany(employee.CompanyId);
            if (previousCompany != storedCompany)
            {
                previousCompany?.Employees.Remove(employee);
            }

            employee.CompanyId = storedCompany.Id;
            employee.Company = storedCompany;
            storedCompany.Employees.Add(employee);
        }

        return employees.Length;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);
        EntityValidation.RequireName(employee.Name, nameof(employee));

        var storedEmployee = GetEmployee(employee.Id, company.Id);
        if (storedEmployee is not null)
        {
            storedEmployee.Name = employee.Name;
        }

        return storedEmployee;
    }

    public void RemoveEmployee(Employee? employee, Company? company)
    {
        var storedCompany = company is null ? null : GetCompany(company.Id);
        var storedEmployee = storedCompany?.Employees.FirstOrDefault(item => item.Id == employee?.Id);
        if (storedCompany is null || storedEmployee is null)
        {
            return;
        }

        storedCompany.Employees.Remove(storedEmployee);
        storedEmployee.Company = null;
    }

    public IEnumerable<Employee> GetEmployees(Company? company)
    {
        return company is null ? Array.Empty<Employee>() : GetCompany(company.Id)?.Employees.ToArray() ?? Array.Empty<Employee>();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0)
        {
            return null;
        }

        return GetCompany(companyId)?.Employees.FirstOrDefault(employee => employee.Id == employeeId);
    }

    private static void ClearEmployees(Company company)
    {
        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }

        company.Employees.Clear();
    }
}
