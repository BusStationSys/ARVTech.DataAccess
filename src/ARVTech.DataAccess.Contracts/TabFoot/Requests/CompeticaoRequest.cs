namespace ARVTech.DataAccess.Contracts.TabFoot.Requests
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Data sent to create or update a "Competicao". The Id comes from the route and the audit dates from the database.
    /// </summary>
    public class CompeticaoRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Informe a descrição.")]
        [StringLength(75, ErrorMessage = "A descrição deve ter no máximo 75 caracteres.")]
        public required string Descricao { get; set; }

        public required DateOnly DataInicio { get; set; }

        public required DateOnly DataTermino { get; set; }

        public required byte PontoVitoria { get; set; }

        public required byte PontoEmpate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (this.DataTermino < this.DataInicio)
                yield return new ValidationResult(
                    "A data de término não pode ser anterior à data de início.",
                    [
                        nameof(this.DataTermino)
                    ]);
        }
    }
}