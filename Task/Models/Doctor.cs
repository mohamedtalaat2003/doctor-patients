using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Task.Models;

public partial class Doctor : IdentityUser<int>
{
    public string Name { get; set; } = null!;

    public DateOnly? CreatedAt { get; set; }

    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
