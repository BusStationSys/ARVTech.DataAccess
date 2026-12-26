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
                    "A Data de Término não pode ser anterior à Data de Início.",
                    [
                        nameof(this.DataTermino)
                    ]);

            if (this.PontoEmpate >= this.PontoVitoria)
                yield return new ValidationResult(
                    "O Ponto por Vitória deve ser MAIOR que o Ponto por Empate.",
                    [
                        nameof(this.PontoVitoria)
                    ]);
        }
    }
}