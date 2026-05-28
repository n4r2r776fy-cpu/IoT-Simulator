using System.Collections.Generic;

namespace SmartHome.Domain
{
    public interface IRepository<T> where T : class
    {
        void Add(T item);
        bool Remove(T item);
        IEnumerable<T> GetAll();
    }
}
