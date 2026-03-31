using TestTask.Models.Tree;

namespace TestTask.Abstractions.Repositories
{
    public interface ITreeRepository : IRepository
    {
        Task<Tree> GetAsync(string name);
        Task<Tree> CreateAsync(string name);
    }
}
