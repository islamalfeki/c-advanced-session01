using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.CompleteExercise
{
    internal class Cache<TKey, TValue>
    {
        private List<CacheItem<TKey, TValue>> items = new List<CacheItem<TKey, TValue>>();

        private CacheItem<TKey, TValue> Find (TKey key)
        {
            foreach(var item in items)
            {
                if (item.Key.Equals(key))
                {
                    if (DateTime.Now > item.ExpiryTime)
                    {
                        items.Remove(item);
                        return null;
                    }
                    return item;
                }
            }
            return null;
        }

        public void Add(TKey key , TValue value, int days)
        {
            CacheItem<TKey, TValue> item = new CacheItem<TKey, TValue>();
            item.Key = key;
            item.Value = value;
            item.ExpiryTime = DateTime.Now.AddDays(days);
            items.Add(item);
        }

        public TValue Get(TKey key)
        {
            var item = Find(key);
            if (item == null)
                return default(TValue);
            return item.Value;

        }

        public bool Remove (TKey key)
        {
            var item = Find(key);
            if(item == null) 
                return false;
            return items.Remove(item);
        }

        public bool Contains(TKey key)
        {
            return Find(key) != null;
        }
    }
}
