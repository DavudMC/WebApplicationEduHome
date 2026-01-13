using WebApplicationEduHome.Models.Common;

namespace WebApplicationEduHome.Models
{
    public class Teacher : BaseEntity
    {
        public string Name { get; set; }=string.Empty;
        public string ImagePath { get; set; }=string.Empty;
        public string Profession { get; set; }=string.Empty;
        public Course Course { get; set; } 
        public int CourseId { get; set; }
    }
}
