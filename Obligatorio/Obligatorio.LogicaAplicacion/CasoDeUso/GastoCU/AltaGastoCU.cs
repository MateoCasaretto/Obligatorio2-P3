using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU
{
    public class AltaGastoCU : IAltaGasto
    {
        private IGastosRepository _repository;

        public AltaGastoCU(IGastosRepository repository)
        {
            _repository = repository;
        }

        public void AltaGasto(GastoDTO gastoDto)
        {
            Gasto gasto = GastoMapper.FromDTO(gastoDto);
            gasto.Validar();
            _repository.Add(gasto);
        }
    }
}


