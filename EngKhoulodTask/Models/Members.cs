using System.ComponentModel.DataAnnotations;

namespace EngKhoulodTask.Models
{
    public class Members
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Enter Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Enter Email")]

        public string Email { get; set; }
        [Required(ErrorMessage = "Enter Role")]

        public MemberRole Role { get; set; }    
        public ICollection<MyTask>? Tasks { get; set; }   
    }
    public enum MemberRole
    {
        Leader,
        Member
    }   
}
