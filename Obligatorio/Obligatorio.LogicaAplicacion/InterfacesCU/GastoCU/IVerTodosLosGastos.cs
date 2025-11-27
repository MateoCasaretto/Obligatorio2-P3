using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU
{
    public interface IVerTodosLosGastos
    {
        public IEnumerable<GastoDTO> VerTodosLosGastos();
        
    }
}
