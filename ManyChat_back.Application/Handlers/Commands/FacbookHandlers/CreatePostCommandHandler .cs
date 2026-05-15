using AutoMapper;
using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Commands.PostsCommandes;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    //public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, ResponseDto<PostGetDto>>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IMapper _mapper;
    //    private readonly ILogger<CreatePostCommandHandler> _logger;

    //    public CreatePostCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreatePostCommandHandler> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _mapper = mapper;
    //        _logger = logger;
    //    }

    //    public async Task<ResponseDto<PostGetDto>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    //    {
    //        try
    //        {
    //            //var mainClient = await _unitOfWork.MainClients.GetItemWithExs(c => c.Id == request.Post.MainClientId);
    //            //if (mainClient == null)
    //            //    return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Main client not found", StatusCode = 404 };

    //            var post = _mapper.Map<Post>(request.Post);
    //            var result = await _unitOfWork.Posts.CreateItemAsync(post);
    //            if (!result.IsSuccess)
    //                return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Failed to create post", StatusCode = 500 };

    //            await _unitOfWork.SaveChangesAsync();

    //            return new ResponseDto<PostGetDto>
    //            {
    //                IsSuccess = true,
    //                Message = "Post created successfully",
    //                StatusCode = 201,
    //                Data = _mapper.Map<PostGetDto>(post)
    //            };
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error creating post");
    //            return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Error creating post", StatusCode = 500 };
    //        }
    //    }
    //}
}
