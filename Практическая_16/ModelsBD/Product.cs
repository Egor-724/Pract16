using System;
using System.Collections.Generic;

namespace Практическая_16.ModelsBD;

public partial class Product
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal Price { get; set; }

    public DateTime DateOfReceipt { get; set; }

    public string BatchNumber { get; set; } = null!;

    public string? BatchSize { get; set; }

    public string BuyerCompanyName { get; set; } = null!;

    public string? SizeOfTheBatchSold { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime? DateOfSale { get; set; }
}
