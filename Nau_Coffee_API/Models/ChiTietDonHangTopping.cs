using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class ChiTietDonHangTopping
{
    public int Id { get; set; }

    public int? ChiTietDonHangId { get; set; }

    public int? ToppingId { get; set; }

    public virtual ChiTietDonHang? ChiTietDonHang { get; set; }

    public virtual Topping? Topping { get; set; }
}
