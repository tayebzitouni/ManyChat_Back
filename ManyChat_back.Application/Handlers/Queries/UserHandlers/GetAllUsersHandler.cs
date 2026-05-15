using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.UsersDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.UserQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.UserHandlers
{
    public class GetAllUsersHandler
        : IRequestHandler<
            GetAllUsersQuery,
            ResponseDto<ResultPagination<IEnumerable<UserDto>>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllUsersHandler> _logger;

        public GetAllUsersHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllUsersHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<UserDto>>>> Handle(
            GetAllUsersQuery request,
            CancellationToken cancellationToken
        )
        {
            var users = await _unitOfWork.Users.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize,
                includes: new[] { "MainClient" }
            );

            if (users.Data == null || users.Data.Count == 0)
            {
                _logger.LogInformation("No users found");
                return new ResponseDto<ResultPagination<IEnumerable<UserDto>>>
                {
                    Message = "No users found",
                    IsSuccess = false,
                    StatusCode = 404
                };
            }

            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users.Data);
            return new ResponseDto<ResultPagination<IEnumerable<UserDto>>>
            {
                Message = "Users retrieved successfully",
                IsSuccess = true,
                StatusCode = 200,
                Data = new ResultPagination<IEnumerable<UserDto>>
                {
                    Data = userDtos,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = users.TotalCount
                }
            };
        }
    }
}
