using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.RepositoryInterfaces
{
    public interface IRepository<T>
    {
       public IEnumerable<T> FindAll();
       public T FindByID(int id);
       public void Add(T newValue);
       public void Remove(int id);
       public void Update(T value);
    }

}
