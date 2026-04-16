using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class DanhMuc
{
    public int Id { get; set; }

    public string? TenDanhMuc { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
