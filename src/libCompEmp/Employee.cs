namespace libCompEmp;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        EntityValidation.RequireName(name, nameof(name));
        Name = name;
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
        : this(name, id, (company ?? throw new ArgumentNullException(nameof(company))).Id)
    {
        Company = company;
    }
}
