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
    public class AltaUnico : IAddUnico
    {
        private IPagoRepository _repository;

        public AltaUnico(IPagoRepository repository)
        {
            _repository = repository;
        }
        public void AlataPagoUnico(PagoDTO nuevo)
        {
            Pago pago = PagoMapper.ToUnico(nuevo);
            pago.Validar();
            _repository.Add(pago);
        }
    }
}
