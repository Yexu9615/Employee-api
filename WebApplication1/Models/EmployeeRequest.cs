using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Models
{
    public record EmployeeRequest(
        string FirstName, 
        string LastName,
        [Required]
        [EmailAddress(ErrorMessage = "Email Address has wrong format")]
        string Email);

}
