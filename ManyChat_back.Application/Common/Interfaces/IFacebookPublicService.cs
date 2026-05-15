using ManyChat_back.Application.DTOS.PostsDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IFacebookPublicService
    {
        Task<string?> CreatePostOnFacebookAsync(string pageId, string pageAccessToken, string message, string? link = null);
        Task<bool> DeletePostOnFacebookAsync(string postId, string pageAccessToken);
        Task<IEnumerable<DTOS.PostsDtos.PostGetDto>> GetPostsFromFacebookAsync(int pageId, string pageAccessToken);
    }
}
