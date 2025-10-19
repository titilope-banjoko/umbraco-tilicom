namespace Tilicom.Persistence.Services.Search.Contracts
{
    public interface ISiteSearchConfiguration
    {
        string IndexName { get; }
        string[] SearchFields { get; }
    }
}
