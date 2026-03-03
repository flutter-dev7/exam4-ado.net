using System;
using Domain.DTOs;

namespace Infrastructure.Interfaces;

public interface IStatisticService
{
    Task<List<GetOrdersDTO>> GetOrdersAsync();
    Task<decimal> SumAllOrdersAsync();
    Task<List<CustomerWithOrdersCountDTO>> GetCustomerWithOrdersCountAsync();
    Task<List<CustomerWithOrdersSumDTO>> GetCustomerWithOrdersSumAsync();
}
