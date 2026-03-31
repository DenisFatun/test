using System.ComponentModel.DataAnnotations;

namespace TestTask.Models.Node
{
    public class CreateNodeRequest
    {
        [Required]
        [MaxLength(100)]
        public string TreeName { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "{0} invalid value")]
        public long? ParentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string NodeName { get; set; }
    }
}
