using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.SharedDtos.FaceBookDtos
{
    public class FacebookPagesResponseDto
    {
        public List<FacebookPageDto> Data { get; set; }
        public FacebookPagingDto Paging { get; set; }
    }

    public class FacebookPageDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("is_verified")]
        public bool Is_Verified { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("picture")]
        public FacebookPictureDto Picture { get; set; }

        [JsonPropertyName("access_token")]
        public string Access_Token { get; set; }

        // JsonPropertyName
        [JsonPropertyName("fan_count")]
        public int Fan_Count { get; set; }

        [JsonPropertyName("tasks")]
        public List<string> Tasks { get; set; }
    }

    public class FacebookPictureDto
    {
        public FacebookPictureDataDto Data { get; set; }
    }

    public class FacebookPictureDataDto
    {
        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("width")]
        public int Width { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }

        [JsonPropertyName("is_silhouette")]
        public bool Is_Silhouette { get; set; }
    }

    public class FacebookPagingDto
    {
        [JsonPropertyName("cursors")]
        public FacebookCursorDto Cursors { get; set; }
    }

    public class FacebookCursorDto
    {
        public string Before { get; set; }
        public string After { get; set; }
    }
}
