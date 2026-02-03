using System;
using Microsoft.AspNetCore.Identity;

namespace dv_apicommerce.Models;

public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
}
