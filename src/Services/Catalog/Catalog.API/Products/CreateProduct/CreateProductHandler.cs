using MediatR;

namespace Catalog.API.Products.CreateProduct
{

    public record CreateProductCommand(
        string Name,
        string Description,
        decimal Price,
        int Stock) : IRequest<CreateProductResult>;
    public record CreateProductResult(Guid Id);
    internal class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, CreateProductResult>
    {
        public Task<CreateProductResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var productId = Guid.NewGuid();
            // Logic to create the product
            return Task.FromResult(new CreateProductResult(productId));
        }
    }
}
