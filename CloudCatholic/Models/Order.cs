using System;
using System.Collections.Generic;

namespace CloudCatholic.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int PaymentId { get; set; }

    public int UserId { get; set; }

    public int AddressId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public string OrderStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
