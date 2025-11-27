using Obligatorio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.RepositoryInterfaces
{
    public interface IRegistroRepository : IRepository<Registro>
    {
        public List<Registro> ObtenerTodosLosRegistrosSobreGasto(int id);
    }
}
