using System;
using System.Collections.Generic;

namespace Lab8Chavez.Models;

public partial class orderdetail
{
    public int orderdetailid { get; set; }

    public int orderid { get; set; }

    public int productid { get; set; }

    public int quantity { get; set; }

    public virtual order order { get; set; } = null!;

    public virtual product product { get; set; } = null!;
}
