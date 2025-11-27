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
    public class ObtenerPagoPorId : IObtenerPagoPorId
    {
        private IPagoRepository _repository;
        public ObtenerPagoPorId(IPagoRepository repository)
        {
            _repository = repository;
        }
        PagoDTO IObtenerPagoPorId.ObtenerPagoPorId(int id)
        {
            return PagoMapper.ToDTO(_repository.FindByID(id));
        }
    }
}
