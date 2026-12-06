using CarShopSharedLibrary.Models;
using CarShopSharedLibrary.Responses;


namespace CarShopSharedLibrary.Contracts
{
    public interface Iproduct
    {
        Task<ServiceResponse> AddProducts(Products models);
        Task<List <Products>> GetAllProducts(bool featuredProducts);
    }
}
