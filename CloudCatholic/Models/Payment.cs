using System;
using System.Collections.Generic;

namespace CloudCatholic.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public decimal PaymentAmount { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public string PaymentMethod { get; set; } = null!;

    public string Last4Digits { get; set; } = null!;

    public DateTime PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
