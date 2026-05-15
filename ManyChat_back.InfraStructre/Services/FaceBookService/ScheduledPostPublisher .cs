using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Core.Entities;
using Microsoft.EntityFrameworkCore;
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
    //public class ScheduledPostPublisher : BackgroundService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IHttpClientFactory _httpClientFactory;
    //    private readonly ILogger<ScheduledPostPublisher> _logger;

    //    public ScheduledPostPublisher(IUnitOfWork unitOfWork, IHttpClientFactory httpClientFactory, ILogger<ScheduledPostPublisher> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _httpClientFactory = httpClientFactory;
    //        _logger = logger;
    //    }

    //    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    //    {
    //        while (!stoppingToken.IsCancellationRequested)
    //        {
    //            var duePosts = await _unitOfWork.Posts2.GetScheduledPostsAsync(DateTime.UtcNow);

    //            foreach (var post in duePosts)
    //            {
    //                try
    //                {
    //                    var client = _httpClientFactory.CreateClient();
    //                    var url = $"https://graph.facebook.com/v24.0/me/feed?access_token={post.facebookPage.AccessToken}";

    //                    var payload = new Dictionary<string, string>
    //            {
    //                { "message", $"{post.Title}\n\n{post.Body}" }
    //            };

    //                    var response = await client.PostAsync(url, new FormUrlEncodedContent(payload), stoppingToken);

    //                    if (response.IsSuccessStatusCode)
    //                    {
    //                        post.Status = "published";
    //                        post.UpdatedAt = DateTime.UtcNow;
    //                    }
    //                    else
    //                    {
    //                        post.Status = "failed";
    //                    }

    //                    _unitOfWork.Posts.UpdateItem(post);
    //                }
    //                catch (Exception ex)
    //                {
    //                    _logger.LogError(ex, "Error publishing scheduled post {Id}", post.Id);
    //                }
    //            }

    //            await _unitOfWork.SaveChangesAsync();
    //            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
    //        }
    //    }




    //}
    public class ScheduledPostPublisher : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ScheduledPostPublisher> _logger;

        public ScheduledPostPublisher(
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory,
            ILogger<ScheduledPostPublisher> logger)
        {
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                    var duePosts = await unitOfWork.Posts.GetScheduledPostsAsync(DateTime.UtcNow);

                    foreach (var post in duePosts)
                    {
                        try
                        {
                            var client = _httpClientFactory.CreateClient();
                            var token = post.facebookPage?.AccessToken
                                        ?? throw new Exception("No access token");
                            var url = $"https://graph.facebook.com/v24.0/me/feed?access_token={token}";

                            var payload = new Dictionary<string, string>
                        {
                            { "message", $"{post.Title}\n\n{post.Body}" }
                        };

                            var response = await client.PostAsync(url, new FormUrlEncodedContent(payload), stoppingToken);

                            post.Status = response.IsSuccessStatusCode ? "published" : "failed";
                            post.UpdatedAt = DateTime.UtcNow;
                            unitOfWork.Posts.UpdateItem(post);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error publishing scheduled post {PostId}", post.Id);
                        }
                    }

                    await unitOfWork.SaveChangesAsync();
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in ScheduledPostPublisher loop");
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
            }
        }
    }


}
