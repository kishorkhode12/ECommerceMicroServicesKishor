
namespace Catalog.API.Products.GetProductById
{
    public record GetProductByCategoryQuery(string category) : IQuery<GetProductByCategoryResult>;

    public record GetProductByCategoryResult(IEnumerable<Product> Products);
    public class GetProductByCategoryQueryHandler(IDocumentSession documentSession, ILogger<GetProductByCategoryQueryHandler> logger) :
        IQueryHandler<GetProductByCategoryQuery, GetProductByCategoryResult>
    {
        public async Task<GetProductByCategoryResult> Handle(GetProductByCategoryQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling GetProductByCategoryQuery with {@Query}", query);
            var products = await documentSession.Query<Product>()
                .Where(p => p.Category.Contains(query.category))
                .ToListAsync(cancellationToken);
            if(products is null || !products.Any())
            {
                throw new ProductNotFoundException();
            }

            return new GetProductByCategoryResult(products);
        }
    }
}
