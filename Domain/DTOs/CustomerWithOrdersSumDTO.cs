using System;

namespace Domain.DTOs;

public class CustomerWithOrdersSumDTO
{
    public string CustomerName { get; set; } = string.Empty;
    public int OrdersSum { get; set; }
}
