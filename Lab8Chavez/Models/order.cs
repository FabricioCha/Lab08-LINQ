using System;
using System.Collections.Generic;

namespace Lab8Chavez.Models;

public partial class order
{
    public int orderid { get; set; }

    public int clientid { get; set; }

    public DateTime orderdate { get; set; }

    public virtual client client { get; set; } = null!;

    public virtual ICollection<orderdetail> orderdetails { get; set; } = new List<orderdetail>();
}
