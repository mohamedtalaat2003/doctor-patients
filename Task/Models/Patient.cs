using System;
using System.Collections.Generic;

namespace Task.Models;

public partial class Patient
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? Description { get; set; }

    public string? ImagesUrl { get; set; }

    public int DoctorId { get; set; }

    public string? Address { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;
}
