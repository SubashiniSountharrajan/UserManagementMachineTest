using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{

    public class Post
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public int Likes { get; set; } = 0;
        public int Views { get; set; } = 0;
        public List<PostLike> PostLikes { get; set; } = new();
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
