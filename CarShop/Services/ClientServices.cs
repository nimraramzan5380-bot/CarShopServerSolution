using CarShopSharedLibrary.Models;
using CarShopSharedLibrary.Contracts;
using CarShopSharedLibrary.Responses


namespace CarShop.Services
{
    public class ClientServices(HttpClient httpClient):Iproduct
    {
        private const string BaseUrl = "api/product";

        private static string SerializedObj(object modelObject) => JsonSerializer.Serialize(modelObject, JsonOptions());

        private static  T deserializeJsonString<T>(string jsonString) => JsonSerializer.Deserialize<T>(jsonString, JsonOptions())!;

        private static stringContent GenerateStringContent(string serialiazedObj) => new(serialiazedObj, System.Text.Encoding.UTF8, "application/json");

        private static IEnumerable<T> DesserializeJsonStringList<T>(string jsonString) => JsonSerializer.Deserialize<IEnumerable<T>>(jsonString, JsonOptions())!;)
        private static JsonSerializerOptions JsonOptions()
            {
            return new JsonSerializerOptions
            {
            AllowTrailingCommas = true,
                propertyNameCaseInsensitive = true,
                ProperNameNamingPolicy = JsonNamingPolicy.CamelCase
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
        };
        }
        public Task<ServiceResponse> AddProduct(Products model)
        {
            throw new NotImplementedException();
        }
        public Task<List<Product>> GetProducts(bool featuredProducts)
        {
            throw new NotImplementedException();
        }
    }
}
