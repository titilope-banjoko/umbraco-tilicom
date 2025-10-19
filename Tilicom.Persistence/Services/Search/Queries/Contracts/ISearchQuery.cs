namespace Tilicom.Persistence.Services.Search.Queries.Contracts
{
    public interface ISearchQuery
    {
        string GetQuery();

        ISearchQuery AppendQuery(ISearchQuery searchQuery);
    }
}
