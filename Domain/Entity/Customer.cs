using System;

namespace Domain.Entity;

public class Customer : Entities
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public override string DisplayInfo()
    {
        return $"ID: {id}, Name: {Name}, Email: {Email}, Phone: {Phone}";
    }
    
}
