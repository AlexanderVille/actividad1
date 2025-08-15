using System;
using System.ComponentModel.DataAnnotations;

namespace actividad1.Validators
{
    public static class FechaContratoValidator
    {
        public static ValidationResult ValidarFechaActualOFutura(DateTime? fecha, ValidationContext context)
        {
            if (!fecha.HasValue)
            {
                
                return ValidationResult.Success;
            }

            DateTime fechaSinHora = fecha.Value.Date;
            DateTime hoy = DateTime.Today;

            if (fechaSinHora < hoy)
            {
                return new ValidationResult("La fecha de contrato no puede ser anterior a hoy.");
            }

            return ValidationResult.Success;
        }
    }
}
