namespace Tilicom.Persistence.Services.Search.Models
{
    public class SearchResultsPerPageViewModel
    {
        public SearchResultsPerPageViewModel()
        {
            Items = new List<SearchResultsItemViewModel>();
        }

        public long TotalResults { get; set; }
        public List<SearchResultsItemViewModel> Items { get; set; }
    }
}
