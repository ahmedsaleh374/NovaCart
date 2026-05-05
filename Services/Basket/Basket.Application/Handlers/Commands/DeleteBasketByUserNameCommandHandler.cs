using Basket.Application.Commands;
using Basket.Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basket.Application.Handlers.Commands
{
    public class DeleteBasketByUserNameCommandHandler(IBasketRepository basketRepository)
        : IRequestHandler<DeleteBasketByUserNameCommand, bool>
    {
        public async Task<bool> Handle(DeleteBasketByUserNameCommand request, CancellationToken cancellationToken)
        {
           return await basketRepository.DeleteBasket(request.UserName);
           
        }
    }
}
