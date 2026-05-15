using AutoMapper;
using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    //public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand, ResponseDto<PostGetDto>>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IMapper _mapper;
    //    private readonly ILogger<UpdatePostCommandHandler> _logger;

    //    public UpdatePostCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdatePostCommandHandler> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _mapper = mapper;
    //        _logger = logger;
    //    }

    //    public async Task<ResponseDto<PostGetDto>> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    //    {
    //        try
    //        {
    //            var post = await _unitOfWork.Posts.GetItemWithExs(p => p.Id == request.PostUpdateDto.Id);
    //            if (post == null)
    //                return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Post not found", StatusCode = 404 };

    //            _mapper.Map(request.PostUpdateDto, post);
    //            post.UpdatedAt = DateTime.UtcNow;

    //            var result = _unitOfWork.Posts.UpdateItem(post);
    //            if (!result.IsSuccess)
    //                return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Failed to update post", StatusCode = 500 };

    //            await _unitOfWork.SaveChangesAsync();

    //            return new ResponseDto<PostGetDto>
    //            {
    //                IsSuccess = true,
    //                Message = "Post updated successfully",
    //                StatusCode = 200,
    //                Data = _mapper.Map<PostGetDto>(post)
    //            };
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error updating post");
    //            return new ResponseDto<PostGetDto> { IsSuccess = false, Message = "Error updating post", StatusCode = 500 };
    //        }
    //    }
    //}
}
