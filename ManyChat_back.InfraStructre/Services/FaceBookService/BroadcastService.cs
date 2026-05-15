using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ManyChat_back.Core.Types.AllEnums;



namespace ManyChat_back.InfraStructre.Services.FaceBookService
{
    public class BroadcastService : IBroadcastService
    {
        private readonly IUnitOfWork _uow;
        private readonly FaceBookService _facebookService;
        private readonly ILogger<BroadcastService> _logger;

        public BroadcastService(IUnitOfWork uow, FaceBookService facebookService, ILogger<BroadcastService> logger)
        {
            _uow = uow;
            _facebookService = facebookService;
            _logger = logger;
        }

        public async Task SendBroadcastAsync(int pageId, string messageContent, bool sendToRecentInteractions = false)
        {
            var page = await _uow.FacebookPages.GetItemWithExs(p => p.Id == pageId);
            if (page == null)
            {
                _logger.LogWarning("Page {PageId} not found, broadcast canceled.", pageId);
                return;
            }

            if (string.IsNullOrWhiteSpace(messageContent))
            {
                _logger.LogWarning("Empty message content, broadcast canceled for page {PageId}.", pageId);
                return;
            }

            var since = DateTime.UtcNow.AddHours(-24);

            // ✅ Base group: users with notification enabled
            var notifiedUsers = await _uow.Subscribers.GetItemsWithExs(
                s => s.PageId == page.Id && s.NotificationEnabled == true
            );

            IEnumerable<Subscriber> allSubscribers = notifiedUsers;

            // ✅ Optional: Add recent interactions (only if requested)
            if (sendToRecentInteractions)
            {
                var recentUsers = await _uow.Subscribers.GetItemsWithExs(
                    s => s.PageId == page.Id && s.LastInteractionAt >= since
                );

                // Merge both without duplicates
                allSubscribers = notifiedUsers
                    .Concat(recentUsers)
                    .GroupBy(s => s.FacebookUserId)
                    .Select(g => g.First());
            }

            var subscriberList = allSubscribers.ToList();
            if (subscriberList.Count == 0)
            {
                _logger.LogInformation("No eligible subscribers found for page {PageId}. Sending Notify Me buttons.");

                // send Notify Me to all users who are not opted-in
                var newSubscribers = await _uow.Subscribers.GetItemsWithExs(
                    s => s.PageId == page.Id && !s.NotificationEnabled
                );

                foreach (var sub in newSubscribers)
                {
                    await SendNotificationOptInButtonAsync(page.Id, sub.FacebookUserId);
                }

                return; // stop further broadcast since nobody is eligible
            }

            const int batchSize = 50;
            const int delayBetweenBatchesSeconds = 8;
            const int maxRetries = 3;

            var batches = subscriberList
                .Select((sub, i) => new { sub, i })
                .GroupBy(x => x.i / batchSize)
                .Select(g => g.Select(x => x.sub).ToList())
                .ToList();

            int batchNumber = 1;
            int successCount = 0;

            foreach (var batch in batches)
            {
                _logger.LogInformation("🚀 Sending batch {Batch}/{Total} for page {PageId}",
                    batchNumber++, batches.Count, pageId);

                var tasks = batch.Select(async sub =>
                {
                    int attempt = 0;
                    bool sent = false;

                    while (attempt < maxRetries && !sent)
                    {
                        try
                        {
                            string messageType =
    (sub.LastInteractionAt >= since)
        ? "RESPONSE"
        : "NON_PROMOTIONAL_SUBSCRIPTION"; // Valid for notifications >24h


                            var dto = new SendMessageDto
                            {
                                Recipient = sub.FacebookUserId,
                                Messaging_type = messageType,
                                Message = messageContent,
                                PAGE_ID = page.PageId
                            };

                            var response = await _facebookService.SendMessageAsync(dto);
                            sent = response != null && !string.IsNullOrEmpty(response.Message_id);

                            if (sent)
                            {
                                await _uow.Messages.CreateItemAsync(new Message
                                {
                                    SenderId = page.PageId,
                                    ReceiverId = sub.FacebookUserId,
                                    Content = messageContent,
                                    SentAt = DateTime.UtcNow,
                                    MessageDirection = MessageDirection.Send,
                                    PageId = page.Id
                                });

                                sub.LastInteractionAt = DateTime.UtcNow;
                                _uow.Subscribers.UpdateItem(sub);

                                successCount++;
                            }
                            else
                            {
                                _logger.LogWarning(
                                    "Attempt {Attempt}/{MaxRetries} failed for subscriber {SubscriberId}",
                                    attempt + 1, maxRetries, sub.FacebookUserId);
                                await Task.Delay(1500);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "Error sending broadcast to subscriber {SubscriberId}",
                                sub.FacebookUserId);
                        }

                        attempt++;
                    }
                });

                await Task.WhenAll(tasks);
                await _uow.SaveChangesAsync();

                _logger.LogInformation(
                    "✅ Batch done for page {PageId}. Waiting {Delay}s before next batch...",
                    pageId, delayBetweenBatchesSeconds);

                await Task.Delay(TimeSpan.FromSeconds(delayBetweenBatchesSeconds));
            }

            _logger.LogInformation(
                "🎯 Broadcast completed for page {PageId}: {Success}/{Total} messages sent.",
                pageId, successCount, subscriberList.Count);
        }



        public async Task SendNotificationOptInButtonAsync(int pageId, string facebookUserId)
        {
            var page = await _uow.FacebookPages.GetItemWithExs(p => p.Id == pageId);
            if (page == null) return;

            var subscriber = await _uow.Subscribers.GetItemWithExs(
                s => s.PageId == pageId && s.FacebookUserId == facebookUserId
            );

            if (subscriber == null)
            {
                // create new subscriber
                subscriber = new Subscriber
                {
                    FacebookUserId = facebookUserId,
                    PageId = pageId,
                    NotificationEnabled = false,
                    LastInteractionAt = null
                };
                await _uow.Subscribers.CreateItemAsync(subscriber);
                await _uow.SaveChangesAsync();
            }

            // ✅ Build opt-in button
            var dto = new SendMessageDto
            {
                Recipient = facebookUserId,
                Messaging_type = "MESSAGE_TAG", // safe for notifications
                Message = "Hey! Do you want to receive notifications from this page?",
                Buttons = new List<Application.DTOS.FacebookDtos.ButtonDto>
    {
        new Application.DTOS.FacebookDtos.ButtonDto
        {
            Type = "postback",
            Title = "Yes, notify me",
            Payload = "ENABLE_NOTIFICATIONS"
        }
    },
                PAGE_ID = page.PageId
            };

            await _facebookService.SendMessageAsync(dto);
            

        }

    }
};


