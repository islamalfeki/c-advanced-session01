using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.GenericInterface
{
    internal interface IRepository<T>
    {
        void Add(T item);
        IEnumerable<T> GetAll();
        void Delete(T item);
        void Update(T item);
    }
}
