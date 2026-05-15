using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.FacebookPageQueries;
using MediatR;

namespace ManyChat_back.Application.Handlers.Queries.FacebookPageHandlers
{
    public class GetFacebookPageByIdHandler
        : IRequestHandler<GetFacebookPageByIdQuery, ResponseDto<FacebookPageGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        

        public GetFacebookPageByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDto<FacebookPageGetDto>> Handle(
            GetFacebookPageByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var page = await _unitOfWork.FacebookPages.GetItemWithExs(
                p => p.Id == request.Id,
                new[] { "Subscribers", "Messages" }
            );

            if (page == null)
                return new ResponseDto<FacebookPageGetDto>
                {
                    IsSuccess = false,
                    Message = "Facebook page not found",
                    StatusCode = 404,
                };

            var dto = _mapper.Map<FacebookPageGetDto>(page);
            return new ResponseDto<FacebookPageGetDto>
            {
                IsSuccess = true,
                Message = "Facebook page retrieved successfully",
                Data = dto,
                StatusCode = 200,
            };
        }
    }
}
