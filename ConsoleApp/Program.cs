


using Infrastructure.Services;
using Domain.Entity;
using Domain.Enums;

ProductService productService = new ProductService();
CustomerService customerService = new CustomerService();
OrderService orderService = new OrderService();
var product1 = new Product()
{
    id = 1,
    Name = "Laptop",
    Price = 999.99m,
    Quantity = 10
};
var product2 = new Product()
{
    id = 2,
    Name = "Phone",
    Price = 499.99m,
    Quantity = 20,
};
productService.Add(product1);
productService.Add(product2);
var customer1 = new Customer()
{
    id = 1,
    Name = "john doe",
    Email = "john@example.com",
    Phone = "1234567890"
};
var customer2 = new Customer()
{
    id = 2,
    Name = "jane smith",
    Email = "jane@example.com",
    Phone = "0987654321",
};
customerService.Add(customer1);
customerService.Add(customer2);

var order1 = new Order()
{
    id = 1,
    CustomerId = 1,
    ProductId = 1,
    OrderDate = DateTime.Now,
    TotalAmount = 999.99m,
    Status = OrderStatus.New,

};
Console.WriteLine("Products:");
var listProduct = productService.Get();
foreach (var prod in listProduct)
{
    Console.WriteLine(prod.DisplayInfo());
}
Console.WriteLine("Customers:");

var listCustomer = customerService.Get();
foreach (var cust in listCustomer)
{
    Console.WriteLine(cust.DisplayInfo());
}
Console.WriteLine("Orders:");
var listOrder = orderService.Get();
foreach (var ord in listOrder)
{
    Console.WriteLine(ord.DisplayInfo());
}

