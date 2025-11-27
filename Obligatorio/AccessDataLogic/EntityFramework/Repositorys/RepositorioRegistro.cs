using Microsoft.EntityFrameworkCore;
using Obligatorio.Entities;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessDataLogic.EntityFramework.Repositorys
{
    public class RepositorioRegistro : IRegistroRepository
    {
        private ObligatorioContext _context;

        public RepositorioRegistro(ObligatorioContext context)
        {
            this._context = context;
        }

        public void Add(Registro nuevoRegistro)
        {
            try
            {
                _context.Registros.Add(nuevoRegistro);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {

            }
        }

        public List<Registro> ObtenerTodosLosRegistrosSobreGasto(int id)
        {
            return _context.Registros.Include(r => r.User)
                                     .Where(r => r.Gasto.Id == id)
                                     .ToList();          
        }

        public IEnumerable<Registro> FindAll()
        {
            throw new NotImplementedException();
        }

        public Registro FindByID(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Registro value)
        {
            throw new NotImplementedException();
        }
    }
}
