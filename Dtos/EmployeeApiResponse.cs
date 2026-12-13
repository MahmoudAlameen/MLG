namespace WebApplication1.Dtos;

public sealed class EmployeeApiResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Hiredate { get; set; }
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
}
