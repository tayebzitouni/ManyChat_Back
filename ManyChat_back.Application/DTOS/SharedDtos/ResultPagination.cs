using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.SharedDtos
{
    public class ResultPagination<T>
    {
        public T? Data { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
