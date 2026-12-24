using System;
using System.Collections.Generic;

namespace Task.Models;

public partial class RefreshToken
{
    public Guid Id { get; set; }

    public string? TokenHash { get; set; }

    public DateOnly? CreatedtUtc { get; set; }

    public DateOnly? ExpiresAtUtc { get; set; }

    public DateOnly? RevocedAtUtc { get; set; }

    public string? UserId { get; set; }

    public Guid? ReplacedByTokenId { get; set; }
}
