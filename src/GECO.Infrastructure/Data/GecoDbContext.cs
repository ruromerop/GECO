using GECO.Domain.Entidades;
using GECO.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GECO.Infrastructure.Data
{
    public class GecoDbContext : IdentityDbContext<UsuarioAplicacion>
    {
        public GecoDbContext(DbContextOptions<GecoDbContext> opciones)
            : base(opciones)
        {
        }

        public DbSet<Empresa> Empresas { get; set; }

        protected override void OnModelCreating(ModelBuilder constructorModelo)
        {
            base.OnModelCreating(constructorModelo);

            constructorModelo.Entity<Empresa>(entidad =>
            {
                entidad.ToTable("Empresas");

                entidad.HasKey(empresa => empresa.EmpresaId);

                entidad.Property(empresa => empresa.NombreComercial)
                    .HasMaxLength(150)
                    .IsRequired();

                entidad.Property(empresa => empresa.RazonSocial)
                    .HasMaxLength(200);

                entidad.Property(empresa => empresa.Telefono)
                    .HasMaxLength(30);

                entidad.Property(empresa => empresa.Whatsapp)
                    .HasMaxLength(30);

                entidad.Property(empresa => empresa.Correo)
                    .HasMaxLength(150);

                entidad.Property(empresa => empresa.LogoUrl)
                    .HasMaxLength(500);

                entidad.Property(empresa => empresa.Moneda)
                    .HasMaxLength(10)
                    .IsRequired();

                entidad.Property(empresa => empresa.Activo)
                    .HasDefaultValue(true);
            });
        }
    }
}