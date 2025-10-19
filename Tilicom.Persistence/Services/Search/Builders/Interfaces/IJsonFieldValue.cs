namespace Tilicom.Persistence.Services.Search.Builders.Interfaces
{
    internal interface IJsonFieldValue : IExpectJsonFieldValue
    {
        IBuilder<string> NoMoreValues();
    }
}
