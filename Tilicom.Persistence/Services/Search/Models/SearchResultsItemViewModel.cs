namespace Tilicom.Persistence.Services.Search.Models
{
    public class SearchResultsItemViewModel
    {
        public SearchResultsItemViewModel()
        {
            Title = string.Empty;
            Text = string.Empty;
            Url = string.Empty;
        }

        public string Title { get; set; }
        public string Text { get; set; }
        public string Url { get; set; }
    }
}
