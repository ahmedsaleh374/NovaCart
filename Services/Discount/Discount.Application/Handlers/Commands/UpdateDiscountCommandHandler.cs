using AutoMapper;
using Discount.Application.Commands;
using Discount.Core.Entities;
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
    public class UpdateDiscountCommandHandler
        (IDiscountRepository discountRepository, ILogger<UpdateDiscountCommandHandler> logger, IMapper mapper)
        : IRequestHandler<UpdateDiscountCommand, CouponModel>
    {
        public async Task<CouponModel> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
        {
            var coupon = mapper.Map<Coupon>(request);
            var isUpdated = await discountRepository.UpdateDiscount(coupon);
            if (!isUpdated) 
            {
                logger.LogWarning($"Failed to update discount for {request.ProductName}");
                throw new RpcException(new Status(StatusCode.FailedPrecondition, $"Cannot update discount for product {request.ProductName}"));
            }
            var couponModel = mapper.Map<CouponModel>(coupon);
            logger.LogInformation($"Update discount for {request.ProductName} Successfully");
            return couponModel;

            #region abanob version   
            //var coupon = mapper.Map<Coupon>(request);
            //await discountRepository.UpdateDiscount(coupon);
            //var couponModel = mapper.Map<CouponModel>(coupon);
            //return couponModel;
            #endregion
        }
    }
}
