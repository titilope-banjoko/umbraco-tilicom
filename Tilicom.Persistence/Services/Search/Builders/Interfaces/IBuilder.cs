namespace Tilicom.Persistence.Services.Search.Builders.Interfaces
{
    internal interface IBuilder<out T>
    {
        T Build();
    }
}
