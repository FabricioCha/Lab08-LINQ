using System;
using System.Collections.Generic;

namespace Lab8Chavez.Models;

public partial class product
{
    public int productid { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public decimal price { get; set; }

    public virtual ICollection<orderdetail> orderdetails { get; set; } = new List<orderdetail>();
}
