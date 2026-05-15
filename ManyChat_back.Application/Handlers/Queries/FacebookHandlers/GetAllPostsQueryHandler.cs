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
    //public class GetAllPostsQueryHandler : IRequestHandler<getallp, ResponseDto<ResultPagination<IEnumerable<PostGetDto>>>>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IMapper _mapper;
    //    private readonly ILogger<GetAllPostsQueryHandler> _logger;

    //    public GetAllPostsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllPostsQueryHandler> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _mapper = mapper;
    //        _logger = logger;
    //    }

    //    public async Task<ResponseDto<ResultPagination<IEnumerable<PostGetDto>>>> Handle(GetAllPostsQuery request, CancellationToken cancellationToken)
    //    {
    //        try
    //        {
    //            var query = await _unitOfWork.Posts.GetItemsWithExs(null);
    //            //if (request.MainClientId.HasValue)
    //            //    query = query.Where(p => p.MainClientId == request.MainClientId.Value).ToList();

    //            var totalCount = query.Count();
    //            var pagedPosts = query
    //                .Skip((request.PageNumber - 1) * request.PageSize)
    //                .Take(request.PageSize)
    //                .ToList();

    //            var dto = _mapper.Map<IEnumerable<PostGetDto>>(pagedPosts);

    //            return new ResponseDto<ResultPagination<IEnumerable<PostGetDto>>>
    //            {
    //                IsSuccess = true,
    //                StatusCode = 200,
    //                Data = new ResultPagination<IEnumerable<PostGetDto>>
    //                {
    //                    Data = dto,
    //                    TotalCount = totalCount,
    //                    Page = request.PageNumber,  
    //                    PageSize = request.PageSize
    //                },



    //                Message = "Posts fetched successfully"
    //            };
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error fetching posts");
    //            return new ResponseDto<ResultPagination<IEnumerable<PostGetDto>>> { IsSuccess = false, Message = "Error fetching posts", StatusCode = 500 };
    //        }
    //    }
    //}
}
