using System.ComponentModel.DataAnnotations;

namespace SecureNoteTakingAPI.DTOs
{
    public class NoteDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }
    }
}