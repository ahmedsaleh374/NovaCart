using AutoMapper;
using Catalog.Application.Commands;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers.Commands
{
    public class UpdateProductCommandHandler(IMapper mapper, IProductRepository productRepository)
        : IRequestHandler<UpdateProductCommand, bool>
    {
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var productEntity = await productRepository.UpdateProduct(new Core.Entities.Product()
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                ImageFile = request.ImageFile,
                Price = request.Price,
                Summary = request.Summary,
                Brand = request.Brand,
                Type = request.Type,
            });

            return productEntity;

            #region my Thinking version  to use this should implementation in automapper profile 
            //var productEntity = mapper.Map<Product>(request);
            //var updatedProduct = await productRepository.UpdateProduct(productEntity);
            //return updatedProduct;
            #endregion
        }
    }
}
