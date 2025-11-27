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
    public class ObtenerPagosPorUsuarioCU : IObtenerPagosPorUsuario
    {
        private IPagoRepository _repository;

        public ObtenerPagosPorUsuarioCU(IPagoRepository repository)
        {
            _repository = repository;
        }
        public List<PagoDTO> ObenerPagosPorUsuario(int id)
        {
            return _repository.obtenerPagosPorUsuario(id).Select(
                   pago => PagoMapper.ToDTO(pago)
               ).ToList();
        }
    }
}
