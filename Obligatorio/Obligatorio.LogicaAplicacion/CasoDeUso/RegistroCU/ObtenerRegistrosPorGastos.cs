using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.RegistroCU
{
    public class ObtenerRegistrosPorGastos : IObtenerRegistrosPorGasto
    {

        private IRegistroRepository _repository;

        public ObtenerRegistrosPorGastos(IRegistroRepository repository)
        {
            _repository = repository;
        }
        public List<RegistroDTO> ObtenerRegistrosPorGasto(int id)
        {
            return _repository.ObtenerTodosLosRegistrosSobreGasto(id).Select(
                    registro => RegistroMapper.ToDTO(registro)).ToList();
        }
    }
}
