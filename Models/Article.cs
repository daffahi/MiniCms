using System.ComponentModel.DataAnnotations;

namespace MiniCms.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Summary is required.")]
        [StringLength(300)]
        public string Summary { get; set; } = string.Empty;

        public DateTime PublishedOn { get; set; }
    }
}
