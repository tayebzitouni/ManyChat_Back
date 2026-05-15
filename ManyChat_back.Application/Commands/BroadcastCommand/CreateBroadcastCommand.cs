using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.BroadcastCommand
{
    public class CreateBroadcastCommand : IRequest<StatusOperation<bool>>
    {
        public int PageId { get; set; }
        public string MessageContent { get; set; } = string.Empty;
        public DateTime? PublishAt { get; set; } // null = send now
        public bool SendToRecentInteractions { get; set; } = false; // 👈 ج
    }


}
