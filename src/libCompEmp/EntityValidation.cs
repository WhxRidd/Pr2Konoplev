namespace libCompEmp;

internal static class EntityValidation
{
    internal static void RequireName(string? name, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым или состоять только из пробелов.", parameterName);
        }
    }
}
