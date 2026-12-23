namespace ARVTech.DataAccess.Infrastructure.UnitOfWork.SqlServer
{
    using System;
    using ARVTech.DataAccess.DbFactories;
    using ARVTech.DataAccess.Infrastructure.Repositories.Interfaces.SqlServer.PayCheck;
    using ARVTech.DataAccess.Infrastructure.Repositories.SqlServer.PayCheck;
    using ARVTech.DataAccess.Infrastructure.UnitOfWork.Interfaces;

    /// <summary>
    /// Repositories for the PayCheck database. Each repository is created on first use
    /// and reused until the end of the unit of work, including across transactions.
    /// </summary>
    public sealed class UnitOfWorkSqlServerRepositoryPayCheck : IUnitOfWorkRepositoryPayCheck
    {
        private readonly IDbSession _dbSession;

        private IEventoRepository? _eventoRepository;

        private IMatriculaRepository? _matriculaRepository;

        private IMatriculaDemonstrativoPagamentoRepository? _matriculaDemonstrativoPagamentoRepository;

        private IMatriculaDemonstrativoPagamentoEventoRepository? _matriculaDemonstrativoPagamentoEventoRepository;

        private IMatriculaDemonstrativoPagamentoTotalizadorRepository? _matriculaDemonstrativoPagamentoTotalizadorRepository;

        private IMatriculaEspelhoPontoRepository? _matriculaEspelhoPontoRepository;

        private IMatriculaEspelhoPontoMarcacaoRepository? _matriculaEspelhoPontoMarcacaoRepository;

        private IMatriculaEspelhoPontoCalculoRepository? _matriculaEspelhoPontoCalculoRepository;

        private IPessoaRepository? _pessoaRepository;

        private IPessoaFisicaRepository? _pessoaFisicaRepository;

        private IPessoaJuridicaRepository? _pessoaJuridicaRepository;

        private IUsuarioRepository? _usuarioRepository;

        public UnitOfWorkSqlServerRepositoryPayCheck(IDbSession dbSession)
        {
            ArgumentNullException.ThrowIfNull(dbSession);

            this._dbSession = dbSession;
        }

        public IEventoRepository EventoRepository
        {
            get
            {
                if (this._eventoRepository == null)
                    this._eventoRepository = new EventoRepository(this._dbSession);

                return this._eventoRepository;
            }
        }

        public IMatriculaRepository MatriculaRepository
        {
            get
            {
                if (this._matriculaRepository == null)
                    this._matriculaRepository = new MatriculaRepository(this._dbSession);

                return this._matriculaRepository;
            }
        }

        public IMatriculaDemonstrativoPagamentoRepository MatriculaDemonstrativoPagamentoRepository
        {
            get
            {
                if (this._matriculaDemonstrativoPagamentoRepository == null)
                    this._matriculaDemonstrativoPagamentoRepository = new MatriculaDemonstrativoPagamentoRepository(this._dbSession);

                return this._matriculaDemonstrativoPagamentoRepository;
            }
        }

        public IMatriculaDemonstrativoPagamentoEventoRepository MatriculaDemonstrativoPagamentoEventoRepository
        {
            get
            {
                if (this._matriculaDemonstrativoPagamentoEventoRepository == null)
                    this._matriculaDemonstrativoPagamentoEventoRepository = new MatriculaDemonstrativoPagamentoEventoRepository(this._dbSession);

                return this._matriculaDemonstrativoPagamentoEventoRepository;
            }
        }

        public IMatriculaDemonstrativoPagamentoTotalizadorRepository MatriculaDemonstrativoPagamentoTotalizadorRepository
        {
            get
            {
                if (this._matriculaDemonstrativoPagamentoTotalizadorRepository == null)
                    this._matriculaDemonstrativoPagamentoTotalizadorRepository = new MatriculaDemonstrativoPagamentoTotalizadorRepository(this._dbSession);

                return this._matriculaDemonstrativoPagamentoTotalizadorRepository;
            }
        }

        public IMatriculaEspelhoPontoRepository MatriculaEspelhoPontoRepository
        {
            get
            {
                if (this._matriculaEspelhoPontoRepository == null)
                    this._matriculaEspelhoPontoRepository = new MatriculaEspelhoPontoRepository(this._dbSession);

                return this._matriculaEspelhoPontoRepository;
            }
        }

        public IMatriculaEspelhoPontoMarcacaoRepository MatriculaEspelhoPontoMarcacaoRepository
        {
            get
            {
                if (this._matriculaEspelhoPontoMarcacaoRepository == null)
                    this._matriculaEspelhoPontoMarcacaoRepository = new MatriculaEspelhoPontoMarcacaoRepository(this._dbSession);

                return this._matriculaEspelhoPontoMarcacaoRepository;
            }
        }

        public IMatriculaEspelhoPontoCalculoRepository MatriculaEspelhoPontoCalculoRepository
        {
            get
            {
                if (this._matriculaEspelhoPontoCalculoRepository == null)
                    this._matriculaEspelhoPontoCalculoRepository = new MatriculaEspelhoPontoCalculoRepository(this._dbSession);

                return this._matriculaEspelhoPontoCalculoRepository;
            }
        }

        public IPessoaRepository PessoaRepository
        {
            get
            {
                if (this._pessoaRepository == null)
                    this._pessoaRepository = new PessoaRepository(this._dbSession);

                return this._pessoaRepository;
            }
        }

        public IPessoaFisicaRepository PessoaFisicaRepository
        {
            get
            {
                if (this._pessoaFisicaRepository == null)
                    this._pessoaFisicaRepository = new PessoaFisicaRepository(this._dbSession);

                return this._pessoaFisicaRepository;
            }
        }

        public IPessoaJuridicaRepository PessoaJuridicaRepository
        {
            get
            {
                if (this._pessoaJuridicaRepository == null)
                    this._pessoaJuridicaRepository = new PessoaJuridicaRepository(this._dbSession);

                return this._pessoaJuridicaRepository;
            }
        }

        public IUsuarioRepository UsuarioRepository
        {
            get
            {
                if (this._usuarioRepository == null)
                    this._usuarioRepository = new UsuarioRepository(this._dbSession);

                return this._usuarioRepository;
            }
        }
    }
}