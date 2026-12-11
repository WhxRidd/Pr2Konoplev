using Xunit;

namespace libCompEmp.Tests;

public sealed class EmployeeTests : IDisposable
{
    private readonly ApplicationContext _context = new();
    private readonly Repository _repository;
    private readonly CEFactory _factory;

    public EmployeeTests()
    {
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
    }

    [Fact]
    public void AddEmployee_WithoutRegisteredFactory_ReturnsNullForBothOverloads()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");

        // Act
        var byCompany = _repository.AddEmployee("Иван", company);
        var byId = _repository.AddEmployee("Иван", company.Id);

        // Assert
        Assert.Null(byCompany);
        Assert.Null(byId);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_AddsLinkedEmployee()
    {
        // Arrange
        _repository.FactoryRegistration(_factory);
        var company = _repository.AddCompany("Test")!;

        // Act
        var employee = _repository.AddEmployee("Иван", company);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("Иван", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsLinkedEmployee()
    {
        // Arrange
        _repository.FactoryRegistration(_factory);
        var company = _repository.AddCompany("Test")!;

        // Act
        var employee = _repository.AddEmployee("Петров", company.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("Петров", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployee_WhenCompanyIsMissing_ReturnsNullForBothOverloads()
    {
        // Arrange
        _repository.FactoryRegistration(_factory);
        var missing = new Company("Отсутствующая", 999);

        // Act
        var byCompany = _repository.AddEmployee("Иван", missing);
        var byId = _repository.AddEmployee("Иван", missing.Id);

        // Assert
        Assert.Null(byCompany);
        Assert.Null(byId);
        Assert.Empty(_context.Companies);
        Assert.Empty(missing.Employees);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public void AddEmployee_WithInvalidName_ReturnsNullForBothOverloads(string? name)
    {
        // Arrange
        _repository.FactoryRegistration(_factory);
        var company = _repository.AddCompany("Test")!;

        // Act
        var byCompany = _repository.AddEmployee(name!, company);
        var byId = _repository.AddEmployee(name!, company.Id);

        // Assert
        Assert.Null(byCompany);
        Assert.Null(byId);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_TwoEmployeesInOneCompany_AssignsIdsOneAndTwo()
    {
        // Arrange
        _repository.FactoryRegistration(_factory);
        var company = _repository.AddCompany("Test")!;

        // Act
        var first = _repository.AddEmployee("Иван", company);
        var second = _repository.AddEmployee("Анна", company);

        // Assert
        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }

    [Fact]
    public void GetEmployees_ByCompany_ReturnsOnlyItsEmployees()
    {
        // Arrange
        var company = _factory.CreateCompany("Первая");
        var other = _factory.CreateCompany("Вторая");
        var first = _factory.CreateEmployee("Иван", company);
        var second = _factory.CreateEmployee("Анна", company);
        _factory.CreateEmployee("Пётр", other);

        // Act
        var employees = _repository.GetEmployees(company);

        // Assert
        Assert.Collection(employees,
            employee => Assert.Same(first, employee),
            employee => Assert.Same(second, employee));
    }

    [Fact]
    public void GetEmployees_WithNullCompany_ReturnsEmptyCollection()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        _factory.CreateEmployee("Иван", company);

        // Act
        var employees = _repository.GetEmployees(null!);

        // Assert
        Assert.Empty(employees);
    }

    [Fact]
    public void GetEmployee_ByEmployeeAndCompanyIds_ReturnsSameEmployee()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        var employee = _factory.CreateEmployee("Иван", company)!;

        // Act
        var found = _repository.GetEmployee(employee.Id, company.Id);

        // Assert
        Assert.Same(employee, found);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    [InlineData(999, 1)]
    [InlineData(1, 999)]
    public void GetEmployee_ByInvalidOrUnknownIds_ReturnsNull(int employeeId, int companyId)
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        _factory.CreateEmployee("Иван", company);

        // Act
        var found = _repository.GetEmployee(employeeId, companyId);

        // Assert
        Assert.Null(found);
    }

    [Fact]
    public void UpdateEmployee_ExistingEmployee_ChangesNameAndPreservesIdentity()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        var employee = _factory.CreateEmployee("Старое имя", company)!;
        var id = employee.Id;
        var changes = new Employee("Новое имя", id, company.Id);

        // Act
        var updated = _repository.UpdateEmployee(changes, company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal(id, updated.Id);
        Assert.Equal("Новое имя", updated.Name);
        Assert.Equal(company.Id, updated.CompanyId);
        Assert.Same(company, updated.Company);
        Assert.Same(updated, _repository.GetEmployee(id, company.Id));
    }

    [Fact]
    public void RemoveEmployee_ExistingEmployee_RemovesItFromCompany()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        var employee = _factory.CreateEmployee("Иван", company)!;
        var colleague = _factory.CreateEmployee("Анна", company);

        // Act
        _repository.RemoveEmployee(employee, company);

        // Assert
        Assert.Same(colleague, Assert.Single(company.Employees));
        Assert.Null(_repository.GetEmployee(employee.Id, company.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public void EmployeeConstructors_WithInvalidName_ThrowArgumentException(string? name)
    {
        // Arrange
        var company = new Company("Test", 1);

        // Act
        var byIdError = Record.Exception(() => new Employee(name!, 1, company.Id));
        var byCompanyError = Record.Exception(() => new Employee(name!, 1, company));

        // Assert
        Assert.IsType<ArgumentException>(byIdError);
        Assert.IsType<ArgumentException>(byCompanyError);
    }

    [Fact]
    public void AddEmployees_WithReplacement_ReplacesEmployeesAndLinksThemToCompany()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        var original = _factory.CreateEmployee("Иван", company)!;
        var first = new Employee("Анна", 5, company.Id);
        var second = new Employee("Пётр", 10, company.Id);

        // Act
        var count = _repository.AddEmployees([first, second], company);

        // Assert
        Assert.Equal(2, count);
        Assert.Null(_repository.GetEmployee(original.Id, company.Id));
        Assert.Equal(new[] { first, second }, company.Employees.ToArray());
        Assert.All(company.Employees, employee =>
        {
            Assert.Same(company, employee.Company);
            Assert.Equal(company.Id, employee.CompanyId);
        });
    }

    [Fact]
    public void AddEmployees_WithEmptyList_ClearsCompanyEmployees()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        _factory.CreateEmployee("Иван", company);

        // Act
        var count = _repository.AddEmployees([], company);

        // Assert
        Assert.Equal(0, count);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployees_WithNullArguments_ThrowsWithoutClearingCompanyEmployees()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        var employee = _factory.CreateEmployee("Иван", company);

        // Act
        var nullListError = Record.Exception(() => _repository.AddEmployees(null!, company));
        var nullCompanyError = Record.Exception(() => _repository.AddEmployees([], null!));

        // Assert
        Assert.IsType<ArgumentNullException>(nullListError);
        Assert.IsType<ArgumentNullException>(nullCompanyError);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}
