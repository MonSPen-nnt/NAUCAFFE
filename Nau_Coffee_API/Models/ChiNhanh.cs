using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class ChiNhanh
{
    public int Id { get; set; }

    public string? TenChiNhanh { get; set; }

    public string? DiaChi { get; set; }

    public double? KinhDo { get; set; }

    public double? ViDo { get; set; }
}
