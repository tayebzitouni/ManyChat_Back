using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.PostsCommandes
{
    public class UpdatePostCommand : IRequest<ResponseDto<PostGetDto>>
    {
        public PostUpdateDto Post { get; set; } = null!;
    }
}
