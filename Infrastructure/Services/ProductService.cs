using System;
using Domain.Entity;
using Infrastructure.Interface;


namespace Infrastructure.Services;

public class ProductService : IService<Product>
{
    List<Product> _products = [];

    public void Add(Product product)
    {
        _products.Add(product);
    }
    public List<Product> Get()
    {
        return _products;
    }
    public void Update(Product product)
    {
        var updatingProduct = _products.Find(o => o.id == product.id);
        updatingProduct!.id = product.id;
        updatingProduct.Name = product.Name;
        updatingProduct.Price = product.Price;
        updatingProduct.Quantity = product.Quantity;
    }
    public void Delete(int productId)
    {
        var findById = _products.Find(o => o.id == productId);
        _products.Remove(findById!);
    }
    
}
