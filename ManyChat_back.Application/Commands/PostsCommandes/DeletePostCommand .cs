using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.PostsCommandes
{
    public class DeletePostCommand : IRequest<ResponseDto<bool>>
    {
        public Guid Id { get; set; }
        public string? PageAccessToken { get; set; }
    }
}
