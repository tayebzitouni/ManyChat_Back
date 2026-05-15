using ManyChat_back.Application.Commands.PlanCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.PlanHandlers
{
    public class DeletePlanHandler : IRequestHandler<DeletePlanCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeletePlanHandler> _logger;

        public DeletePlanHandler(IUnitOfWork unitOfWork, ILogger<DeletePlanHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(DeletePlanCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Plans.GetItemWithExs(p => p.Id == request.Id);

            if (entity == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Plan not found",
                    StatusCode = 404
                };
            }

            _unitOfWork.Plans.DeleteItem(entity);
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Plan deleted successfully",
                StatusCode = 200
            };
        }
    }
}
