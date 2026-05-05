using Catalog.Application.Commands;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Specs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Catalog.API.Controllers
{
    public class CatalogController(IMediator mediator , ILogger<CatalogController> logger) 
        : BaseApiController
    {
        [HttpGet]
        [Route("[action]/{id}")]
        [ProducesResponseType(typeof(ProductResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> GetProductById(string id)
        {
            var query = new GetProductByIdQuery(id);
            var result = await mediator.Send(query);
            logger.LogInformation($"product with id {id} is featched succssfully");
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]/{brandName}")]
        [ProducesResponseType(typeof(IList<ProductResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> GetAllProductsByBrand(string brandName)
        {
            var query = new GetAllProductsByBrandQuery(brandName);
            var result = await mediator.Send(query);
            logger.LogInformation($"products with brand Name :{brandName} is featched succssfully");
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]/{name}")]
        [ProducesResponseType(typeof(IList<ProductResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> GetAllProductsByName(string name)
        {
            var query = new GetAllProductsByNameQuery(name);
            var result = await mediator.Send(query);
            logger.LogInformation($"product with {name} is featched ");
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<ProductResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> GetAllProducts()
        {
            var query = new GetAllProductsQuery();
            var result = await mediator.Send(query);
            logger.LogInformation($"products is featched succssfully");
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(Pagination<ProductResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> GetAllProductsWithSpec([FromQuery] CatalogSpecParams catalogSpecParams)
        {
            var query = new GetAllProductsWithSpecsQuery(catalogSpecParams);
            var result = await mediator.Send(query);
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<BrandResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<BrandResponseDto>> GetAllBrands()
        {
            var query = new GetAllBrandsQuery();
            var result = await mediator.Send(query);
            return Ok(result);
        }


        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<TypeResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<TypeResponseDto>> GetAllTypes()
        {
            var query = new GetAllTypesQuery();
            var result = await mediator.Send(query);
            return Ok(result);
        }



        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(ProductResponseDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct([FromBody] CreateProductCommand productCommand)
        {

            var result = await mediator.Send<ProductResponseDto>(productCommand);
            return Ok(result);
        }

        [HttpPut]
        [Route("[action]")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> UpdateProduct([FromBody] UpdateProductCommand productCommand)
        {

            var result = await mediator.Send<bool>(productCommand);
            return Ok(result);
        }

        [HttpDelete]
        [Route("[action]/{id}")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<ProductResponseDto>> DeleteProduct(string id)
        {
            var command = new DeleteProductCommand(id);
            var result = await mediator.Send<bool>(command);
            return Ok(result);
        }
    }
}
