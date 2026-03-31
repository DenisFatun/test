using TestTask.Abstractions.Operations;
using TestTask.Abstractions.Repositories;
using TestTask.Configuration;
using TestTask.Models.Node;

namespace TestTask.Implementions.Operations
{
    public class NodeCreateOperation : INodeCreateOperation
    {
        private readonly ITreeRepository _treeRepository;
        private readonly INodeRepository _nodeRepository;

        public NodeCreateOperation(ITreeRepository treeRepository,
                INodeRepository nodeRepository)
        {
            _treeRepository = treeRepository;
            _nodeRepository = nodeRepository;
        }

        public async Task<long> ExecuteAsync(CreateNodeRequest request)
        {
            var tree = await _treeRepository.GetAsync(request.TreeName);
            if (tree == null)
                throw new SecureException($"Tree with name {request.TreeName} not found");

            var node = await _nodeRepository.GetNodeNameInTreeAsync(tree.Id, request.NodeName);
            if (node != null)
                throw new SecureException($"Node with name {request.NodeName} already exists in tree {request.TreeName}");

            if (request.ParentId != null)
            {
                var parentNode = await _nodeRepository.GetAsync(request.ParentId.Value);
                if (parentNode == null)
                    throw new SecureException($"Parent node with id {request.ParentId.Value} not found");

                if (parentNode.TreeId != tree.Id)
                    throw new SecureException($"Parent node from another tree");
            }

            return await _nodeRepository.CreateAsync(request, tree.Id);
        }
    }
}
