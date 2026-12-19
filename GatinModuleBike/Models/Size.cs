using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Size
{
    public int Id { get; set; }

    public int Size1 { get; set; }

    public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
}
