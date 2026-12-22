namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.SqlServer
{
    using System;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.PayCheck;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.PayCheck;
    using ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces;
    using Microsoft.Data.SqlClient;

    public class UnitOfWorkSqlServerRepositoryPayCheck : IUnitOfWorkRepositoryPayCheck
    {
        private IDbSession _dbSession;

        public IEventoRepository EventoRepository { get; private set; }

        public IMatriculaRepository MatriculaRepository { get; private set; }

        public IMatriculaDemonstrativoPagamentoRepository MatriculaDemonstrativoPagamentoRepository { get; private set; }

        public IMatriculaDemonstrativoPagamentoEventoRepository MatriculaDemonstrativoPagamentoEventoRepository { get; private set; }

        public IMatriculaDemonstrativoPagamentoTotalizadorRepository MatriculaDemonstrativoPagamentoTotalizadorRepository { get; private set; }

        public IMatriculaEspelhoPontoRepository MatriculaEspelhoPontoRepository { get; private set; }

        public IMatriculaEspelhoPontoMarcacaoRepository MatriculaEspelhoPontoMarcacaoRepository { get; private set; }

        public IMatriculaEspelhoPontoCalculoRepository MatriculaEspelhoPontoCalculoRepository { get; private set; }

        public IPessoaRepository PessoaRepository { get; private set; }

        public IPessoaFisicaRepository PessoaFisicaRepository { get; private set; }

        public IPessoaJuridicaRepository PessoaJuridicaRepository { get; private set; }

        public IUsuarioRepository UsuarioRepository { get; private set; }

        public UnitOfWorkSqlServerRepositoryPayCheck(IDbSession dbSession)
        {
            this._dbSession = dbSession ?? throw new ArgumentNullException(nameof(dbSession));

            this.EventoRepository = new EventoRepository(dbSession);

            this.MatriculaRepository = new MatriculaRepository(dbSession);

            this.MatriculaDemonstrativoPagamentoRepository = new MatriculaDemonstrativoPagamentoRepository(dbSession);

            this.MatriculaDemonstrativoPagamentoEventoRepository = new MatriculaDemonstrativoPagamentoEventoRepository(dbSession);

            this.MatriculaDemonstrativoPagamentoTotalizadorRepository = new MatriculaDemonstrativoPagamentoTotalizadorRepository(dbSession);

            this.MatriculaEspelhoPontoRepository = new MatriculaEspelhoPontoRepository(dbSession);

            this.MatriculaEspelhoPontoMarcacaoRepository = new MatriculaEspelhoPontoMarcacaoRepository(dbSession);

            this.MatriculaEspelhoPontoCalculoRepository = new MatriculaEspelhoPontoCalculoRepository(dbSession);

            this.PessoaRepository = new PessoaRepository(dbSession);

            this.PessoaFisicaRepository = new PessoaFisicaRepository(dbSession);

            this.PessoaJuridicaRepository = new PessoaJuridicaRepository(dbSession);

            this.UsuarioRepository = new UsuarioRepository(dbSession);
        }
    }
}