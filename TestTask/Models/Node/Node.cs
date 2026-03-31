using System.Text.Json.Serialization;

namespace TestTask.Models.Node
{
    public class Node
    {
        public long Id { get; set; }
        public string Name { get; set; }
        [JsonIgnore]
        public int TreeId { get; set; }
        public List<Node> Children { get; set; }
    }
}
