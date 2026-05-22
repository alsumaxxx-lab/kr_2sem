using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp52.Program;

namespace ConsoleApp52
{
    public delegate void QuestEventHandler<T>(T item);
    public class Repository<T>
    {
        private List<T> _items = new List<T>();

        public event QuestEventHandler<T> OnItemAdded;
        public event QuestEventHandler<T> OnItemSelected;

        public void AddItem(T item)
        {
            _items.Add(item);
            OnItemAdded?.Invoke(item);
        }

        public IEnumerable<T> GetAllItems()
        {
            foreach (T item in _items)
            {
                OnItemSelected?.Invoke(item);
                yield return item;
            }
        }

        public IEnumerable<T> Filter(IFilter<T> filter)
        {
            foreach (T item in _items)
            {
                if (filter.IsMatch(item))
                {
                    OnItemSelected?.Invoke(item);
                    yield return item;
                }
            }
        }

        public int Count
        {
            get { return _items.Count; }
        }
    }
}

