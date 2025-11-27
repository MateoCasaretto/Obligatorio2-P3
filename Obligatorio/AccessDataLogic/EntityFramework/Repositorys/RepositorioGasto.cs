using Microsoft.EntityFrameworkCore;
using Obligatorio.Entities;
using Obligatorio.Exceptions;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AccessDataLogic.EntityFramework.Repositorys
{
    public class RepositorioGasto : IGastosRepository
    {
        private ObligatorioContext _context;

        public RepositorioGasto(ObligatorioContext context)
        {
            this._context = context;
        }

        public void Add(Gasto nuevoGasto)
        {
            try   
            {
                _context.Gastos.Add(nuevoGasto);
                _context.SaveChanges();
            }
            catch (GastoException ex)
            {
                throw new GastoException("Error al agregar el gasto");
            }
        }

        public IEnumerable<Gasto> FindAll()
        {
            return _context.Gastos.OrderBy(gasto => gasto.Name);
        }

        public Gasto FindByID(int id)
        {

            return _context.Gastos.Where(gasto => gasto.Id == id).FirstOrDefault();


            //ACA THROW NEW EXCEPTION DEGASTO
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            bool existenPagos = _context.Pagos.Any(p => p.Gasto.Id == id);

            if (existenPagos)
            {
                throw new GastoException("Este gasto no se puede eliminar, aun se esta pagando");
            }
            else
            {
                Gasto GatoABorrar = new Gasto { Id = id };
                _context.Gastos.Remove(GatoABorrar);
                _context.SaveChanges();
            }

        }

        public void Update(Gasto value)
        {
            _context.Gastos.Update(value);
            _context.SaveChanges();
        }
    }
}
