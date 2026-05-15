using AutoMapper;
using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Handlers.Commands.FacebookPageHandlers
{
    public class UpdateFacebookPageHandler
        : IRequestHandler<UpdateFacebookPageCommand, ResponseDto<FacebookPageGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateFacebookPageHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDto<FacebookPageGetDto>> Handle(
            UpdateFacebookPageCommand request,
            CancellationToken cancellationToken
        )
        {
            var page = await _unitOfWork.FacebookPages.GetItemWithExs(p => p.Id == request.Id);
            if (page == null)
                return new ResponseDto<FacebookPageGetDto>
                {
                    IsSuccess = false,
                    Message = "Facebook page not found",
                    StatusCode = 404,
                };

            _mapper.Map(request, page);
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<FacebookPageGetDto>
            {
                IsSuccess = true,
                Message = "Facebook page updated successfully",
                Data = _mapper.Map<FacebookPageGetDto>(page),
                StatusCode = 200,
            };
        }
    }
}
