namespace ARVTech.DataAccess.Domain.Entities.TabFoot
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Competicao")]
    public class CompeticaoEntity
    {
        [Key]
        public Guid Id { get; set; }

        public string Descricao { get; set; }

        public DateOnly DataInicio { get; set; }

        public DateOnly DataTermino { get; set; }

        public byte PontoVitoria { get; set; }

        public byte PontoEmpate { get; set; }

        public DateTimeOffset DataHoraInclusao { get; set; }

        public DateTimeOffset DataHoraUltimaAlteracao { get; set; }

        public override string ToString()
        {
            return $"Competição Id: {this.Id}; Descrição: {this.Descricao}.";
        }
    }
}