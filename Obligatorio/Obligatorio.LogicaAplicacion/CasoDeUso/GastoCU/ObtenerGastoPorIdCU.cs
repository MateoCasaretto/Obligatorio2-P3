using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU
{
    public class ObtenerGastoPorIdCU : IObtenerGastoPorId
    {
        private IGastosRepository _repository;
        public ObtenerGastoPorIdCU(IGastosRepository repository)
        {
            _repository = repository;
        }

        public GastoDTO ObtenerGastoPorId(int id)
        {     
            return GastoMapper.ToDTO(_repository.FindByID(id));
        }
    }
}
