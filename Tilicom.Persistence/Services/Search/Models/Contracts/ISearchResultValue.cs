namespace Tilicom.Persistence.Services.Search.Models.Contracts
{
    public interface ISearchResultValue
    {
        string GetValue(string fieldAlias);
    }
}
