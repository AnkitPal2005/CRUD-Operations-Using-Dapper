using System.ComponentModel.DataAnnotations;

namespace CrudWithDapper.Models
{
    public class Student
    {
        public int Id { get; set; }
    
        public string Name { get; set; } = "";
        [Range(1,100)]
        public int Age {  get; set; }
        [Range(1,100)]
        public int Marks {  get; set; }
    }
}
