using CarShopSharedLibrary.Contracts;
using CarShopSharedLibrary.Models;
using CarShopSharedLibrary.Responses;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CarShop.Services
{
    public class ClientServices(HttpClient httpClient) : Iproduct
    {
        private const string BaseUrl = "api/product";

        private static string SerializeObj(object modelObject) =>JsonSerializer.Serialize(modelObject, JsonOptions());

        private static T DeserializeJsonString<T>(string jsonString) => JsonSerializer.Deserialize<T>(jsonString, JsonOptions())!;

        private static StringContent GenerateStringContent(string serializedObj) => new(serializedObj, System.Text.Encoding.UTF8, "application/json");

        private static IList<T> DeserializeJsonStringList<T>(string jsonString) => JsonSerializer.Deserialize<IList<T>>(jsonString, JsonOptions())!;

        private static JsonSerializerOptions JsonOptions()
        {
            return new JsonSerializerOptions
            {
                AllowTrailingCommas = true,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
            };
        }

        public async Task<ServiceResponse> AddProducts(Products model)
        {
            var response = await httpClient.PostAsync(BaseUrl, GenerateStringContent(SerializeObj(model)));
            if (!response.IsSuccessStatusCode)
                return new ServiceResponse(false, "Error occurred. Try again later....!");

            var apiResponse = await response.Content.ReadAsStringAsync();
            return DeserializeJsonString<ServiceResponse>(apiResponse);
        }

        public async Task<List<Products>> GetAllProducts(bool featuredProducts)
        {
            var results = await httpClient.GetAsync($"{BaseUrl}?featured={featuredProducts}");
            if (!results.IsSuccessStatusCode)
                return [];

            var result = await results.Content.ReadAsStringAsync();
            return [.. DeserializeJsonStringList<Products>(result)];
        }
    }
}