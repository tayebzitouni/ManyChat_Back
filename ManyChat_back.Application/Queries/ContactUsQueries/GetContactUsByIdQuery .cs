using ManyChat_back.Application.DTOS.ContactUsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Queries.ContactUsQueries
{
    public class GetContactUsByIdQuery : IRequest<ResponseDto<ContactUsGetDto>>
    {
        public int Id { get; set; }
    }
}
