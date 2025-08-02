using System;
using Domain.Entity;
using Infrastructure.Interface;


namespace Infrastructure.Services;

public class OrderService : IService<Order>
{
    List<Order> _orders = [];

    public void Add(Order order)
    {

        _orders.Add(order);
    }
    public List<Order> Get()
    {
        return _orders;
    }
    public void Update(Order order)
    {
        var updatingOrder = _orders.Find(o => o.id == order.id);
        updatingOrder!.id = order.id;
        updatingOrder.CustomerId = order.CustomerId;
        updatingOrder.ProductId = order.ProductId;
        updatingOrder.OrderDate = order.OrderDate;
        updatingOrder.TotalAmount = order.TotalAmount;
        updatingOrder.Status = order.Status;


    }
    public void Delete(int orderId)
    {
        var findById = _orders.Find(o => o.id == orderId);
        _orders.Remove(findById!);
    }
    
}
