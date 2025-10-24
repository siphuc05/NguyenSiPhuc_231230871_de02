using System;
using System.Collections.Generic;

namespace NSP_231230871_de02.Models;

public partial class NspCatalog
{
    public int NspId { get; set; }

    public string? NspCateName { get; set; }

    public double? NspCatePrice { get; set; }

    public int? NspCateQty { get; set; }

    public string? NspPicture { get; set; }

    public bool NspCateActive { get; set; }
    public double? NspCateTotal
    {
        get
        {
            if (NspCatePrice.HasValue && NspCateQty.HasValue)
                return NspCatePrice.Value * NspCateQty.Value;
            return null;
        }
    }
}
