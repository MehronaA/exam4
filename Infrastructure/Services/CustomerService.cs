using System;
using Domain.Entity;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class CustomerService : IService<Customer>
{
    List<Customer> _cusomer = [];
    public void Add(Customer customer)
    {
        UtilityService.FormatCustomerName(customer.Name);
        var check = UtilityService.ValidateEmail(customer.Email);
        if (check == true) _cusomer.Add(customer); 
        
    }
    public List<Customer> Get()
    {
        return _cusomer;
    }
    public void Update(Customer customer)
    {
        var updatingCustomer = _cusomer.Find(c => c.id == customer.id);
        updatingCustomer!.id = customer.id;
        updatingCustomer.Name = customer.Name;
        updatingCustomer.Email = customer.Email;
        updatingCustomer.Phone = customer.Phone;
    }
    public void Delete(int cusomerId)
    {
        var findByID = _cusomer.Find(c => c.id == cusomerId);
        _cusomer.Remove(findByID!);
    }
}
