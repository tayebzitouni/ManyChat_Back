using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.SharedDtos
{
    public class StatusOperation<T>
    {
        public bool IsSuccess { get; set; } = false;

        public string? Message { get; set; }

        public T? Data { get; set; }
    }

    public class StatusOperation
    {
        public bool IsSuccess { get; set; } = false;
        public string? Message { get; set; }
    }
}
