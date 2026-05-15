using ManyChat_back.Application.Commands.BroadcastCommand;
using ManyChat_back.Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.InfraStructre.Services.FaceBookService
{
    public class BroadcastScheduler : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BroadcastScheduler> _logger;

        public BroadcastScheduler(IServiceScopeFactory scopeFactory, ILogger<BroadcastScheduler> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BroadcastScheduler started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                    var now = DateTime.UtcNow;
                    var broadcasts = await uow.Broadcasts.GetItemsWithExs(
                        b => b.Status == "Scheduled" && b.PublishAt <= now
                    );

                    foreach (var item in broadcasts)
                    {
                        try
                        {
                            _logger.LogInformation($"📢 Dispatching broadcast for page {item.PageId}.");

                            // ✅ نمرر الخاصية الجديدة
                            var command = new CreateBroadcastCommand
                            {
                                PageId = item.PageId,
                                MessageContent = item.Message,
                                SendToRecentInteractions = true // ✅ إرسال لمتفاعلين آخر 24 ساعة
                            };

                            var result = await mediator.Send(command);

                            item.Status = result.IsSuccess ? "Published" : "Failed";
                            uow.Broadcasts.UpdateItem(item);
                        }
                        catch (Exception exInner)
                        {
                            _logger.LogError(exInner, $"Error dispatching broadcast for PageId={item.PageId}");
                            item.Status = "Failed";
                            uow.Broadcasts.UpdateItem(item);
                        }
                    }

                    await uow.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while running BroadcastScheduler.");
                }

                // ⏱️ فحص كل دقيقة
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
