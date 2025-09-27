using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InmoPortal.Models;

namespace InmoPortal.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Inmueble> Inmuebles { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);

 
    builder.Entity<Visita>()
        .ToTable(t => t.HasCheckConstraint("CK_Visita_Fechas", "[FechaInicio] < [FechaFin]"));

    builder.Entity<Inmueble>()
        .HasIndex(i => i.Codigo)
        .IsUnique();


    builder.Entity<Inmueble>().HasData(
        new Inmueble
        {
            Id = 1,
            Codigo = "DEP001",
            Titulo = "Departamento moderno",
            Ciudad = "Lima",
            Direccion = "Av. Principal 123",
            Tipo = "Departamento",
            Dormitorios = 3,
            Banos = 2,
            MetrosCuadrados = 85,
            Precio = 120000,
            Activo = true
        },
        new Inmueble
        {
            Id = 2,
            Codigo = "CAS001",
            Titulo = "Casa familiar",
            Ciudad = "Cusco",
            Direccion = "Jr. Los Olivos 45",
            Tipo = "Casa",
            Dormitorios = 4,
            Banos = 3,
            MetrosCuadrados = 140,
            Precio = 250000,
            Activo = true
        },
        new Inmueble
        {
            Id = 3,
            Codigo = "OFI001",
            Titulo = "Oficina ejecutiva",
            Ciudad = "Arequipa",
            Direccion = "Calle Comercio 99",
            Tipo = "Oficina",
            Dormitorios = 0,
            Banos = 2,
            MetrosCuadrados = 70,
            Precio = 180000,
            Activo = true
            }
        );
    }

    }
}

