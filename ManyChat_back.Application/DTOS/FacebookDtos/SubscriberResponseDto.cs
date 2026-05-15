using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class SubscriberResponseDto
    {
       

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = null!;

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = null!;

        [JsonPropertyName("profile_pic")]
        public string ProfilePic { get; set; } = null!;

        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;
    }
}
