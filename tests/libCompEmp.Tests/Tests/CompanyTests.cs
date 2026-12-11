using Xunit;

namespace libCompEmp.Tests;

public sealed class CompanyTests : IDisposable
{
    private readonly ApplicationContext _context = new();
    private readonly Repository _repository;
    private readonly CEFactory _factory;

    public CompanyTests()
    {
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
    }

    [Fact]
    public void AddCompany_WithoutRegisteredFactory_ReturnsNull()
    {
        // Arrange: фабрика пока не зарегистрирована.

        // Act
        var result = _repository.AddCompany("Test");

        // Assert
        Assert.Null(result);
        Assert.Empty(_context.Companies);
    }

    [Fact]
    public void AddCompany_WithRegisteredFactory_AddsFirstCompanyToContext()
    {
        // Arrange
        _repository.FactoryRegistration(_factory);

        // Act
        var company = _repository.AddCompany("Test");

        // Assert
        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Equal("Test", company.Name);
        Assert.Same(company, Assert.Single(_context.Companies));
    }

    [Fact]
    public void CreateCompany_ThreeCompanies_AssignsSequentialIds()
    {
        // Arrange
        var companyNames = new[] { "Первая", "Вторая", "Третья" };

        // Act
        var companies = companyNames.Select(_factory.CreateCompany).ToArray();

        // Assert
        Assert.Equal(new[] { 1, 2, 3 }, companies.Select(company => company.Id));
        Assert.Equal(companies, _context.Companies.ToArray());
    }

    [Fact]
    public void GetCompanies_WhenContextHasCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var first = _factory.CreateCompany("Первая");
        var second = _factory.CreateCompany("Вторая");

        // Act
        var companies = _repository.GetCompanies();

        // Assert
        Assert.Collection(companies,
            company => Assert.Same(first, company),
            company => Assert.Same(second, company));
    }

    [Fact]
    public void GetCompany_ByExistingId_ReturnsSameCompany()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");

        // Act
        var found = _repository.GetCompany(company.Id);

        // Assert
        Assert.Same(company, found);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public void GetCompany_ByInvalidOrUnknownId_ReturnsNull(int id)
    {
        // Arrange
        _factory.CreateCompany("Test");

        // Act
        var found = _repository.GetCompany(id);

        // Assert
        Assert.Null(found);
    }

    [Fact]
    public void UpdateCompany_ExistingCompany_ChangesNameAndPreservesId()
    {
        // Arrange
        var company = _factory.CreateCompany("Старое название");
        var id = company.Id;
        var employee = _factory.CreateEmployee("Иван", company);
        var changes = new Company("Новое название", id);

        // Act
        var updated = _repository.UpdateCompany(changes);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal(id, updated.Id);
        Assert.Equal("Новое название", updated.Name);
        Assert.Same(updated, _repository.GetCompany(id));
        Assert.Same(employee, Assert.Single(updated.Employees));
    }

    [Fact]
    public void RemoveCompany_WithEmployee_RemovesCompanyAndDetachesEmployee()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");
        var employee = _factory.CreateEmployee("Иван", company);
        Assert.NotNull(employee);

        // Act
        _repository.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, _context.Companies);
        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(_repository.GetCompany(company.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public void CompanyConstructor_WithInvalidName_ThrowsArgumentException(string? name)
    {
        // Arrange
        const int id = 1;

        // Act
        var error = Record.Exception(() => new Company(name!, id));

        // Assert
        Assert.IsType<ArgumentException>(error);
    }

    [Fact]
    public void AddCompanies_WithReplacement_ReplacesCollectionAndCountsCompanies()
    {
        // Arrange
        var original = _factory.CreateCompany("Старая");
        var first = new Company("Первая", 5);
        var second = new Company("Вторая", 10);

        // Act
        var count = _repository.AddCompanies([first, second]);

        // Assert
        Assert.Equal(2, count);
        Assert.Null(_repository.GetCompany(original.Id));
        Assert.Equal(new[] { first, second }, _context.Companies.ToArray());
    }

    [Fact]
    public void AddCompanies_WithEmptyList_ClearsContext()
    {
        // Arrange
        _factory.CreateCompany("Test");

        // Act
        var count = _repository.AddCompanies([]);

        // Assert
        Assert.Equal(0, count);
        Assert.Empty(_context.Companies);
    }

    [Fact]
    public void AddCompanies_WithNullList_ThrowsWithoutClearingContext()
    {
        // Arrange
        var company = _factory.CreateCompany("Test");

        // Act
        var error = Record.Exception(() => _repository.AddCompanies(null!));

        // Assert
        Assert.IsType<ArgumentNullException>(error);
        Assert.Same(company, Assert.Single(_context.Companies));
    }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}
