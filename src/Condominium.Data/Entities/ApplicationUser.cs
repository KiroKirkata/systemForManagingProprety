using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Condominium.Data;

public class ApplicationUser : IdentityUser
{
    [MaxLength(150)] public string DisplayName { get; set; } = "";
}
