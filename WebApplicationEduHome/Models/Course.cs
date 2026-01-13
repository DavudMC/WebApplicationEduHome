using WebApplicationEduHome.Models.Common;

namespace WebApplicationEduHome.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }=string.Empty;
        public string ImagePath { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Teacher> Teachers { get; set; } = [];
    }
}
