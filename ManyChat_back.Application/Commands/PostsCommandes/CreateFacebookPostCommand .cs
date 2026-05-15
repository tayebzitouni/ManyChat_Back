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
    public class CreateFacebookPostCommand : IRequest<ResponseDto<PostGetDto>>
    {
        public string PageAccessToken { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string? Link { get; set; }
        public int MainClientId { get; set; }
        public int pageid { get; set; }
    }
}
