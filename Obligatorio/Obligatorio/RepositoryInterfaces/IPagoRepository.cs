using Obligatorio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.RepositoryInterfaces
{
    public interface IPagoRepository : IRepository<Pago>
    {
        public List<Pago> obtenerPagosEntreFechas(int mes, int anio);
        public List<Usuario> obtenerUsuariosPorMontoDado(int monto);

        public List<Pago> obtenerPagosPorUsuario(int id);
    }
}
