using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Handlers.Commands.FacebookPageHandlers
{
    public class DeleteFacebookPageHandler : IRequestHandler<DeleteFacebookPageCommand, ResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteFacebookPageHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseDto> Handle(
            DeleteFacebookPageCommand request,
            CancellationToken cancellationToken
        )
        {
            var page = await _unitOfWork.FacebookPages.GetItemWithExs(p => p.Id == request.Id);
            if (page == null)
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Facebook page not found",
                    StatusCode = 404,
                };

            var deleted = _unitOfWork.FacebookPages.DeleteItem(page);
            if (!deleted.IsSuccess)
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = deleted.Message,
                    StatusCode = 400,
                };

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto
            {
                IsSuccess = true,
                Message = "Facebook page deleted successfully",
                StatusCode = 200,
            };
        }
    }
}
