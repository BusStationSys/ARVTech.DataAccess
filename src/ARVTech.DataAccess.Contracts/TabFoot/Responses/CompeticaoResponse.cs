namespace ARVTech.DataAccess.Contracts.TabFoot.Responses
{
    using System;

    public record CompeticaoResponse
    {
        public Guid Id { get; set; }

        public string Descricao { get; set; }

        public DateOnly DataInicio { get; set; }

        public DateOnly DataTermino { get; set; }

        public byte PontoVitoria { get; set; }

        public byte PontoEmpate { get; set; }

        public DateTimeOffset DataHoraInclusao { get; set; }

        public DateTimeOffset DataHoraUltimaAlteracao { get; set; }
    }
}