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
    public class AltaRecurrente : IAddRecurrente
    {
        private IPagoRepository _repository;

        public AltaRecurrente(IPagoRepository repository)
        {
            _repository = repository;
        }
        public void AltaPagoRecurrente(PagoDTO recurrente)
        {
            Pago pago = PagoMapper.ToRecurrente(recurrente);
            pago.Validar();
            _repository.Add(pago);
        }
    }
}
