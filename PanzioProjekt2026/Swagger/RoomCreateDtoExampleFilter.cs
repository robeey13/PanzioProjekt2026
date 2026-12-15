using Microsoft.OpenApi;
using PanzioProjekt2026.DTOs;
using PanzioProjekt2026.DTOs.Room;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace PanzioProjekt2026.Swagger;

public class RoomCreateDtoExampleFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type != typeof(RoomCreateDTO) ||
            schema is not OpenApiSchema openApiSchema)
        {
            return;
        }

        openApiSchema.Examples =
        [
            new JsonObject
            {
                ["number"] = 104,
                ["floor"] = 1,
                ["roomTypeId"] = 1,
                ["isActive"] = true
            }
        ];
    }
}