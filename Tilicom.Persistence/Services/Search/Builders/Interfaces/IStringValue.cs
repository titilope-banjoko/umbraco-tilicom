namespace Tilicom.Persistence.Services.Search.Builders.Interfaces
{
    internal interface IStringValue : IExpectStringValue
    {
        IBuilder<string> NoMoreValues();
    }
}
