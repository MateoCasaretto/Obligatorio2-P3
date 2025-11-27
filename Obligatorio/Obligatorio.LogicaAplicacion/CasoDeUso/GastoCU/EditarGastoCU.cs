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
    public class EditarGastoCU : IEditarGasto
    {
        private IGastosRepository _repository;

        public EditarGastoCU(IGastosRepository repository)
        {
            _repository = repository;
        }

        public void EditarGasto(GastoDTO gastoDTO)
        {
            Gasto gasto = GastoMapper.FromDTO(gastoDTO);
            gasto.Validar();
            _repository.Update(gasto);
        }


    }
}
