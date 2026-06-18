using System.ComponentModel.DataAnnotations;

namespace Project_Scaffold.Models
{
    public class StudentModel
    {
        [Key]
        public int Id {  get; set; }
        public string? Name { get; set; }
    }
}
