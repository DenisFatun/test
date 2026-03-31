using Microsoft.EntityFrameworkCore;
using TestTask.Abstractions.Repositories;
using TestTask.Configuration;
using TestTask.Data;
using TestTask.Data.EntityModels;
using TestTask.Models.Node;

namespace TestTask.Implementions.Repositories
{
    public class NodeRepository : INodeRepository
    {
        private readonly MainDbContext _dbContext;

        public NodeRepository(MainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Node>> GetNodesForTreeAsync(int treeId)
        {
            var nodes = await _dbContext.Nodes.Where(x => x.TreeId == treeId).ToListAsync();
            List<Node> nodeGrouped = nodes.Where(x => x.ParentNodeId == null)
                .Select(x => new Node { Id = x.Id, Name = x.Name }).ToList();
            GetChildNodes(nodeGrouped, nodes);
            return nodeGrouped;
        }

        private void GetChildNodes(List<Node> nodeGrouped, List<eNode> nodes)
        {
            foreach (var node in nodeGrouped)
            {
                node.Children = nodes.Where(x => x.ParentNodeId == node.Id)
                    .Select(x => new Node { Id = x.Id, Name = x.Name }).ToList();
                GetChildNodes(node.Children, nodes);
            }
        }

        public async Task<Node> GetNodeNameInTreeAsync(int treeId, string nodeName)
        {
            var node = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.TreeId == treeId && x.Name == nodeName);
            if (node != null)
                return new Node { Id = node.Id, Name = node.Name };
            return null;
        }

        public async Task<Node> GetAsync(long id)
        {
            var node = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.Id == id);
            if (node != null)
                return new Node { Id = node.Id, Name = node.Name, TreeId = node.TreeId };
            return null;
        }

        public async Task<long> CreateAsync(CreateNodeRequest request, int treeId)
        {
            var node = new eNode { Name = request.NodeName, ParentNodeId = request.ParentId, TreeId = treeId };
            _dbContext.Nodes.Add(node);
            await _dbContext.SaveChangesAsync();
            return node.Id;
        }

        public async Task DeleteAsync(long id)
        {
            var node = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.Id == id);
            if (node == null)
                throw new SecureException($"Node with id {id} not found");

            var allNodes = await _dbContext.Nodes.Where(x => x.TreeId == node.TreeId).ToListAsync();
            List<eNode> listToDelete = new List<eNode> { node };

            GetChildNodesForDelete(new List<eNode> { node }, listToDelete, allNodes);

            _dbContext.Nodes.RemoveRange(listToDelete);
            await _dbContext.SaveChangesAsync();
        }

        private void GetChildNodesForDelete(List<eNode> nodes, List<eNode> listToDelete, List<eNode> allNodes)
        {
            foreach (var node in nodes)
            {
                var foundNodes = allNodes.Where(x => x.ParentNodeId == node.Id).ToList();
                listToDelete.AddRange(foundNodes);
                GetChildNodesForDelete(foundNodes, listToDelete, allNodes);
            }
        }

        public async Task RenameNodeAsync(RenameNodeRequest request)
        {
            var node = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.Id == request.NodeId);
            if (node == null)
                throw new SecureException($"Node with id {request.NodeId} not found");

            if (node.Name == request.NewNodeName)
                throw new SecureException($"Node name not changed");

            var nodeWithSameName = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.Name == request.NewNodeName && x.TreeId == node.TreeId);
            if (nodeWithSameName != null)
                throw new SecureException($"Node with name {request.NewNodeName} already exists in tree");

            node.Name = request.NewNodeName;
            await _dbContext.SaveChangesAsync();
        }
    }
}
