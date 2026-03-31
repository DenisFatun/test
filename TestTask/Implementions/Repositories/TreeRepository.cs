using Microsoft.EntityFrameworkCore;
using TestTask.Abstractions.Repositories;
using TestTask.Data;
using TestTask.Data.EntityModels;
using TestTask.Models.Tree;

namespace TestTask.Implementions.Repositories
{
    public class TreeRepository : ITreeRepository
    {
        private readonly MainDbContext _dbContext;

        public TreeRepository(MainDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task<Tree> GetAsync(string name)
        {
            var tree = await _dbContext.Trees.FirstOrDefaultAsync(x => x.Name == name);
            if (tree == null)
                return null;
            return new Tree { Id = tree.Id, Name = tree.Name };
        }

        public async Task<Tree> CreateAsync(string name)
        {
            var tree = new eTree { Name = name };
            _dbContext.Trees.Add(tree);
            await _dbContext.SaveChangesAsync();            
            return new Tree { Id = tree.Id, Name = tree.Name };
        }
    }
}
