

namespace Catalog.API.Products.CreateProduct
{
    public record CreateProductCommand (string Name, List<string> Category, string Description, string ImageFile , decimal Price)
        : ICommand<CreateproductResult>;

    public record CreateproductResult(Guid Id);

    internal class CreateProductCommandHandler(IDocumentSession documentSession) : 
        ICommandHandler<CreateProductCommand, CreateproductResult>
    {
        public async Task<CreateproductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = command.Name,
                Description = command.Description,
                ImageFile = command.ImageFile,
                Price = command.Price,
                Category = command.Category,
            };

            //save
            documentSession.Store(product);
            await documentSession.SaveChangesAsync(cancellationToken);
            //return 

            return new CreateproductResult(product.Id);

        }
    }
}
