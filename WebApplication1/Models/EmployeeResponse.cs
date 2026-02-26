namespace EmployeeApi.Models
{
    public record EmployeeResponse(Guid Id, string FirstName, string LastName, string Email,DateTime CreatedAt, DateTime UpdatedAt);
}