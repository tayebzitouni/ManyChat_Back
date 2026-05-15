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
    public class FacebookWebhookCommandHandler
        : IRequestHandler<FacebookWebhookCommand, ResponseDto<bool>>
    {
        private readonly ILogger<FacebookWebhookCommandHandler> _logger;
        private readonly IFaceBookService _faceBookService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRedisService<DataSubscriber> _redisService;
        private readonly IMessagingHub _messagingHub;

        public FacebookWebhookCommandHandler(
            ILogger<FacebookWebhookCommandHandler> logger,
            IFaceBookService faceBookService,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IRedisService<DataSubscriber> redisService,
            IMessagingHub messagingHub
        )
        {
            _logger = logger;
            _faceBookService = faceBookService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _redisService = redisService;
            _messagingHub = messagingHub;
        }

        public async Task<ResponseDto<bool>> Handle(
            FacebookWebhookCommand request,
            CancellationToken cancellationToken
        )
        {
            // check on page and subscripers

            try
            {
                var page = await _unitOfWork.FacebookPages.GetItemWithExs(p =>
                    p.PageId == request.WebhookData.Entry[0].Id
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

                // var check if the user  is new user or not
                var result = await _redisService.GetAsync(
                    request.WebhookData.Entry[0].Messaging[0].Sender.Id
                );

                if (result == null)
                {
                    var senderResponse = await _faceBookService.GetSubscriber(
                        page.AccessToken,
                        request.WebhookData.Entry[0].Messaging[0].Sender.Id
                    );

                    if (senderResponse == null)
                    {
                        _logger.LogError(
                            "Error getting subscriber for ID: {SenderId}",
                            request.WebhookData.Entry[0].Messaging[0].Sender.Id
                        );
                        // return new ResponseDto<bool>
                        // {
                        //     IsSuccess = false,
                        //     Message = "Error getting subscriber information",
                        //     StatusCode = 500,
                        // };
                    }
                    // create new user
                    var newUser = new Subscriber
                    {
                        FacebookUserId = request.WebhookData.Entry[0].Messaging[0].Sender.Id,
                        Name = senderResponse.FirstName + " " + senderResponse.LastName,
                        ProfilePicUrl = senderResponse.ProfilePic,
                        PageId = page.Id,
                        IsActive = true,
                        SubscribedAt = DateTime.UtcNow,
                    };
                    var resultSubscriber = await _unitOfWork.Subscribers.CreateItemAsync(newUser);
                    if (!resultSubscriber.IsSuccess)
                    {
                        _logger.LogError(
                            "Error creating subscriber: {Message}",
                            resultSubscriber.Message
                        );
                        throw new Exception(resultSubscriber.Message);
                    }
                    else
                    {
                        await _unitOfWork.SaveChangesAsync();
                        await _redisService.SetAsync(
                            request.WebhookData.Entry[0].Messaging[0].Sender.Id,
                            new DataSubscriber
                            {
                                SubscriberId = newUser.Id,
                                UserSubscriberId = request
                                    .WebhookData
                                    .Entry[0]
                                    .Messaging[0]
                                    .Sender
                                    .Id,
                            },
                            TimeSpan.FromDays(30)
                        );
                    }
                    result = new DataSubscriber
                    {
                        SubscriberId = newUser.Id,
                        UserSubscriberId = request.WebhookData.Entry[0].Messaging[0].Sender.Id,
                    };
                }

                // get  the message type and handle it
                var handleMessageResult = await HandleMessage(
                    request.WebhookData.Entry[0].Messaging,
                    page,
                    result.SubscriberId
                );

                if (!handleMessageResult.IsSuccess)
                {
                    return handleMessageResult;
                }

                return new ResponseDto<bool>
                {
                    IsSuccess = true,
                    Message = "Webhook processed successfully",
                    StatusCode = 200,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Facebook webhook: {Message}", ex.Message);
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "Error handling Facebook webhook",
                    StatusCode = 500,
                };
            }
        }

        private async Task<ResponseDto<bool>> HandleMessage(
            ICollection<FacebookWebhookMessaging> messaging,
            FacebookPage page,
            int subscriberId
        )
        {
            try
            {
                foreach (var message in messaging)
                {
                    if (message.Message != null)
                    {
                        // save the message to the database
                        var messageEntity = new Message
                        {
                            SubscriberId = subscriberId,
                            ReceiverId = page.PageId,
                            Content = message.Message.Text ?? "",
                            SentAt = DateTime.UtcNow,
                            MessageDirection = MessageDirection.Receive,
                            PageId = page.Id,
                        };
                        var resultMessage = await _unitOfWork.Messages.CreateItemAsync(
                            messageEntity
                        );
                        if (!resultMessage.IsSuccess)
                        {
                            _logger.LogError(
                                "Error saving message: {Message}",
                                resultMessage.Message
                            );
                            throw new Exception(resultMessage.Message);
                        }
                        else
                        {
                            // ✅ تحديث آخر تفاعل للمشترك قبل الحفظ النهائي
                            var subscriber = await _unitOfWork.Subscribers.GetItemWithExs(
                                s => s.FacebookUserId == message.Sender.Id && s.PageId == page.Id
                            );
                            if (subscriber != null)
                            {
                                subscriber.LastInteractionAt = DateTime.UtcNow;
                                _unitOfWork.Subscribers.UpdateItem(subscriber);
                            }

                            // 🔹 الآن نحفظ الرسالة + تحديث التفاعل مرة واحدة
                            await _unitOfWork.SaveChangesAsync();


                        }

                        // Send received message to admin with SignalR immediately
                        await _messagingHub.SendMessageToAdminGroup(
                            message.Sender.Id,
                            message.Message.Text ?? "",
                            page.PageId,
                            DateTime.UtcNow
                        );
                        var text = message.Message.Text?.ToLower();

                        var keywordReply = await _unitOfWork.KeywordReplies.GetItemWithExs(k =>
                            k.PageId == page.Id
                            && text != null
                            && text.Contains(k.Keyword.ToLower())
                        );

                        if (keywordReply != null)
                        {
                            // send message to the user
                            var sendMessageDto = new SendMessageDto
                            {
                                Recipient = message.Sender.Id,
                                Messaging_type = "RESPONSE",
                                Message = keywordReply.ReplyText,
                                PAGE_ID = page.PageId,
                            };
                            /*
                            // get page and get employee  to page  if not found  get owner to page
                            **/
                            // save the message to the database
                            var messageEntitySend = new Message
                            {
                                SenderId = page.PageId,
                                ReceiverId = message.Sender.Id,
                                Content = keywordReply.ReplyText,
                                SentAt = DateTime.UtcNow,
                                MessageDirection = MessageDirection.Send,
                                PageId = page.Id,
                            };
                            var resultMessageSend = await _unitOfWork.Messages.CreateItemAsync(
                                messageEntitySend
                            );
                            if (!resultMessageSend.IsSuccess)
                            {
                                _logger.LogError(
                                    "Error saving message: {Message}",
                                    resultMessageSend.Message
                                );
                                throw new Exception(resultMessageSend.Message);
                            }
                            else
                            {
                                await _unitOfWork.SaveChangesAsync();
                            }
                            var res = await _faceBookService.SendMessageAsync(sendMessageDto);

                            _logger.LogInformation("Message sent: {MessageId}", res.Message_id);
                        }
                        else
                        {
                            _logger.LogInformation(
                                "No keyword reply found for message: {Text}",
                                text
                            );

                            // Send default message to user
                            var defaultMessage =
                                "thank you for your message we will get back to you soon";
                            var sendDefaultMessageDto = new SendMessageDto
                            {
                                Recipient = message.Sender.Id,
                                Messaging_type = "RESPONSE",
                                Message = defaultMessage,
                                PAGE_ID = page.PageId,
                            };

                            // Send the message via Facebook API
                            var res = await _faceBookService.SendMessageAsync(
                                sendDefaultMessageDto
                            );

                            _logger.LogInformation(
                                "Default message sent: {MessageId}",
                                res.Message_id
                            );
                        }
                    }
                    




                    else if (message.Postback != null)
                        {
                            // 🔹 تحقق من نوع الـ Postback
                            if (message.Postback.Payload == "USER_ENABLE_NOTIFICATION")
                            {
                                var senderId = message.Sender.Id; // هذا هو notification ID (PSID)
                                var pageId = page.PageId;

                                // تحقق هل المستخدم موجود في قاعدة البيانات
                                var subscriber = await _unitOfWork.Subscribers.GetItemWithExs(
                                    s => s.FacebookUserId == senderId && s.PageId == page.Id
                                );

                                if (subscriber == null)
                                {
                                    subscriber = new Subscriber
                                    {
                                        FacebookUserId = senderId,
                                        PageId = page.Id,
                                        NotificationEnabled = true,
                                        LastInteractionAt = DateTime.UtcNow
                                    };
                                    await _unitOfWork.Subscribers.CreateItemAsync(subscriber);
                                }
                                else
                                {
                                    subscriber.NotificationEnabled = true;
                                    subscriber.LastInteractionAt = DateTime.UtcNow;
                                    _unitOfWork.Subscribers.UpdateItem(subscriber);
                                }

                                await _unitOfWork.SaveChangesAsync();

                                // أرسل رسالة تأكيد للمستخدم
                                var confirmationMessage = new SendMessageDto
                                {
                                    Recipient = senderId,
                                    Messaging_type = "RESPONSE",
                                    Message = "✅ تم تفعيل الإشعارات بنجاح! ستصلك التنبيهات اليومية الآن 🔔",
                                    PAGE_ID = page.PageId
                                };

                                await _faceBookService.SendMessageAsync(confirmationMessage);

                                _logger.LogInformation(
                                    "User {SenderId} enabled notifications for page {PageId}",
                                    senderId,
                                    page.PageId
                                );
                            }


                     
                       
                            else if (message.Postback.Payload == "ENABLE_NOTIFICATIONS")
                            {
                                var senderId = message.Sender.Id;

                                // ✅ Get subscriber or create new
                                var subscriber = await _unitOfWork.Subscribers.GetItemWithExs(
                                    s => s.FacebookUserId == senderId && s.PageId == page.Id
                                );

                                if (subscriber == null)
                                {
                                    subscriber = new Subscriber
                                    {
                                        FacebookUserId = senderId,
                                        PageId = page.Id,
                                        NotificationEnabled = true,
                                        LastInteractionAt = DateTime.UtcNow
                                    };
                                    await _unitOfWork.Subscribers.CreateItemAsync(subscriber);
                                }
                                else
                                {
                                    subscriber.NotificationEnabled = true;
                                    subscriber.LastInteractionAt = DateTime.UtcNow;
                                    _unitOfWork.Subscribers.UpdateItem(subscriber);
                                }

                                await _unitOfWork.SaveChangesAsync();

                                // ✅ Optional: send confirmation to user
                                var confirmationMessage = new SendMessageDto
                                {
                                    Recipient = senderId,
                                    Messaging_type = "RESPONSE",
                                    Message = "✅ Notifications enabled successfully! You will now receive updates.",
                                    PAGE_ID = page.PageId
                                };

                                await _faceBookService.SendMessageAsync(confirmationMessage);

                                _logger.LogInformation(
                                    "User {SenderId} enabled notifications for page {PageId}",
                                    senderId,
                                    page.PageId
                                );
                            }
                        }





                    }
                

                return new ResponseDto<bool>
                {
                    IsSuccess = true,
                    Message = "Messages processed successfully",
                    StatusCode = 200,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling messages: {Message}", ex.Message);
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "Error handling messages",
                    StatusCode = 500,
                };
            }
        }
    }

    public class DataSubscriber
    {
        public int SubscriberId { get; set; }

        public string UserSubscriberId { get; set; }
    }
}

// foreach (var entry in webhookData.Entry)
// {
//     foreach (var messaging in entry.Messaging)
//     {
//         // Log the incoming message
//         _logger.LogInformation(
//             "Received message from {SenderId} to {PageId} at {Timestamp}",
//             messaging.Sender.Id,
//             messaging.Recipient.Id,
//             DateTimeOffset.FromUnixTimeMilliseconds(messaging.Timestamp).UtcDateTime
//         );

//         if (messaging.Message != null)
//         {
//             // Handle regular message
//             _logger.LogInformation(
//                 "Message content: {Text}",
//                 messaging.Message.Text ?? "(no text)"
//             );

//             var res = await SendMessage(
//                 messaging.Sender.Id,
//                 "RESPONSE",
//                 messaging.Message.Text ?? "",
//                 messaging.Recipient.Id
//             );
//             _logger.LogInformation("Message sent: {MessageId}", res.Message_id);
//         }
//         else if (messaging.Postback != null)
//         {
//             // Handle postback
//             _logger.LogInformation(
//                 "Postback received: {Payload}",
//                 messaging.Postback.Payload
//             );
//             // TODO: Implement postback handling logic
//         }
//     }
// }
