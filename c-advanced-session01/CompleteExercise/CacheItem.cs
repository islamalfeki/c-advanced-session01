using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.CompleteExercise
{
    internal class CacheItem<TKey , TValue>
    {
        public TKey Key;
        public TValue Value;
        public DateTime ExpiryTime;
    }
}
