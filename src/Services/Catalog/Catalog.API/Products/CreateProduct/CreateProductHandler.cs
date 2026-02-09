using BuildingBlocks.CQRS;
using Catalog.API.Models;
using Marten;
using MediatR;

namespace Catalog.API.Products.CreateProduct
{

    public record CreateProductCommand(
        string Name,
        string Description,
        decimal Price,
        List<string> Category,
      string ImageFile) : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);
    public class CreateProductCommandHandler(IDocumentSession session)
        : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            //create product logic here
            var product= new Product
            {
                Id = Guid.NewGuid(),
                Name = command.Name,
                Description = command.Description,
                Price = command.Price,
                Category =command.Category,
                ImageFile = command.ImageFile,
            };
            //save to db
            session.Store(product);
            await session.SaveChangesAsync(cancellationToken);
            //return result

            return new CreateProductResult(product.Id);
        }
    }
}
