

namespace Catalog.API.Products.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResponse>;
    public record GetProductByIdResponse(Guid Id, string Name, decimal Price, string Description);
    public class GetProductByIdCommandHandler (IDocumentSession session, ILogger<GetProductByIdCommandHandler> logger)
        : IQueryHandler<GetProductByIdQuery, GetProductByIdResponse>
    {
        public Task<GetProductByIdResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = session.Query<Product>().FirstOrDefault(x => x.Id == request.Id);
            if (product == null) return Task.FromResult<GetProductByIdResponse>(null);

            var response = new GetProductByIdResponse(
                product.Id,
                product.Name,
                product.Price,
                product.Description
            );
            return Task.FromResult(response);
        }
    }
}
