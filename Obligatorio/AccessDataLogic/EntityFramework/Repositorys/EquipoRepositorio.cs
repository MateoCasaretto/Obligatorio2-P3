using Microsoft.EntityFrameworkCore;
using Obligatorio.Entities;
using Obligatorio.Exceptions;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessDataLogic.EntityFramework.Repositorys
{
    public class EquipoRepositorio : IEquipoRepository
    {

        private ObligatorioContext _context;

        public EquipoRepositorio(ObligatorioContext context)
        {
            this._context = context;
        }
        public List<Equipo> obtenerEquiposPorMontoDado(int monto)
        {
            if (monto <= 0) throw new EquipoException("El monto debe ser mayor que cero.");
            return _context.Unicos//Consultar al profe si el OfType se puede usar? Pero lo que hace es no permitir pagos Recurrentes
                         .Where(p => p.MontoPago > monto)
                         .Select(p => p.Usuario.Equipo)
                         .Distinct()
                         .OrderByDescending(e => e.Name)
                         .ToList();//Consultar al profe si debemos incluir tambien los Usuarios de ese equipo?  
        }

        public void Add(Equipo newValue)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Equipo> FindAll()
        {
            throw new NotImplementedException();
        }

        public Equipo FindByID(int id)
        {
            throw new NotImplementedException();
        } 

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Equipo value)
        {
            throw new NotImplementedException();
        }
    }
}
