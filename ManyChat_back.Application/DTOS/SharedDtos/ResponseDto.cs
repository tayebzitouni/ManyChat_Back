using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.SharedDtos
{
    public class ResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; } = false;

        public int StatusCode { get; set; } = 400;
    }

    public class ResponseDto<T> : ResponseDto
    {
        public T? Data { get; set; }
    }
}