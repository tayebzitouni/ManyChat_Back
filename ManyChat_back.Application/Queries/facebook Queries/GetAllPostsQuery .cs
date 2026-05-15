using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Queries.facebook_Queries
{
    public class GetAllFacebookPagesQuery : IRequest<ResponseDto<IEnumerable<FacebookPageGetDto>>> 
    {
        private int _pageNumber = 1;
        private int _pageSize = 10;
        private const int MaxPageSize = 100;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        // 👇 Optionnel : filtrer par client principal
        //public int? MainClientId { get; set; }
    }
}
