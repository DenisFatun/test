namespace TestTask.Models.Tree
{
    public class Tree
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Node.Node> Children { get; set; }
    }
}
