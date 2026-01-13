using System.ComponentModel.DataAnnotations;

namespace WebApplicationEduHome.ViewModels.CourseViewModels
{
    public class CourseUpdateVM
    {
        public int Id { get; set; }
        [Required,MaxLength(100),MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public IFormFile? Image { get; set; }
        [Required, MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
    }
}
