using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.RegistroCU
{
    public class AltaRegistroCU : IAltaRegistroCU
    {
        private IRegistroRepository _repository;

        public AltaRegistroCU(IRegistroRepository repository)
        {
            _repository = repository;
        }
        public void AltaRegistro(RegistroDTO registroDTO)
        {
            _repository.Add(RegistroMapper.FromDTO(registroDTO));
        }

      
    }
}
