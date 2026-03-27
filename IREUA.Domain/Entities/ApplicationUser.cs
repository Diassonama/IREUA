using Microsoft.AspNetCore.Identity;

namespace IREUA.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string NomeCompleto { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
