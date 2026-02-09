
namespace Catalog.API.Products.DeleteProduct
{
        public record DeleteProductCommand(Guid Id) : ICommand<bool>;
    public class DeleteProductCommandHandler(IDocumentSession session , ILogger<DeleteProductCommandHandler> logger) : ICommandHandler<DeleteProductCommand, bool>
    {
        public Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = session.Query<Product>().FirstOrDefault(x => x.Id == request.Id);
            if (product == null) return Task.FromResult(false);

            session.Delete(product);
            return Task.FromResult(true);
        }
    }
}
