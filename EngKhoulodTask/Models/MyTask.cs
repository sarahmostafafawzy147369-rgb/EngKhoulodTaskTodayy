using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EngKhoulodTask.Models
{
    public class MyTask
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Enter Title")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Enter Descrition")]
        public string Description { get; set; }   
        public int ProjectId { get; set; }
        [ForeignKey("ProjectId")]
        public Projectt? Project { get; set; } 
        public int MemberID { get; set; }
        [ForeignKey("MemberID")]    
        public Members? Members { get; set; }
        
    }
    
}
