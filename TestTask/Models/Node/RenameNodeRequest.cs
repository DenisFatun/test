using System.ComponentModel.DataAnnotations;

namespace TestTask.Models.Node
{
    public class RenameNodeRequest
    {
        [Required]
        [Range(1, long.MaxValue, ErrorMessage = "{0} invalid value")]
        public long NodeId { get; set; }
        [Required]
        public string NewNodeName { get; set; }
    }
}
