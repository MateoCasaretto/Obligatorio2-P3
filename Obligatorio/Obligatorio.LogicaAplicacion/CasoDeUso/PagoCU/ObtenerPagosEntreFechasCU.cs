using Azure;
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
    public class ObtenerPagosEntreFechasCU : IObtenerPagosEntreFechas
    {
        private IPagoRepository _repository;

        public ObtenerPagosEntreFechasCU(IPagoRepository repository)
        {
            _repository = repository;
        }

        public List<PagoDTO> ObtenerPagosEntreFechas(int mes, int anio)
        {
            return _repository.obtenerPagosEntreFechas(mes, anio).Select(
                   pago => PagoMapper.ToDTO(pago)
               ).ToList();
        }
    }
 }

