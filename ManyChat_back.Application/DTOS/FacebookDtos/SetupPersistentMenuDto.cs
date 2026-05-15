using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class SetupPersistentMenuDto
    {
        public List<PersistentMenuDto> Persistent_menu { get; set; } = new();
    }

    public class PersistentMenuDto
    {
        public string Locale { get; set; } = null!;
        public bool Composer_input_disabled { get; set; }
        public List<CallToActionDto> Call_to_actions { get; set; } = new();
    }

    public class CallToActionDto
    {
        public string Type { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Payload { get; set; }
        public string? Url { get; set; }
        public string? Webview_height_ratio { get; set; }
    }
}
