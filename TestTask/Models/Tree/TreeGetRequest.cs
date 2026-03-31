using System.ComponentModel.DataAnnotations;

namespace TestTask.Models.Tree
{
    public class TreeGetRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
