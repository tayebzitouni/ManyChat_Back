using ManyChat_back.Application.Commands.BroadcastCommand;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.BroadcastCommandHandlers
{
    //public class CreateBroadcastCommandHandler : IRequestHandler<CreateBroadcastCommand, StatusOperation<bool>>
    //{
    //    private readonly IBroadcastService _broadcastService;
    //    private readonly IUnitOfWork _uow;
    //    private readonly ILogger<CreateBroadcastCommandHandler> _logger;

    //    public CreateBroadcastCommandHandler(IBroadcastService broadcastService, IUnitOfWork uow, ILogger<CreateBroadcastCommandHandler> logger)
    //    {
    //        _broadcastService = broadcastService;
    //        _uow = uow;
    //        _logger = logger;
    //    }

        //    public async Task<StatusOperation<bool>> Handle(CreateBroadcastCommand request, CancellationToken cancellationToken)
        //    {
        //        try
        //        {
        //            var broadcast = new Core.Entities.Broadcast
        //            {
        //                PageId = request.PageId,
        //                Message = request.MessageContent,
        //                PublishAt = request.PublishAt,
        //                Status = request.PublishAt == null ? "Publishing" : "Scheduled"
        //            };

        //            await _uow.Broadcasts.CreateItemAsync(broadcast);
        //            await _uow.SaveChangesAsync();

        //            // If publish now
        //            if (request.PublishAt == null)
        //            {
        //                _ = Task.Run(async () =>
        //                {
        //                    await _broadcastService.SendBroadcastAsync(request.PageId, request.MessageContent);
        //                });
        //            }

        //            return new StatusOperation<bool>
        //            {
        //                IsSuccess = true,
        //                Message = request.PublishAt == null
        //                    ? "Broadcast sent immediately."
        //                    : "Broadcast scheduled successfully.",
        //                Data = true
        //            };
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "Error while creating broadcast.");
        //            return new StatusOperation<bool>
        //            {
        //                IsSuccess = false,
        //                Message = "An error occurred while processing the broadcast."
        //            };
        //        }
        //    }
        // }

        public class CreateBroadcastCommandHandler : IRequestHandler<CreateBroadcastCommand, StatusOperation<bool>>
        {
            private readonly IBroadcastService _broadcastService;
            private readonly IUnitOfWork _uow;
            private readonly ILogger<CreateBroadcastCommandHandler> _logger;

            public CreateBroadcastCommandHandler(
                IBroadcastService broadcastService,
                IUnitOfWork uow,
                ILogger<CreateBroadcastCommandHandler> logger)
            {
                _broadcastService = broadcastService;
                _uow = uow;
                _logger = logger;
            }

            public async Task<StatusOperation<bool>> Handle(CreateBroadcastCommand request, CancellationToken cancellationToken)
            {
                try
                {
                    // 🗂️ إنشاء سجل البث
                    var broadcast = new Core.Entities.Broadcast
                    {
                        PageId = request.PageId,
                        Message = request.MessageContent,
                        PublishAt = request.PublishAt,
                        Status = request.PublishAt == null ? "Publishing" : "Scheduled"
                    };

                    await _uow.Broadcasts.CreateItemAsync(broadcast);
                    await _uow.SaveChangesAsync();

                    // 🚀 في حال البث الفوري
                    if (request.PublishAt == null)
                    {
                        _ = Task.Run(async () =>
                        {
                            await _broadcastService.SendBroadcastAsync(
                                request.PageId,
                                request.MessageContent,
                                request.SendToRecentInteractions // ✅ نمرر القيمة الجديدة هنا
                            );
                        });
                    }

                    return new StatusOperation<bool>
                    {
                        IsSuccess = true,
                        Message = request.PublishAt == null
                            ? "Broadcast sent immediately."
                            : "Broadcast scheduled successfully.",
                        Data = true
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while creating broadcast.");
                    return new StatusOperation<bool>
                    {
                        IsSuccess = false,
                        Message = "An error occurred while processing the broadcast."
                    };
                }
            }
        }
    }



