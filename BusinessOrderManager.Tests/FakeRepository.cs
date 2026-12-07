using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessOrderManager.Interfaces;

namespace BusinessOrderManager.Tests
{
    public class FakeRepository<T> : IRepository<T> where T : IIdentifiable
    {
        private readonly List<T> _items = new List<T>();

        public int AddCallCount { get; private set; }

        public int RemoveCallCount { get; private set; }

        public int Count
        {
            get { return _items.Count; }
        }

        public void Add(T item)
        {
            AddCallCount++;
            _items.Add(item);
        }

        public T GetById(int id)
        {
            return _items.Find(item => item.Id == id);
        }

        public List<T> GetAll()
        {
            return new List<T>(_items);
        }

        public bool Remove(T item)
        {
            RemoveCallCount++;
            return _items.Remove(item);
        }
    }
}
