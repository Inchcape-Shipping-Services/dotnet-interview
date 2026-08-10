using System;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TodoApi.Swagger
{
    public class LoginRequestExampleOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.RequestBody == null) return;

            var apiDesc = context.ApiDescription.RelativePath ?? string.Empty;
            if (!apiDesc.EndsWith("api/authentication/login", StringComparison.OrdinalIgnoreCase)) return;

            if (operation.RequestBody.Content.TryGetValue("application/json", out var mediaType))
            {
                var example = new OpenApiObject
                {
                    ["username"] = new OpenApiString("admin"),
                    ["password"] = new OpenApiString("password")
                };

                mediaType.Example = example;
            }
        }
    }
}
