using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Unit { get; set; }

    public double? Price { get; set; }

    public int? SupplierId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public int? Discount { get; set; }

    public string? Size { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual Supplier? Supplier { get; set; }
}
