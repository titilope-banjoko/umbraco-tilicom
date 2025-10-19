using Umbraco.Extensions;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.Services.Search.Contracts;
using Tilicom.Persistence.Services.Search.Factories.Contracts;
using Tilicom.Persistence.Services.Search.Models;

namespace Tilicom.Persistence.Services.Search.Factories
{
    internal sealed class SearchResultsPerPageViewModelFactory : ISearchResultsPerPageViewModelFactory
    {
        private readonly ISearchHighlightService _searchHighlightService;
        private readonly INodeUrlProvider _nodeUrlProvider;

        public SearchResultsPerPageViewModelFactory(
            ISearchHighlightService searchHighlightService,
            INodeUrlProvider nodeUrlProvider)
        {
            _searchHighlightService = searchHighlightService.ThrowIfNull();
            _nodeUrlProvider = nodeUrlProvider.ThrowIfNull();
        }

        public SearchResultsPerPageViewModel CreateViewModel(
            IReadOnlyList<SearchResultItem> items,
            long totalResults,
            SearchTerm searchTerm)
        {
            _ = items.ThrowIfNull();
            _ = totalResults.ThrowIf(
                    value => value < 0,
                    () => new ArgumentException("Could not create search results per page, the total results has negative value."));
            _ = searchTerm.ThrowIfNull();

            return new SearchResultsPerPageViewModel
            {
                Items = Create(items, searchTerm),
                TotalResults = totalResults
            };
        }

        private static string GetTitle(IPage? content)
        {
            if (content is null) return string.Empty;
            if (content is not IPage page) return content.Name;
            if (!string.IsNullOrEmpty(page.PageTitle)) return page.PageTitle;

            return content.Name;
        }

        private List<SearchResultsItemViewModel> Create(IReadOnlyList<SearchResultItem> items, SearchTerm searchTerm)
        {
            return items
                .Select(Create(searchTerm))
                .ToList();
        }

        private Func<SearchResultItem, SearchResultsItemViewModel> Create(SearchTerm searchTerm)
            => item => new SearchResultsItemViewModel
            {
                Title = GetTitle(item.Content),
                Text = GetHighlight(item, searchTerm),
                Url = item.Content is not null ? _nodeUrlProvider.GetPageUrl(item.Content.Key) : string.Empty
            };

        private string GetHighlight(SearchResultItem item, SearchTerm searchTerm)
        {
            if (item.SearchResult is null) return string.Empty;
            var highlight = _searchHighlightService.GetHighlight(searchTerm, item.SearchResult);
            return highlight != null ? highlight : string.Empty;
        }
    }
}
