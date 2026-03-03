using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Services;

CustomerService customerService = new CustomerService();
OrderService orderService = new OrderService();
StatisticService statisticService = new StatisticService();

while (true)
{
    System.Console.WriteLine();
    System.Console.WriteLine("==== MENU ====");
    System.Console.WriteLine("1. Customer Menu");
    System.Console.WriteLine("2. Order Menu");
    System.Console.WriteLine("3. Statistic Menu");
    System.Console.WriteLine("0. Exit");
    System.Console.WriteLine();

    Console.Write("Enter number: ");
    string choice = Console.ReadLine()!;

    switch (choice)
    {
        case "1":
            await CustomerMenu();
            break;
        case "2":
            await OrderMenu();
            break;
        case "3":
            await StatisticMenu();
            break;
        case "0":
            return;
        default:
            break;
    }
}

async Task CustomerMenu()
{
    while (true)
    {
        System.Console.WriteLine();
        System.Console.WriteLine("==== CUSTOMER MENU ====");
        System.Console.WriteLine("1. Get All Customers");
        System.Console.WriteLine("2. Get Customer By Id");
        System.Console.WriteLine("3. Add Customer");
        System.Console.WriteLine("4. Update Customer");
        System.Console.WriteLine("5. Delete Customer");
        System.Console.WriteLine("0. Exit");
        System.Console.WriteLine();

        Console.Write("Enter number: ");
        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                await GetAllCustomers();
                break;
            case "2":
                await GetCustomerById();
                break;
            case "3":
                await AddCustomer();
                break;
            case "4":
                await UpdateCustomer();
                break;
            case "5":
                await DeleteCustomer();
                break;
            case "0":
                return;
            default:
                break;
        }
    }

    async Task GetAllCustomers()
    {
        List<Customer> customers = await customerService.GetAllCustomersAsync();
        foreach (var item in customers)
        {
            System.Console.WriteLine($"Id: {item.Id}, FullName: {item.FullName}");
        }
    }

    async Task GetCustomerById()
    {
        Console.Write("Enter id for get customer: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var customer = await customerService.GetCustomerByIdAsync(id);

        System.Console.WriteLine($"Id: {customer!.Id}, FullName: {customer.FullName}");
    }

    async Task AddCustomer()
    {
        Console.Write("Enter FullName: ");
        string fullname = Console.ReadLine()!;

        Customer customer = new Customer()
        {
            FullName = fullname
        };

        await customerService.AddCustomerAsync(customer);
    }

    async Task UpdateCustomer()
    {
        Console.Write("Enter Id for update customer: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter FullName: ");
        string fullname = Console.ReadLine()!;

        Customer customer = new Customer()
        {
            Id = id,
            FullName = fullname
        };

        await customerService.UpdateCustomerAsync(customer);
    }

    async Task DeleteCustomer()
    {
        Console.Write("Enter Id for delete customer: ");
        int id = Convert.ToInt32(Console.ReadLine());

        await customerService.DeleteCustomerAsync(id);
    }
}

async Task OrderMenu()
{
    while (true)
    {
        System.Console.WriteLine();
        System.Console.WriteLine("==== ORDER MENU ====");
        System.Console.WriteLine("1. Get All Orders");
        System.Console.WriteLine("2. Get Order By Id");
        System.Console.WriteLine("3. Add Order");
        System.Console.WriteLine("4. Update Order");
        System.Console.WriteLine("5. Delete Order");
        System.Console.WriteLine("0. Exit");
        System.Console.WriteLine();

        Console.Write("Enter number: ");
        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                await GetAllOrders();
                break;
            case "2":
                await GetOrderById();
                break;
            case "3":
                await AddOrder();
                break;
            case "4":
                await UpdateOrder();
                break;
            case "5":
                await DeleteOrder();
                break;
            case "0":
                return;
            default:
                break;
        }
    }

    async Task GetAllOrders()
    {
        List<Order> orders = await orderService.GetAllOrdersAsync();
        foreach (var item in orders)
        {
            System.Console.WriteLine($"Id: {item.Id}, CustomerId: {item.CustomerId}, Amount: {item.Amount}, CreatedAt: {item.CreatedAt}");
        }
    }

    async Task GetOrderById()
    {
        Console.Write("Enter Id for get order: ");
        int id = Convert.ToInt32(Console.ReadLine());

        var order = await orderService.GetOrderByIdAsync(id);

        System.Console.WriteLine($"Id: {order!.Id}, CustomerId: {order.CustomerId}, Amount: {order.Amount}, CreatedAt: {order.CreatedAt}");
    }

    async Task AddOrder()
    {
        Console.Write("Enter Customer Id: ");
        int customerId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Amount: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        Order order = new Order()
        {
            CustomerId = customerId,
            Amount = amount,
            CreatedAt = DateTime.Now
        };

        await orderService.AddOrderAsync(order);
    }

    async Task UpdateOrder()
    {
        Console.Write("Enter Order Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Customer Id: ");
        int customerId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Amount: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        Order order = new Order()
        {
            Id = id,
            CustomerId = customerId,
            Amount = amount,
            CreatedAt = DateTime.Now
        };

        await orderService.UpdateOrderAsync(order);
    }

    async Task DeleteOrder()
    {
        Console.Write("Enter Id for delete order: ");
        int id = Convert.ToInt32(Console.ReadLine());

        await orderService.DeleteOrderAsync(id);
    }
}

async Task StatisticMenu()
{
    while (true)
    {
        System.Console.WriteLine();
        System.Console.WriteLine("==== STATISTIC MENU ====");
        System.Console.WriteLine("1. Get Orders");
        System.Console.WriteLine("2. Get Sum All Orders");
        System.Console.WriteLine("3. Get Customer With Orders Count");
        System.Console.WriteLine("4. Get Customer With Orders Sum");
        System.Console.WriteLine("0. Exit");
        System.Console.WriteLine();

        Console.Write("Enter number: ");
        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                await GetOrders();
                break;
            case "2":
                await GetSumAllOrders();
                break;
            case "3":
                await GetCustomerWithOrdersCount();
                break;
            case "4":
                await GetCustomerWithOrdersSum();
                break;
            case "0":
                return;
            default:
                break;
        }
    }

    async Task GetOrders()
    {
        List<GetOrdersDTO> orders = await statisticService.GetOrdersAsync();
        foreach (var item in orders)
        {
            System.Console.WriteLine($"Order Id: {item.OrderId}, CustomerName: {item.CustomerName}, Amount: {item.Amount}, CreatedAt: {item.CreatedAt}");
        }
    }

    async Task GetSumAllOrders()
    {
        decimal amount = await statisticService.SumAllOrdersAsync();
        System.Console.WriteLine($"Sum: {amount}");
    }

    async Task GetCustomerWithOrdersCount()
    {
        List<CustomerWithOrdersCountDTO> customers = await statisticService.GetCustomerWithOrdersCountAsync();
        foreach (var item in customers)
        {
            System.Console.WriteLine($"CustomerName: {item.CustomerName}, OrdersCount: {item.OrdersCount}");
        }
    }

    async Task GetCustomerWithOrdersSum()
    {
        List<CustomerWithOrdersSumDTO> customers = await statisticService.GetCustomerWithOrdersSumAsync();
        foreach (var item in customers)
        {
            System.Console.WriteLine($"CusomerName: {item.CustomerName}, OrdersSum: {item.OrdersSum}");
        }
    }
}