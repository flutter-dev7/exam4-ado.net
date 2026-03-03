using System;

namespace Domain.DTOs;

public class CustomerWithOrdersCountDTO
{
    public string CustomerName { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
}
