using AutoMapper;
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
    public class UpdatePlanHandler : IRequestHandler<UpdatePlanCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdatePlanHandler> _logger;

        public UpdatePlanHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdatePlanHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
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

            _mapper.Map(request.Plan, entity);
            _unitOfWork.Plans.UpdateItem(entity);
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Plan updated successfully",
                StatusCode = 200
            };
        }
    }
}
