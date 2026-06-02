using Microsoft.AspNetCore.Identity;

namespace GECO.Infrastructure.Identity
{
    public class UsuarioAplicacion : IdentityUser
    {
        public int EmpresaId { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    }
}