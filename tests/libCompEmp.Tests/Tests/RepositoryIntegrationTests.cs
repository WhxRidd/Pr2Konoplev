using Xunit;

namespace libCompEmp.Tests;

public sealed class RepositoryIntegrationTests
{
    [Fact]
    public void RegisteredFactory_SharedContext_StoresAndFindsEmployeesWithinTheirCompanies()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repository = new Repository(context);
        using var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        // Act
        var firstCompany = repository.AddCompany("Первая")!;
        var secondCompany = repository.AddCompany("Вторая")!;
        var firstEmployee = repository.AddEmployee("Иван", firstCompany)!;
        var colleague = repository.AddEmployee("Анна", firstCompany.Id)!;
        var secondEmployee = repository.AddEmployee("Пётр", secondCompany.Id)!;

        // Assert
        Assert.Collection(context.Companies,
            company => Assert.Same(firstCompany, company),
            company => Assert.Same(secondCompany, company));
        Assert.Same(firstCompany, repository.GetCompany(firstCompany.Id));
        Assert.Same(secondCompany, repository.GetCompany(secondCompany.Id));
        Assert.Equal(1, firstEmployee.Id);
        Assert.Equal(2, colleague.Id);
        Assert.Equal(1, secondEmployee.Id);
        Assert.Same(firstCompany, firstEmployee.Company);
        Assert.Same(firstCompany, colleague.Company);
        Assert.Same(secondCompany, secondEmployee.Company);
        Assert.Equal(firstCompany.Id, firstEmployee.CompanyId);
        Assert.Equal(firstCompany.Id, colleague.CompanyId);
        Assert.Equal(secondCompany.Id, secondEmployee.CompanyId);
        Assert.Same(firstEmployee, repository.GetEmployee(firstEmployee.Id, firstCompany.Id));
        Assert.Same(colleague, repository.GetEmployee(colleague.Id, firstCompany.Id));
        Assert.Same(secondEmployee, repository.GetEmployee(secondEmployee.Id, secondCompany.Id));
        Assert.Collection(repository.GetEmployees(firstCompany),
            employee => Assert.Same(firstEmployee, employee),
            employee => Assert.Same(colleague, employee));
        Assert.Same(secondEmployee, Assert.Single(repository.GetEmployees(secondCompany)));
    }

    [Fact]
    public void RemoveCompany_WithSeveralEmployees_RemovesLinksAndPreservesOtherCompanies()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repository = new Repository(context);
        using var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        var company = repository.AddCompany("Удаляемая")!;
        var firstEmployee = repository.AddEmployee("Иван", company)!;
        var secondEmployee = repository.AddEmployee("Анна", company)!;
        var otherCompany = repository.AddCompany("Остающаяся")!;
        var otherEmployee = repository.AddEmployee("Пётр", otherCompany)!;

        // Act
        repository.RemoveCompany(company);

        // Assert
        Assert.Same(otherCompany, Assert.Single(context.Companies));
        Assert.Null(repository.GetCompany(company.Id));
        Assert.Empty(company.Employees);
        Assert.Null(repository.GetEmployee(firstEmployee.Id, company.Id));
        Assert.Null(repository.GetEmployee(secondEmployee.Id, company.Id));
        Assert.Null(firstEmployee.Company);
        Assert.Null(secondEmployee.Company);
        Assert.Same(otherCompany, otherEmployee.Company);
        Assert.Same(otherEmployee, repository.GetEmployee(otherEmployee.Id, otherCompany.Id));
    }

    [Fact]
    public void DisposedFactory_CreateOperationsThrowAndLeaveContextUnchanged()
    {
        // Arrange
        using var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        var company = factory.CreateCompany("Test");
        factory.Dispose();

        // Act
        var companyError = Record.Exception(() => factory.CreateCompany("Новая"));
        var employeeByCompanyError = Record.Exception(() => factory.CreateEmployee("Иван", company));
        var employeeByIdError = Record.Exception(() => factory.CreateEmployee("Иван", company.Id));

        // Assert
        Assert.IsType<ObjectDisposedException>(companyError);
        Assert.IsType<ObjectDisposedException>(employeeByCompanyError);
        Assert.IsType<ObjectDisposedException>(employeeByIdError);
        Assert.Same(company, Assert.Single(context.Companies));
        Assert.Empty(company.Employees);
    }
}
