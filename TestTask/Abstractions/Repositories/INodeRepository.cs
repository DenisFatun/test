using TestTask.Models.Node;

namespace TestTask.Abstractions.Repositories
{
    public interface INodeRepository : IRepository
    {
        Task<List<Node>> GetNodesForTreeAsync(int treeId);
        Task<Node> GetNodeNameInTreeAsync(int treeId, string nodeName);
        Task<Node> GetAsync(long id);
        Task<long> CreateAsync(CreateNodeRequest request, int treeId);
        Task DeleteAsync(long id);
        Task RenameNodeAsync(RenameNodeRequest request);
    }
}
