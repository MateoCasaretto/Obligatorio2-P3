using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU
{
    public interface IObtenerRegistrosPorGasto
    {
        public List<RegistroDTO> ObtenerRegistrosPorGasto(int id);
    }
}
