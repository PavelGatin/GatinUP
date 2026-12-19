using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int? DeliveryPointId { get; set; }

    public int? UserId { get; set; }

    public double? PickupCode { get; set; }

    public int? StatusId { get; set; }

    public virtual DeliveryPoint? DeliveryPoint { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual StatusOrder? Status { get; set; }

    public virtual User? User { get; set; }
}
