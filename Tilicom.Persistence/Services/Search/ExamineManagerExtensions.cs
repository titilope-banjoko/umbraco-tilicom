using Examine;

namespace Tilicom.Persistence.Services.Search
{
    public static class ExamineManagerExtensions
    {
        public static ISearcher GetSearcherFromIndexName(this IExamineManager examineManager, string indexName)
        {
            var index = examineManager.GetIndex(indexName);

            return index.Searcher;
        }

        public static IIndex GetIndex(this IExamineManager examineManager, string indexName)
        {
            if (!examineManager.TryGetIndex(indexName, out IIndex index))
            {
                throw new ArgumentException($"Could not find index by name '{indexName}'.");
            }

            return index;
        }
    }
}
