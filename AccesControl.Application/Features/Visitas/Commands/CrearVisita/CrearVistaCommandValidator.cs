using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControl.Application.Features.Visitas.Commands.CrearVisita
{
    public class CrearVistaCommandValidator : AbstractValidator<CrearVisitaCommand>
    {
        public CrearVistaCommandValidator()
        {
            // Visitante obligatorio
            RuleFor(x => x.VisitanteId)
                .NotEmpty()
                .NotEqual(Guid.Empty)
                .WithMessage("El ID del visitante es requerido.");

            // Anfitrión/Responsable obligatorio (si la propiedad existe en el comando)
            // Ajustar `AnfitrionId` por el nombre real si difiere.
            RuleFor(x => x.HostId)
                .NotEmpty()
                .NotEqual(Guid.Empty)
                .WithMessage("El ID del anfitrión es requerido.");
            // protección si la propiedad no está inicializada

            // Hora de entrada requerida (si existe)
            RuleFor(x => x.EntryTime)
                .NotEmpty()
                .WithMessage("La hora de entrada es requerida.")
                .When(x => x != null);

            // Motivo requerido y con longitud máxima
            RuleFor(x => x.Descripcion)
                .NotEmpty()
                .WithMessage("El motivo de la visita es requerido.")
                .MaximumLength(500)
                .WithMessage("El motivo no puede exceder 500 caracteres.")
                .When(x => x != null);

           
        }
    }
}
