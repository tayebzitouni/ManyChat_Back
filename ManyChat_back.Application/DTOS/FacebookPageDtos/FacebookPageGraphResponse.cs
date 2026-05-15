using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.FacebookPageDtos
{
    public class FacebookPageGraphResponse
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Category { get; set; }
        public string? About { get; set; }
        public int? FanCount { get; set; }
        public bool IsVerified { get; set; }
        public PictureData? Picture { get; set; }

        public class PictureData
        {
            public PictureInner Data { get; set; } = null!;
        }

        public class PictureInner
        {
            public string Url { get; set; } = null!;
            public int Height { get; set; }
            public int Width { get; set; }
        }
    }
}

