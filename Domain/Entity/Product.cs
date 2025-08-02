using System;

namespace Domain.Entity;

public class Product : Entities
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public override string DisplayInfo()
    {
        return $"ID: {id}, Name: {Name}, Price: {Price}, Quantity: {Quantity}";
    }

}
