using Microsoft.EntityFrameworkCore;
using Obligatorio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessDataLogic.EntityFramework
{
    public class ObligatorioContext : DbContext
    {
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Recurrente> Recurrentes { get; set; }
        public DbSet<Unico> Unicos { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Registro> Registros { get; set; }

        public ObligatorioContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }

    }
}

//NO ME BORRES ESTO< ES PARA QUE YO LO PUEDA CORRER CON DOCKERS
/*
using Microsoft.EntityFrameworkCore;
using Obligatorio.Entities;

namespace AccessDataLogic.EntityFramework
{
    public class ObligatorioContext : DbContext
    {
        public ObligatorioContext(DbContextOptions<ObligatorioContext> options)
            : base(options)
        {
        }

        public ObligatorioContext() { }

        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Recurrente> Recurrentes { get; set; }
        public DbSet<Unico> Unicos { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Registro> Registros { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=10.211.55.2,14033;Database=ObligatorioDb;User Id=sa;Password=Password1;TrustServerCertificate=True;");
            }
        }
    }*/



