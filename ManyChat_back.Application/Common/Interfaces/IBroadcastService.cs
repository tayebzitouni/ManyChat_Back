using ManyChat_back.Application.DTOS.SharedDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IBroadcastService
    {
        Task SendBroadcastAsync(int pageId, string messageContent, bool sendToRecentInteractions = false);
    }
}
