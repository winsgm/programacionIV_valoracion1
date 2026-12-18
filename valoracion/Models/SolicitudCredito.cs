using System.ComponentModel.DataAnnotations;

namespace valoracion.Models
{
    public class SolicitudCredito
    {
        public int Id { get; set; }

        [Display(Name = "Socio")]
        [Required(ErrorMessage = "El nombre del socio es obligatorio.")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "El nombre del socio debe tener entre 3 y 60 caracteres.")]
        public string? Socio { get; set; }

        [Display(Name = "Cédula de identidad")]
        [Required(ErrorMessage = "La cédula de identidad es obligatoria.")]
        [RegularExpression("^[0-9]{5,8}$", ErrorMessage = "La cédula debe tener solo dígitos, entre 5 y 8 números (ej. 4829103).")]
        public string? CedulaIdentidad { get; set; }

        [Display(Name = "Ingreso mensual (Bs)")]
        [Required(ErrorMessage = "El ingreso mensual es obligatorio.")]
        public decimal? IngresoMensual { get; set; }

        [Display(Name = "Tipo de crédito")]
        [Required(ErrorMessage = "Debe seleccionar un tipo de crédito.")]
        public string? TipoCredito { get; set; }

        [Display(Name = "Monto solicitado (Bs)")]
        [Required(ErrorMessage = "El monto solicitado es obligatorio.")]
        [Range(500, 50000, ErrorMessage = "El monto solicitado debe estar entre Bs 500 y Bs 50,000.")]
        public decimal? MontoSolicitado { get; set; }

        [Display(Name = "Plazo (meses)")]
        [Required(ErrorMessage = "El plazo en meses es obligatorio.")]
        [Range(6, 36, ErrorMessage = "El plazo debe ser un número entero entre 6 y 36 meses.")]
        public int? Plazo { get; set; }

        [Display(Name = "Garante")]
        public string? Garante { get; set; }

        [Display(Name = "Acepta las condiciones")]
        public bool AceptaCondiciones { get; set; }

        // Calcula la cuota mensual dividiendo el monto entre el plazo
        public decimal CuotaEstimada
        {
            get
            {
                if (MontoSolicitado != null && Plazo != null && Plazo > 0)
                {
                    return MontoSolicitado.Value / Plazo.Value;
                }
                return 0;
            }
        }
    }
}
