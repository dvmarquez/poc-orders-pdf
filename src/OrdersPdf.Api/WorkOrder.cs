using System.Text.Json.Serialization;

public record WorkOrder(
    [property: JsonPropertyName("numero")] string? Number,
    [property: JsonPropertyName("fecha")] DateOnly? Date,
    [property: JsonPropertyName("tipoTrabajo")] string? WorkType,
    [property: JsonPropertyName("cliente")] Customer? Customer,
    [property: JsonPropertyName("tecnico")] string? Technician,
    [property: JsonPropertyName("materiales")] List<Material>? Materials,
    [property: JsonPropertyName("observaciones")] string? Observations = null);

public record Customer(
    [property: JsonPropertyName("nombre")] string? Name,
    [property: JsonPropertyName("direccion")] string? Address);

public record Material(
    [property: JsonPropertyName("descripcion")] string Description,
    [property: JsonPropertyName("cantidad")] decimal Quantity,
    [property: JsonPropertyName("unidad")] string Unit);
