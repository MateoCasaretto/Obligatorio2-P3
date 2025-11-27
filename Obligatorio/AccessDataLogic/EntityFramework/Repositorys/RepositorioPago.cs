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
    public class RepositorioPago : IPagoRepository
    {
        private ObligatorioContext _context;

        public RepositorioPago(ObligatorioContext context)
        {
            this._context = context;
        }
        public void Add(Pago newValue)
        {
            if (newValue is Unico unicoPago && unicoPago.NumeroRecibo == null)
            {
                unicoPago.ObtenerNumeroRecibo();
            }
            newValue.CalcularRestanteAPagar();
            _context.Pagos.Add(newValue);
            _context.SaveChanges();
        }

        public IEnumerable<Pago> FindAll()
        {
            return _context.Pagos.Include(pago => pago.Gasto);
        }

        public Pago FindByID(int id)
        {
            return _context.Pagos.Where(pago => pago.Id == id)
                .Include(pago => pago.Usuario)
                .Include(pago => pago.Gasto)
                .FirstOrDefault(); //Hacemos dos INCLUDE para incluir los datos del Gasto y del Usuario(No funciono con ThenInclude porque creo que eso es para incluir algo de lo que estamos incluyendo antes, por ejemplo si
                                   //tuvieramos una lista de usuarios, incluimos la lista y despues con ThenInclude incluimos al usuario de esa lista)
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Pago value)
        {
            throw new NotImplementedException();
        }

        public List<Pago> obtenerPagosEntreFechas(int mes, int anio)
        {
            List<Pago> pagos = _context.Pagos.ToList();

            List<Pago> pagosFiltrados = pagos //Consultar con el profe si esta bien hacer .Value
                     .Where(p =>
                    (p.ObtenerFechaPago() != null && p.ObtenerFechaPago().Value.Month == mes &&
                     p.ObtenerFechaPago().Value.Year == anio)
                    ||
                    (p.ObtenerFechaDesde() != null && p.ObtenerFechaDesde().Value.Year == anio && p.ObtenerFechaDesde().Value.Month == mes) ||
                    (p.ObtenerFechaHasta() != null && p.ObtenerFechaHasta().Value.Year == anio && p.ObtenerFechaHasta().Value.Month == mes))
                    .ToList();

            if (!pagosFiltrados.Any())
            {
                throw new PagoException("No se encontraron pagos para el mes y año especificados.");
            }

            return pagosFiltrados;
        }

        public List<Usuario> obtenerUsuariosPorMontoDado(int monto)
        {
            List<Usuario> usuariosAMostrar = _context.Pagos.Include(p => p.Usuario)
                                                             .Where(p => p.MontoPago > monto)
                                                             .Select(p => p.Usuario)
                                                             .Distinct() //Se usa distinct para que no se repitan los usuarios a la hora de hacer la busqueda
                                                             .ToList();

            if (!usuariosAMostrar.Any())
            {
                throw new PagoException("No hay usuarios que superen ese monto");
            }

            return usuariosAMostrar;
        }

        public List<Pago> obtenerPagosPorUsuario(int id)
        {
            return _context.Pagos.Include(p => p.Gasto)
                                 .Where(p => p.Usuario.Id == id)
                                 .ToList();

        }

    }
}
