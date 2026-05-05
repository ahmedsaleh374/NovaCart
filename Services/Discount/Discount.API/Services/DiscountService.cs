using Discount.Application.Commands;
using Discount.Application.Queries;
using Discount.Grpc.Protos;
using Grpc.Core;
using MediatR;

namespace Discount.API.Services
{
    public class DiscountService(IMediator mediator) : DiscountProtoService.DiscountProtoServiceBase
    {
        public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            var query = new GetDiscountQuery(request.Productname);
            var result = await mediator.Send(query);
            return result;
        }

        public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
        {
            var command = new CreateDiscountCommand 
            {
                ProductName =request.Coupon.Productname,
                Description = request.Coupon.Description,
                Amount = request.Coupon.Amount,
            };
            var result = await mediator.Send(command);
            return result;
        }

        public override async Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
        {
            var command = new UpdateDiscountCommand
            {
                ProductName = request.Coupon.Productname,
                Description = request.Coupon.Description,
                Amount = request.Coupon.Amount,
                Id = request.Coupon.Id
            };
            var result = await mediator.Send(command);
            return result;
        }

        public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
        {
            var command = new DeleteDiscountCommand(request.Productname);
            var result = await mediator.Send(command);
            var response = new DeleteDiscountResponse 
            {
                Success = result,
            }; 
            return response;
        }
    }
}
