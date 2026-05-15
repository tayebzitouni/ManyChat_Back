using ManyChat_back.Application.DTOS.PlanDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.PlanCommands
{
    public class CreatePlanCommand : IRequest<ResponseDto<string>>
    {
        public PlanCreateDto Plan { get; set; }

        public CreatePlanCommand(PlanCreateDto plan)
        {
            Plan = plan;
        }
    }
}
