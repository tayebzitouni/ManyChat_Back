using AutoMapper;
using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using static ManyChat_back.Core.Types.AllEnums;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    public class SendCustomMessageCommandHandler
        : IRequestHandler<SendCustomMessageCommand, ResponseDto<bool>>
    {
        private readonly ILogger<SendCustomMessageCommandHandler> _logger;
        private readonly IFaceBookService _faceBookService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SendCustomMessageCommandHandler(
            ILogger<SendCustomMessageCommandHandler> logger,
            IFaceBookService faceBookService,
            IUnitOfWork unitOfWork,
            IMapper mapper
        )
        {
            _logger = logger;
            _faceBookService = faceBookService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDto<bool>> Handle(
            SendCustomMessageCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                // Get the page to get access token
                var page = await _unitOfWork.FacebookPages.GetItemWithExs(p =>
                    p.PageId == request.SendCustomMessageDto.PageId
                );

                if (page == null)
                {
                    return new ResponseDto<bool>
                    {
                        IsSuccess = false,
                        Message = "Page not found",
                        StatusCode = 404,
                    };
                }

                // Create SendMessageDto for Facebook API
                var sendMessageDto = new SendMessageDto
                {
                    Recipient = request.SendCustomMessageDto.RecipientId,
                    Messaging_type = "RESPONSE",
                    Message = request.SendCustomMessageDto.Message,
                    PAGE_ID = page.PageId,
                };

                // Save the message to the database
                var messageEntity = new Message
                {
                    SenderId = request.SendCustomMessageDto.SenderId ?? page.PageId,
                    ReceiverId = request.SendCustomMessageDto.RecipientId,
                    Content = request.SendCustomMessageDto.Message,
                    SentAt = DateTime.UtcNow,
                    MessageDirection = MessageDirection.Send,
                    PageId = page.Id,
                };

                var resultMessage = await _unitOfWork.Messages.CreateItemAsync(messageEntity);
                if (!resultMessage.IsSuccess)
                {
                    _logger.LogError("Error saving custom message", resultMessage.Message);
                    return new ResponseDto<bool>
                    {
                        IsSuccess = false,
                        Message = "Error saving message to database",
                        StatusCode = 500,
                    };
                }

                await _unitOfWork.SaveChangesAsync();

                // Send the message via Facebook API
                var res = await _faceBookService.SendMessageAsync(sendMessageDto);
                _logger.LogInformation("Custom message sent: {MessageId}", res.Message_id);

                return new ResponseDto<bool>
                {
                    IsSuccess = true,
                    Message = "Message sent successfully",
                    StatusCode = 200,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending custom message", ex.Message);
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "Error sending custom message",
                    StatusCode = 500,
                };
            }
        }
    }
}
