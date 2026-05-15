using ManyChat_back.Application.DTOS.DiscountDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Queries.DiscountQueries
{
    public class GetDiscountByIdQuery : IRequest<ResponseDto<DiscountGetDto>>
    {
        public int Id { get; set; }
    }
}
