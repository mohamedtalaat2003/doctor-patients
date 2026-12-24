using System;
using System.Collections.Generic;

namespace Task.Models;

public partial class RefreshToken
{
    public Guid Id { get; set; }

    public string? TokenHash { get; set; }

    public DateTime? CreatedtUtc { get; set; }

    public DateTime? ExpiresAtUtc { get; set; }

    public DateTime? RevocedAtUtc { get; set; }

    public int UserId { get; set; }

    public Guid? ReplacedByTokenId { get; set; }

    public virtual Doctor User { get; set; } = null!;
}
