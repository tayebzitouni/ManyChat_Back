

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class ButtonPageDto
    {
        public int Id { get; set; }
        public string Payload { get; set; } = null!;
        public string? Title { get; set; }
        public string PageId { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
