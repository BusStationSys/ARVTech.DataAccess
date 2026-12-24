namespace ARVTech.DataAccess.CQRS.Commands.TabFoot
{
    public class CompeticaoCommand : BaseCommand
    {
        public override string CommandTextCreate()
        {
            return "UspInserirCompeticao";
        }

        public override string CommandTextDelete()
        {
            return "UspExcluirCompeticaoPorId";
        }

        public override string CommandTextUpdate()
        {
            return "UspAtualizarCompeticao";
        }
    }
}