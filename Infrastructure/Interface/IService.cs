using System;
using Domain.Entity;

namespace Infrastructure.Interface;

public interface IService<T>
{
    public abstract void Add(T something);
    public abstract List<T> Get();
    public abstract void Update(T something);
    public abstract void Delete(int smthId);
   
}
