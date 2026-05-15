using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class SetupButtonDto
    {
        //get_started
        public GetStartedDto? get_started { get; set; }

        public object[]? persistent_menu { get; set; }

    }

    public class GetStartedDto
    {
        public string Payload { get; set; } = null!;
    }
}
