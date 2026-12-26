namespace ARVTech.DataAccess.Contracts.TabFoot.FiltersQueries
{
    using System.ComponentModel.DataAnnotations;

    public class BaseFilterRequest
    {
        public bool Descending { get; set; }

        [Range(1, 100000, ErrorMessage = "A página deve ficar entre 1 e 100000.")]
        public int PageNumber { get; set; } = 1;

        [Range(1, 200, ErrorMessage = "O tamanho da página deve ficar entre 1 e 200.")]
        public int PageSize { get; set; } = 20;
    }
}