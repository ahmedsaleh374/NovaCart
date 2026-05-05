using AutoMapper;
using Discount.Application.Commands;
using Discount.Core.Repositories;
using Discount.Grpc.Protos;
using Grpc.Core;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discount.Application.Handlers.Commands
{
    public class DeleteDiscountCommandHandler
        (IDiscountRepository discountRepository, ILogger<DeleteDiscountCommandHandler> logger)
        : IRequestHandler<DeleteDiscountCommand, bool>
    {
        public async Task<bool> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
        {
            var isDeleted = await discountRepository.DeleteDiscount(request.ProductName);
            if (!isDeleted) 
            {
                logger.LogWarning($"Failed to delete discount for {request.ProductName}");
                throw new RpcException(new Status(StatusCode.NotFound,$"Discount for product '{request.ProductName}' not found"));
            }

            logger.LogInformation($"Update discount for {request.ProductName} Successfully");
            return true;

            #region abanob version  
            // var Deleted = await discountRepository.DeleteDiscount(request.ProductName);
            // return Deleted;
            #endregion
        }
    }
}
