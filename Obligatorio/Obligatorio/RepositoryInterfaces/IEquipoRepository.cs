using Obligatorio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.RepositoryInterfaces
{
    public interface IEquipoRepository : IRepository<Equipo>
    {
        public List<Equipo> obtenerEquiposPorMontoDado(int monto);


    }
}
