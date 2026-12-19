using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class DeliveryPoint
{
    public int Id { get; set; }

    public string? Адрес { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
