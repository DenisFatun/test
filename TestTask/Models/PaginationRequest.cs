using System.ComponentModel.DataAnnotations;

namespace TestTask.Models
{
    public class PaginationRequest
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "{0} invalid value")]
        public int Skip { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "{0} invalid value")]
        public int Take { get; set; }
    }
}
