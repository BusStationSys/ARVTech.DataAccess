namespace ARVTech.DataAccess.Contracts.TabFoot.FiltersRequests
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ARVTech.DataAccess.Contracts.Common;
    using ARVTech.DataAccess.Contracts.TabFoot.Orders;

    public class CompeticaoFilterRequest : BaseFilterRequest, IValidatableObject
    {
        [StringLength(75, ErrorMessage = "A Descrição deve ter no máximo 75 caracteres.")]
        public string? Descricao { get; set; }

        public DateOnly? DataInicio { get; set; }

        public DateOnly? DataTermino { get; set; }

        [EnumDataType(typeof(CompeticaoOrder), ErrorMessage = "Ordenação inválida.")]
        public CompeticaoOrder OrderBy { get; set; } = CompeticaoOrder.DataInicio;

        public CompeticaoFilterRequest()
        {
            this.Descending = true;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (this.DataTermino < this.DataInicio)
                yield return new ValidationResult(
                    "A Data de Término não pode ser anterior à Data de Início.",
                    [
                        nameof(this.DataTermino)
                    ]);
        }
    }
}