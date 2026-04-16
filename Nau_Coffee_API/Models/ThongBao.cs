using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class ThongBao
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public string? NoiDung { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual NguoiDung? NguoiDung { get; set; }
}
