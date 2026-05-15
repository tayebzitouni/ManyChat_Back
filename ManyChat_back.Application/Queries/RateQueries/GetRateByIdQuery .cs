using ManyChat_back.Application.DTOS.RateDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Queries.RateQueries
{
    public class GetRateByIdQuery : IRequest<ResponseDto<RateGetDto>>
    {
        public int Id { get; set; }
    }
}
