using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestTask.Data.EntityModels
{
    [Index(nameof(Name), nameof(TreeId), IsUnique = true, Name = "ix_nodes_name_treeid")]
    public class eNode
    {
        public long Id { get; set; }
        
        public long? ParentNodeId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public int TreeId { get; set; }

        [ForeignKey(nameof(TreeId))]
        public eTree Tree { get; set; }
    }
}
