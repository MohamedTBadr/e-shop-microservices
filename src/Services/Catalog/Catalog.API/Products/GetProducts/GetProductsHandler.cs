using BuildingBlocks.CQRS;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Products.GetProducts
{

    public record GetProductsQuery():IQuery<GetProductsResponse>;
    public record GetProductsResult(IEnumerable<Product> Products);
    internal class GetProductsQueryHandler(IDocumentSession session ,ILogger<GetProductsQueryHandler> logger)
        : IQueryHandler<GetProductsQuery, GetProductsResponse>
    {
        public async Task<GetProductsResponse> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
           logger.LogInformation("Handling GetProductsQuery");
            var products = session.Query<Product>().ToList();
            logger.LogInformation("Retrieved {Count} products from the database", products.Count);
            return new GetProductsResponse(products);
        }
    }
}
