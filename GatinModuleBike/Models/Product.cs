using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client.Extensions.Msal;
using System.Linq;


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

    //public double? TotalStock => Price * Discount / 100;

    [NotMapped]
    public int TotalStock => ProductSizes?.Sum(s => s.Count ?? 0) ?? 0;

    public double CurrentDiscount
    {
        get
        {
            if (Discount == null)
                return 0;

            return Discount ?? 0;
        }
    }
    public bool IsBigDiscount => CurrentDiscount > 15;
    public bool IsNull => TotalStock <= 0;
    public string PhotoPath => string.IsNullOrWhiteSpace(Photo)
    ? "/Pictures/picture.png"
    : $"/Pictures/{Photo}";


    public bool HasDiscount => CurrentDiscount > 0;

    public double FinalPrice
    {
        get
        {
            double basePrice = Price ?? 0;
            if (CurrentDiscount > 0)
            {
                return basePrice * (1 - CurrentDiscount / 100.0);
            }
            return basePrice;
        }
    }
}

