using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.PagoCu;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.PagoCU
{
    public class ObtenerUsuariosPorMontoDadoCU : IObtenerUsuariosPorMontoDado
    {
        private IPagoRepository _repository;

        public ObtenerUsuariosPorMontoDadoCU(IPagoRepository repository)
        {
            _repository = repository;
        }

        public List<UsuarioDTO> ObtenerUsuariosPorMontoDado(int monto)
        {
            return _repository.obtenerUsuariosPorMontoDado(monto)
               .Select(usuario => UsuarioMapper.ToDTO(usuario))
               .ToList();
        }
    }
}
