using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class BanTin
{
    public int Id { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? HinhAnh { get; set; }
}
