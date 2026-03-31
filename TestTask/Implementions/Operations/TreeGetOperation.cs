using TestTask.Abstractions.Operations;
using TestTask.Abstractions.Repositories;
using TestTask.Models.Tree;

namespace TestTask.Implementions.Operations
{
    public class TreeGetOperation : ITreeGetOperation
    {
        private readonly ITreeRepository _treeRepository;
        private readonly INodeRepository _nodeRepository;

        public TreeGetOperation(ITreeRepository treeRepository,
                INodeRepository nodeRepository) 
        {
            _treeRepository = treeRepository;
            _nodeRepository = nodeRepository;
        }

        public async Task<Tree> ExecuteAsync(TreeGetRequest request)
        {
            var tree = await _treeRepository.GetAsync(request.Name);
            if (tree == null)
                tree = await _treeRepository.CreateAsync(request.Name);

            tree.Children = await _nodeRepository.GetNodesForTreeAsync(tree.Id);
            return tree;
        }
    }
}
