using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.facebook_Queries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Queries.FacebookHandlers
{
    public class GetPostByIdQueryHandler : IRequestHandler<GetPostByIdQuery, ResponseDto<PostGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPostByIdQueryHandler> _logger;

        public GetPostByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetPostByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<PostGetDto>> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var post = await _unitOfWork.Posts.GetItemWithExs(p => p.Id == request.Id);
                if (post == null)
                    return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Post not found", StatusCode = 404 };

                return new ResponseDto<PostGetDto>
                {
                    IsSuccess = true,
                    Message = "Post retrieved successfully",
                    StatusCode = 200,
                    Data = _mapper.Map<PostGetDto>(post)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving post");
                return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Error retrieving post", StatusCode = 500 };
            }
        }
    }
}
