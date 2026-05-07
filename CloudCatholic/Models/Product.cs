using System;
using System.Collections.Generic;

namespace CloudCatholic.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int CategoryId { get; set; }

    public string ProductName { get; set; } = null!;

    public string IssueNumber { get; set; } = null!;

    public string? Description { get; set; }

    public string? CoverImage { get; set; }

    public bool IsActive { get; set; }

    public decimal DigitalPrice { get; set; }

    public int StockQuanity { get; set; }

    public DateOnly? CreatedAt { get; set; }
}
