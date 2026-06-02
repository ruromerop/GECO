namespace GECO.Domain.Entidades
{
    public class Empresa
    {
        public int EmpresaId { get; set; }

        public string NombreComercial { get; set; } = string.Empty;

        public string? RazonSocial { get; set; }

        public string? Telefono { get; set; }

        public string? Whatsapp { get; set; }

        public string? Correo { get; set; }

        public string? LogoUrl { get; set; }

        public string Moneda { get; set; } = "MXN";

        public int VigenciaCotizacionDias { get; set; } = 7;

        public bool Activo { get; set; } = true;

        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

        public DateTime? ModificadoEn { get; set; }
    }
}