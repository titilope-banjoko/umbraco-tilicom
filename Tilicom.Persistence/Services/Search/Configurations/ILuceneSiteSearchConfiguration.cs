using Examine.Search;

using Lucene.Net.Analysis;
using Lucene.Net.Util;

using Tilicom.Persistence.Services.Search.Contracts;

namespace Tilicom.Persistence.Services.Search.Configurations
{
    public interface ILuceneSiteSearchConfiguration : ISiteSearchConfiguration
    {
        string FolderName { get; }
        LuceneVersion LuceneVersion { get; }
        Analyzer Analyzer { get; }
        string[] SearchableDocumentTypes { get; }
        string[] JsonSearchableFields { get; }
        string CombinedSearchFieldName { get; }
        ISearchHighlightConfiguration HighlightConfiguration { get; }
        BooleanOperation DefaultSearchOperation { get; }
    }
}
