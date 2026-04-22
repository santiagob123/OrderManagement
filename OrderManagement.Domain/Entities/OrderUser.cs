using Microsoft.AspNetCore.Identity;

namespace OrderManagement.Domain.Entities;

public class OrderUser : IdentityUser<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
