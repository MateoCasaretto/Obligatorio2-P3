using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU
{
    public class VerTodosLosGastosCU : IVerTodosLosGastos
    {
        private IGastosRepository _gastosRepository;

        public VerTodosLosGastosCU(IGastosRepository gastosRepository)
        {
            _gastosRepository = gastosRepository;
        }

        public IEnumerable<GastoDTO> VerTodosLosGastos()
        {

            return _gastosRepository.FindAll().Select(
                    gasto => GastoMapper.ToDTO(gasto)
                ).ToList();
            //list<gastodto> toreturn = new list<gastodto>();
            //foreach(gasto gasto in _gastosrepository.findall())
            //{
            //    toreturn.add(gastomapper.todto(gasto));
            //}
            //return toreturn;
        }
    }
}



