using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class GioHangTopping
{
    public int Id { get; set; }

    public int GioHangId { get; set; }

    public int ToppingId { get; set; }

    public virtual GioHang GioHang { get; set; }

    public virtual Topping Topping { get; set; }
}
