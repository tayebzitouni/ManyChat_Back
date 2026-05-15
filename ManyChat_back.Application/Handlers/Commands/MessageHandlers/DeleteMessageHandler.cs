using ManyChat_back.Application.Commands.MessageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.MessageHandlers
{
    public class DeleteMessageHandler : IRequestHandler<DeleteMessageCommand, ResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteMessageHandler> _logger;

        public DeleteMessageHandler(IUnitOfWork unitOfWork, ILogger<DeleteMessageHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto> Handle(
            DeleteMessageCommand request,
            CancellationToken cancellationToken
        )
        {
            var message = await _unitOfWork.Messages.GetItemWithExs(m => m.Id == request.Id);
            if (message == null)
            {
                _logger.LogWarning("Message with ID {Id} not found", request.Id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Message not found",
                    StatusCode = 404,
                };
            }

            var deleted = _unitOfWork.Messages.DeleteItem(message);
            if (!deleted.IsSuccess)
            {
                _logger.LogError("Failed to delete message: {Message}", deleted.Message);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = deleted.Message,
                    StatusCode = 400,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto
            {
                IsSuccess = true,
                Message = "Message deleted successfully",
                StatusCode = 200,
            };
        }
    }
}
