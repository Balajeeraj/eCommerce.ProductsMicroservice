using BusinessLogicLayer.Dto;
using BusinessLogicLayer.ServiceContracts;
using Microsoft.AspNetCore.Routing.Template;

namespace ProductsMicroservice.Api.ApiEndpoints
{
    public static class ProductApiEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/products", async (IProductService productsService) =>
            {
                List<ProductResponse?> products = await productsService.GetProductsAsync();
                return Results.Ok(products);
            });
            endpoints.MapGet("/products/{id:guid}", async (IProductService productsService,Guid ID) =>
            {
                ProductResponse? products = await productsService.GetProductAsync(temp=>temp.ProductId==ID);
                return Results.Ok(products);
            });
            endpoints.MapPost("/products", async (IProductService productsService, ProductAddRequest addRequest) =>
            {
                ProductResponse? products = await productsService.AddProductAsync(addRequest);
                return Results.Ok(products);
            });
            //endpoints.MapPut("/products/{id:guid}", UpdateProductAsync);
            //endpoints.MapDelete("/products/{id:guid}", DeleteProductAsync);
            return endpoints;
        }
    }
}
