using Examine;
using Examine.Search;
using Microsoft.Extensions.Logging;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.Services.Search.Contracts;
using Tilicom.Persistence.Services.Search.Extensions;
using Tilicom.Persistence.Services.Search.Factories.Contracts;
using Tilicom.Persistence.Services.Search.Models;
using Tilicom.Persistence.Services.Search.Queries.Contracts;

namespace Tilicom.Persistence.Services.Search
{
    public sealed class SiteSearchService : ISiteSearchService
    {
        private readonly ISearchResultsPerPageViewModelFactory _searchResultsPerPageViewModelFactory;
        private readonly ISearcher _searcher;
        private readonly INodeService _nodeService;
        private readonly ILogger<SiteSearchService> _logger;

        public ISiteSearchConfiguration Configuration { get; }

        public SiteSearchService(ISiteSearchConfiguration siteSearchConfiguration,
            IExamineManager examineManager,
            ISearchResultsPerPageViewModelFactory searchResultsPerPageViewModelFactory,
            INodeService nodeService,
            ILogger<SiteSearchService> logger)
        {
            Configuration = siteSearchConfiguration.ThrowIfNull();
            _searchResultsPerPageViewModelFactory = searchResultsPerPageViewModelFactory.ThrowIfNull();
            _nodeService = nodeService.ThrowIfNull();
            var _examineManager = examineManager.ThrowIfNull();
            _searcher = _examineManager.GetSearcherFromIndexName(Configuration.IndexName);
            _logger = logger.ThrowIfNull();
        }

        public SearchResultsPerPageViewModel? Search(
            ISearchQuery query,
            SearchTerm searchTerm,
            PaginationRequest paginationRequest)
        {
            if (query is null)
            {
                _logger.LogWarning("Could not get search results, the query is null.");

                return null;
            }

            var luceneQuery = _searcher
                                .CreateQuery()
                                .NativeQuery(query.GetQuery());

            var resultsToSkip = (paginationRequest.Page - 1) * paginationRequest.ItemsPerPage;
            var queryOptions = new QueryOptions(resultsToSkip, paginationRequest.ItemsPerPage);
            var searchResults = luceneQuery.Execute(queryOptions);
            var searchResultsPerPage = searchResults.ToSearchResultItems(_nodeService).ToList();

            return _searchResultsPerPageViewModelFactory
                        .CreateViewModel(
                            searchResultsPerPage,
                            searchResults.TotalItemCount,
                            searchTerm);
        }
    }
}
