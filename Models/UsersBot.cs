using System;
using System.Collections.Generic;

namespace Pacho.Models;

public partial class UsersBot
{
    public int IdUserbot { get; set; }

    public string TelegramId { get; set; } = null!;

    public string? Phone { get; set; }

    public int? TotalDiagnoses { get; set; }
}
