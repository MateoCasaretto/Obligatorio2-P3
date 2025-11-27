using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.InterfacesCU.PagoCu
{
    public interface IObtenerUsuariosPorMontoDado
    {
        public List<UsuarioDTO> ObtenerUsuariosPorMontoDado(int monto);
    }
}
