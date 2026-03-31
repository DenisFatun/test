using TestTask.Abstractions.Operations;
using TestTask.Models.Tree;

namespace TestTask.Configuration.Endpoints
{
    public static class TreeEndpoints
    {
        public static void AddTreeEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("api/tree").WithTags("tree");

            group.MapPost("get", async (ITreeGetOperation treeOperation,
                TreeGetRequest request) =>
            {
                return await treeOperation.ExecuteAsync(request);
            }).Validate<TreeGetRequest>();
        }
    }
}
