using CarShopServer.Data;
using CarShopSharedLibrary.Contracts;
using CarShopSharedLibrary.Models;
using CarShopSharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;

namespace CarShopServer.Repositories
{
    public class ProductRepositories : Iproduct
    {
        private readonly AppdbContest appDbContest;

        public ProductRepositories(AppdbContest appdbContest)
        {
         this.appDbContest = appdbContest;
        }
        public async Task<ServiceResponse> AddProducts(Products models)
        {
            if (models == null)
            {
                return new ServiceResponse(false, "Product model is null.");
            }
            var nameCheckResponse = await CheckName(models.Name);
            if (!nameCheckResponse.Flag)
            {
                return nameCheckResponse;
            }
            appDbContest.Products.Add(models);
            await appDbContest.SaveChangesAsync();
            return new ServiceResponse(true, "Product added successfully.");
        }
        private async Task<ServiceResponse> CheckName(string name)
        {
            var existingProduct = await appDbContest.Products
                .FirstOrDefaultAsync(p => p.Name.ToLower() == name.ToLower());

            if (existingProduct != null)
            {
                return new ServiceResponse(false, "A product with the same name already exists.");
            }

            return new ServiceResponse(true, "Product name is unique.");
        }
        public async Task<List<Products>> GetAllProducts(bool featuredProducts)
        {
            if (featuredProducts)
            {
                return await appDbContest.Products
                    .Where(p => p.featured)
                    .ToListAsync();
            }

            return await appDbContest.Products.ToListAsync();
        }

    }
}