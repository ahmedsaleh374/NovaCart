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
    public class CreateDiscountCommandHandler
        (IDiscountRepository discountRepository, ILogger<CreateDiscountCommandHandler> logger, IMapper mapper)
        : IRequestHandler<CreateDiscountCommand, CouponModel>
    {
        public async Task<CouponModel> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            #region Manul Version 
            //var coupon = await discountRepository.CreateDiscount(new Core.Entities.Coupon 
            //{
            //    ProductName = request.ProductName,
            //    Description = request.Description,
            //    Amount = request.Amount,
            //});

            //var couponModel = mapper.Map<CouponModel>(coupon);
            //logger.LogInformation($"create discount for {request.ProductName} Successfully");
            //return couponModel; 
            #endregion

            var coupon = mapper.Map<Coupon>(request);
            var isCreated = await discountRepository.CreateDiscount(coupon);
            if (!isCreated)
            {
                logger.LogWarning($"Failed to create discount for {request.ProductName}");
                throw new RpcException(new Status(StatusCode.FailedPrecondition, $"Cannot create discount for product {request.ProductName}"));
            }
            var couponModel = mapper.Map<CouponModel>(coupon);
            logger.LogInformation($"create discount for {request.ProductName} Successfully");
            return couponModel;

            #region abanob version   
            //var coupon = mapper.Map<Coupon>(request);
            //await discountRepository.CreateDiscount(coupon);
            //var couponModel = mapper.Map<CouponModel>(coupon);
            //return couponModel;
            #endregion

        }
    }
}
