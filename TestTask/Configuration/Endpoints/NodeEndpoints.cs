using TestTask.Abstractions.Operations;
using TestTask.Abstractions.Repositories;
using TestTask.Models.Node;

namespace TestTask.Configuration.Endpoints
{
    public static class NodeEndpoints
    {
        public static void AddNodeEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("api/node").WithTags("node");

            group.MapPost("create", async (INodeCreateOperation nodeCreateOperation,
                CreateNodeRequest request) =>
            {
                await nodeCreateOperation.ExecuteAsync(request);
            }).Validate<CreateNodeRequest>();

            group.MapPost("delete", async (INodeRepository nodeRepository,
                DeleteNodeRequest request) =>
            {
                await nodeRepository.DeleteAsync(request.Id);
            }).Validate<DeleteNodeRequest>();

            group.MapPost("rename", async (INodeRepository nodeRepository,
                RenameNodeRequest request) =>
            {
                await nodeRepository.RenameNodeAsync(request);
            }).Validate<DeleteNodeRequest>();
        }
    }
}
