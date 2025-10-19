using Examine;
using Examine.Lucene.Providers;
using Lucene.Net.Analysis;
using Lucene.Net.QueryParsers.Classic;
using Lucene.Net.Search;

using Lucene.Net.Search.Highlight;
using Microsoft.Extensions.Logging;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Configurations;
using Tilicom.Persistence.Services.Search.Contracts;
using Tilicom.Persistence.Services.Search.Models;
using Tilicom.Persistence.Services.Search.Models.Contracts;
using Tilicom.Persistence.Services.Search.Queries;

namespace Tilicom.Persistence.Services.Search
{
    public sealed class SearchHighlightService : ISearchHighlightService
    {
        private readonly IExamineManager _examineManager;
        private readonly ILuceneSiteSearchConfiguration _configuration;
        private readonly ILogger<SearchHighlightService> _logger;

        public SearchHighlightService(
            ILuceneSiteSearchConfiguration siteSearchConfiguration,
            IExamineManager examineManager,
            ILogger<SearchHighlightService> logger)
        {
            _configuration = siteSearchConfiguration.ThrowIfNull();
            _examineManager = examineManager.ThrowIfNull();
            _logger = logger.ThrowIfNull();
        }

        public string GetHighlight(SearchTerm searchTerm, ISearchResultValue searchResult)
        {
            var highlightFieldValue = searchResult?.GetValue(_configuration.CombinedSearchFieldName);
            if (string.IsNullOrWhiteSpace(highlightFieldValue))
            {
                _logger.LogWarning("Could not get search highlight, the highlight field is null or whitespace.");

                return string.Empty;
            }

            var highlighter = GetHighlighter(searchTerm);
            var tokenStream = GetTokenStream(highlightFieldValue);

            return highlighter.GetBestFragments(
                    tokenStream,
                    highlightFieldValue,
                    _configuration.HighlightConfiguration.FragmentsCount,
                    _configuration.HighlightConfiguration.FragmentsSeparator
                );
        }

        private Highlighter GetHighlighter(SearchTerm searchTerm)
        {
            var formatter = GetFormatter();
            var fragmentScorer = GetFragmentScorer(searchTerm);

            return new Highlighter(formatter, fragmentScorer)
            {
                TextFragmenter = new SimpleFragmenter(_configuration.HighlightConfiguration.FragmentSize)
            };
        }

        private TokenStream GetTokenStream(string highlightFieldValue)
            => _configuration
                .Analyzer
                .GetTokenStream(_configuration.CombinedSearchFieldName, new StringReader(highlightFieldValue));

        private SimpleHTMLFormatter GetFormatter()
            => new(
                    $"<{_configuration.HighlightConfiguration.HtmlTag} class='{_configuration.HighlightConfiguration.HtmlTagCssClass}'>",
                    $"</{_configuration.HighlightConfiguration.HtmlTag}>"
                );

        private QueryScorer GetFragmentScorer(SearchTerm searchTerm)
        {
            var indexReader = GetIndexSearcher().IndexReader;

            return new QueryScorer(
                GetLuceneQueryObject(searchTerm)
                .Rewrite(indexReader)
            );
        }

        private Query GetLuceneQueryObject(SearchTerm searchTerm)
        {
            var queryParser = CreateQueryParser();
            var highlightedFieldQuery = new HighlightedFieldQuery(searchTerm, _configuration.CombinedSearchFieldName);

            return queryParser.Parse(highlightedFieldQuery.GetQuery());
        }

        private QueryParser CreateQueryParser()
            => new(
                _configuration.LuceneVersion,
                _configuration.CombinedSearchFieldName,
                _configuration.Analyzer
                )
            {
                MultiTermRewriteMethod = MultiTermQuery.SCORING_BOOLEAN_QUERY_REWRITE
            };

        private IndexSearcher GetIndexSearcher()
        {
            var searcher = _examineManager.GetSearcherFromIndexName(_configuration.IndexName);
            if (searcher is not BaseLuceneSearcher luceneSearcher)
            {
                throw new InvalidOperationException($"Searcher type is not type of BaseLuceneSearcher, current type \"{searcher.GetType()}\".");
            }

            return luceneSearcher
                        .GetSearchContext()
                        .GetSearcher()
                        .IndexSearcher;
        }
    }
}
