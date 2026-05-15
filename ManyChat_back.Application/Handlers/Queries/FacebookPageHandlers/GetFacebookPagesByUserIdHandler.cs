using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.FacebookPageQueries;
using MediatR;

namespace ManyChat_back.Application.Handlers.Queries.FacebookPageHandlers
{
    public class GetFacebookPagesByUserIdHandler
        : IRequestHandler<GetFacebookPagesByUserIdQuery, ResponseDto<List<FacebookPageGetDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetFacebookPagesByUserIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDto<List<FacebookPageGetDto>>> Handle(
            GetFacebookPagesByUserIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var getUser = await _unitOfWork.Users.GetItemWithExs(
                e => e.Id == request.UserId,
                ["MainClient"]
            );
            if (getUser == null || getUser.MainClient == null)
            {
                return new ResponseDto<List<FacebookPageGetDto>>
                {
                    IsSuccess = false,
                    Message = "User not found",
                    Data = null,
                    StatusCode = 404,
                };
            }

            var pages = await _unitOfWork.FacebookPages.GetItemsWithExs(
                p => p.MainClientId == getUser.MainClient.Id,
                new[] { "Subscribers", "Messages" }
            );

            if (pages == null || !pages.Any())
                return new ResponseDto<List<FacebookPageGetDto>>
                {
                    IsSuccess = true,
                    Message = "No Facebook pages found for this user",
                    Data = new List<FacebookPageGetDto>(),
                    StatusCode = 200,
                };

            var dtos = _mapper.Map<List<FacebookPageGetDto>>(pages);
            return new ResponseDto<List<FacebookPageGetDto>>
            {
                IsSuccess = true,
                Message = "Facebook pages retrieved successfully",
                Data = dtos,
                StatusCode = 200,
            };
        }
    }
}
