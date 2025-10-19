using Tilicom.Persistence.Services.Search.Models;

namespace Tilicom.Persistence.Services.Search.Builders.Interfaces
{
    internal interface IExpectJsonFieldValue
    {
        IJsonFieldValue WithJsonFieldValue(JsonFieldDataModel value);

        IJsonFieldValue WithJsonFieldsValue(List<JsonFieldDataModel> values);
    }
}
