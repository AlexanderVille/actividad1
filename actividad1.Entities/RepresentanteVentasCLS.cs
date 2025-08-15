using System;
using System.ComponentModel.DataAnnotations;
using actividad1.Validators;

namespace actividad1.Entities
{
    public class RepresentanteVentasCLS
    {
        [Required(ErrorMessage = "El número de empleado es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El número de empleado debe ser un número positivo.")]
        public int? Num_Empl { get; set; } 

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(50, ErrorMessage = "La longitud máxima es de 50 caracteres.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "solo se permite letras.")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(18, 100,  ErrorMessage = "La edad debe ser mayor o igual a 18.")]
        public int? Edad { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio.")]
        [MaxLength(50, ErrorMessage = "La longitud máxima es de 50 caracteres.")]
        public string Cargo { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de contrato es obligatoria.")]
        [DataType(DataType.Date, ErrorMessage = "La fecha de contrato debe ser una fecha válida.")]
        [CustomValidation(typeof(FechaContratoValidator), nameof(FechaContratoValidator.ValidarFechaActualOFutura))]
        public DateTime? FechaContrato { get; set; }


        [Required(ErrorMessage = "La cuota es obligatoria.")]
        [Range(0, double.MaxValue, ErrorMessage = "La cuota debe ser un valor numérico positivo.")]
        public decimal? Cuota { get; set; }

        [Required(ErrorMessage = "Las ventas son obligatorias.")]
        [Range(0, double.MaxValue, ErrorMessage = "Las ventas deben ser un valor numérico positivo.")]
        public decimal? Ventas { get; set; }
    }
}
