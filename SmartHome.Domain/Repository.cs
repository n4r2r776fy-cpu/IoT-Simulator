using System.Collections.Generic;

namespace SmartHome.Domain
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            if (item == null) throw new System.ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public bool Remove(T item)
        {
            if (item == null) return false;
            return _items.Remove(item);
        }

        public IEnumerable<T> GetAll() => _items.AsReadOnly();
    }
}
