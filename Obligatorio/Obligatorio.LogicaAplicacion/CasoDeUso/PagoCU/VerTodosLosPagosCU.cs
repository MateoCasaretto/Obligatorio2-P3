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
    public class VerTodosLosPagosCU : IVerTodosLosPagos
    {
        private IPagoRepository _pagoRepository;

        public VerTodosLosPagosCU(IPagoRepository pagoRepository)
        {
            _pagoRepository = pagoRepository;
        }
        public IEnumerable<PagoDTO> VerTodosLosPagos()
        {
            return _pagoRepository.FindAll().Select(
                   pago => PagoMapper.ToDTO(pago)
               ).ToList();
        }
    }
}
