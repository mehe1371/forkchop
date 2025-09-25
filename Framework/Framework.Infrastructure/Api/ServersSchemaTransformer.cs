using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Framework.Infrastructure.Api;


public class ServersSchemaTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Servers.Clear();
        return Task.CompletedTask;
    }
}