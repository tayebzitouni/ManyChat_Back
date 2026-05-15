using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.DTOS.UsersDtos;
using ManyChat_back.Application.Queries.UserQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.UserHandlers
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, ResponseDto<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUserByIdHandler> _logger;

        public GetUserByIdHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetUserByIdHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<UserDto>> Handle(
            GetUserByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.Users.GetItemWithExs(
                e => e.Id == request.UserId
                
            );

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                return new ResponseDto<UserDto>
                {
                    Message = "User not found",
                    IsSuccess = false,
                    StatusCode = 404,
                };
            }

            var userDto = _mapper.Map<UserDto>(user);
            return new ResponseDto<UserDto>
            {
                Message = "User retrieved successfully",
                IsSuccess = true,
                StatusCode = 200,
                Data = userDto,
            };
        }
    }
}
