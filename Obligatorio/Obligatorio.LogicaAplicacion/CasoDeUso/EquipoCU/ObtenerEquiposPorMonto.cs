using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.EquipoCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.EquipoCU
{
    public class ObtenerEquiposPorMonto : IBuscarEquipoPorMonto
    {
        private IEquipoRepository _repository;

        public ObtenerEquiposPorMonto(IEquipoRepository repository)
        {
            _repository = repository;
        }
        public List<EquipoDTO> buscarEquipoPorMonto(int monto)
        {
            return _repository.obtenerEquiposPorMontoDado(monto).Select(
                 equipo => EquipoMapper.ToDTO(equipo)).ToList();
        }
    }
}
