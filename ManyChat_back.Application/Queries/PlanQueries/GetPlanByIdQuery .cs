using ManyChat_back.Application.DTOS.PlanDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Queries.PlanQueries
{
    public class GetPlanByIdQuery : IRequest<ResponseDto<PlanGetDto>>
    {
        
            public int Id { get; set; } // 👈 Setter required
        
    }
}
