using ManyChat_back.Application.Commands.DiscountCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.DiscountHandlers
{
    public class DeleteDiscountCommandHandler : IRequestHandler<DeleteDiscountCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDiscountCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseDto<string>> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Discounts.GetItemWithExs(x => x.Id == request.Id, new[] { "Plan" });

            if (entity == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Discount not found",
                    StatusCode = 404
                };
            }

            _unitOfWork.Discounts.DeleteItem(entity);
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Discount deleted successfully",
                StatusCode = 200
            };
        }
    }
}
