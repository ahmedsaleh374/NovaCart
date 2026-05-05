using AutoMapper;
using Discount.Application.Queries;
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

namespace Discount.Application.Handlers.Queries
{
    public class GetDiscountQueryHandler
        (IDiscountRepository discountRepository, ILogger<GetDiscountQueryHandler> logger, IMapper mapper)
        : IRequestHandler<GetDiscountQuery, CouponModel>
    {
        public async Task<CouponModel> Handle(GetDiscountQuery request, CancellationToken cancellationToken)
        {
            var coupon = await discountRepository.GetDiscount(request.ProductName);
            if (coupon == null) 
            {
                throw new RpcException
                    (new Status(StatusCode.NotFound,$"The Discount for product:{request.ProductName} is NOT FOUND"));
            }
            var couponModel = mapper.Map<CouponModel>(coupon);
            logger.LogInformation($"the discount for {request.ProductName} is fetched");

            return couponModel;
        }
    }
}
