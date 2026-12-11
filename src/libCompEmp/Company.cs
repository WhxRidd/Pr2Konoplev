namespace libCompEmp;

public class Company
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        EntityValidation.RequireName(name, nameof(name));
        Name = name;
        Id = id;
        Employees = new List<Employee>();
    }
}
