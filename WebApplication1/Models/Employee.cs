namespace EmployeeApi.Models
{
    public class Employee
    {
        public Guid Id { get; init; }
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; private set; } = true;
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public void Deactivate()
        {
            IsActive = false; UpdatedAt = DateTime.UtcNow;
        }

        public void Activate(string newFirstName, string newLastName)
        {
            FirstName = newFirstName;
            LastName = newLastName;
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

    }
}
