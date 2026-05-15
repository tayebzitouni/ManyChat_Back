using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Common.Interfaces;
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
    //public class DeletePostCommandHandler : IRequestHandler<post, ResponseDto<bool>>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly ILogger<DeletePostCommandHandler> _logger;

    //    public DeletePostCommandHandler(IUnitOfWork unitOfWork, ILogger<DeletePostCommandHandler> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _logger = logger;
    //    }

    //    public async Task<ResponseDto<bool>> Handle(DeletePostCommand request, CancellationToken cancellationToken)
    //    {
    //        try
    //        {
    //            var post = await _unitOfWork.Posts.GetItemWithExs(p => p.Id == request.Id);
    //            if (post == null)
    //                return new ResponseDto<bool> { IsSuccess = false, Message = "Post not found", StatusCode = 404 };

    //            var result = _unitOfWork.Posts.DeleteItem(post);
    //            if (!result.IsSuccess)
    //                return new ResponseDto<bool> { IsSuccess = false, Message = "Failed to delete post", StatusCode = 500 };

    //            await _unitOfWork.SaveChangesAsync();

    //            return new ResponseDto<bool> { IsSuccess = true, Message = "Post deleted successfully", StatusCode = 200, Data = true };
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error deleting post");
    //            return new ResponseDto<bool> { IsSuccess = false, Message = "Error deleting post", StatusCode = 500 };
    //        }
    //    }
    //}
}
