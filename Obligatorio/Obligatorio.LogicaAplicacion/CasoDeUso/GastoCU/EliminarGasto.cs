using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU
{
    public class EliminarGasto : IEliminarGasto
    {
        
        private IGastosRepository _repository;

        public EliminarGasto(IGastosRepository gastosRepository)
        {
            _repository = gastosRepository;
        }

        void IEliminarGasto.EliminarGasto(int id)
        {
            _repository.Remove(id);
        }
    }
}
