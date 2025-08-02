using System;
using Domain.Enums;

namespace Domain.Entity;

public class Order:Entities
{
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }

    public override string DisplayInfo()
    {
        return $"ID: {id}, Customer ID: {CustomerId}, Product ID: {ProductId}, Date: {OrderDate}, Total: {TotalAmount}, Status: {Status}";
    }
}
