namespace Catalog.API.Products.DeleteProduct
{
        public record DeleteProductRequest(Guid Id);
    public record DeleteProductResponse(Guid Id);
    public class DeleteProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/products/{id}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new DeleteProductCommand(id));
                return result ? Results.Ok(new DeleteProductResponse(id)) : Results.NotFound();
            })
            .WithName("DeleteProduct")
            .Produces<DeleteProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
        }
    }
}
