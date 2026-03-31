using System.ComponentModel.DataAnnotations;

namespace TestTask.Models.Node
{
    public class DeleteNodeRequest
    {
        [Required]
        [Range(1, long.MaxValue, ErrorMessage = "{0} invalid value")]
        public long Id { get; set; }
    }
}
