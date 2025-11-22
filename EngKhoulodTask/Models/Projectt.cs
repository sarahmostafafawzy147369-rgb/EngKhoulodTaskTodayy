using System.ComponentModel.DataAnnotations;

namespace EngKhoulodTask.Models
{
    public class Projectt
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Enter Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Enter Description")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Enter StartDate")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "Enter EndDate")]
        public DateTime EndDate { get; set; }
        public ProjectStatus Status { get; set; }  
        public ICollection<MyTask>? Tasks { get; set; }   
    }
    public  enum ProjectStatus
    {
         Pending,
        InProgress,
        Completed,     
    }
}
