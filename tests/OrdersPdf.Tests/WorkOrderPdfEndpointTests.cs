using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing;
using UglyToad.PdfPig;

namespace OrdersPdf.Tests;

public class WorkOrderPdfEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Endpoint = "/work-orders/pdf";

    [Fact]
    public async Task PostSampleOrder_ReturnsPdf()
    {
        var response = await PostAsync(LoadSampleOrder());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsByteArrayAsync();
        Assert.True(body.Length > 4, "The response body is empty.");
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(body, 0, 4));
    }

    [Fact]
    public async Task PostSampleOrder_PdfContainsGeneralData()
    {
        var response = await PostAsync(LoadSampleOrder());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var text = string.Join(" ", await ReadPdfLinesAsync(response));
        string[] expected =
        [
            "Número", "Fecha", "Tipo de trabajo", "Cliente", "Dirección", "Técnico",
            "OT-2026-000123", "11/12/2026", "Instalación", "María Ejemplo",
            "Av. Ficticia N12-34 y Calle Prueba, Quito", "Carlos Demo",
        ];
        foreach (var value in expected)
        {
            Assert.Contains(value, text);
        }
    }

    [Fact]
    public async Task PostSampleOrder_PdfContainsMaterialRowsInOrder()
    {
        var response = await PostAsync(LoadSampleOrder());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var headerIndex = lines.FindIndex(line =>
            line.Contains("Descripción") && line.Contains("Cantidad") && line.Contains("Unidad"));
        Assert.True(headerIndex >= 0, "The materials table header was not found.");
        string[] expectedRows =
        [
            "Cable de fibra óptica drop 50 m",
            "ONT 1 unidad",
            "Conector SC/APC 2 unidad",
        ];
        Assert.Equal(expectedRows, lines.Skip(headerIndex + 1).ToArray());
    }

    [Fact]
    public async Task PostOrderWithEmptyMaterials_ShowsNoMaterialsMessage()
    {
        var order = LoadSampleOrder();
        order["materiales"] = new JsonArray();

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Sin materiales registrados", string.Join(" ", await ReadPdfLinesAsync(response)));
    }

    [Fact]
    public async Task PostOrderWithoutMaterialsField_ShowsNoMaterialsMessage()
    {
        var order = LoadSampleOrder();
        order.Remove("materiales");

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Sin materiales registrados", string.Join(" ", await ReadPdfLinesAsync(response)));
    }

    [Fact]
    public async Task PostOrderWithoutNumber_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order.Remove("numero");

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("numero", out _));
    }

    [Fact]
    public async Task PostOrderWithBlankNumber_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order["numero"] = "  ";

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("numero", out _));
    }

    [Theory]
    [InlineData("Instalacion", "Instalación")]
    [InlineData("Reparacion", "Reparación")]
    [InlineData("Retiro", "Retiro")]
    public async Task PostOrderWithAllowedWorkType_ReturnsPdfWithWorkTypeLabel(string workType, string label)
    {
        var order = LoadSampleOrder();
        order["tipoTrabajo"] = workType;

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(label, string.Join(" ", await ReadPdfLinesAsync(response)));
    }

    [Fact]
    public async Task PostOrderWithoutWorkType_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order.Remove("tipoTrabajo");

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("tipoTrabajo", out _));
    }

    [Fact]
    public async Task PostOrderWithInvalidWorkType_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order["tipoTrabajo"] = "Mantenimiento";

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("tipoTrabajo", out _));
    }

    [Fact]
    public async Task PostOrderWithMultipleErrors_ReturnsAllErrors()
    {
        var order = LoadSampleOrder();
        order.Remove("numero");
        order["tipoTrabajo"] = "Mantenimiento";

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("numero", out _));
        Assert.True(errors.TryGetProperty("tipoTrabajo", out _));
    }

    [Fact]
    public async Task PostOrderWithoutCustomer_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order.Remove("cliente");

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("cliente", out _));
        Assert.False(errors.TryGetProperty("cliente.nombre", out _));
    }

    [Fact]
    public async Task PostOrderWithBlankCustomerName_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order["cliente"] = new JsonObject { ["nombre"] = "  ", ["direccion"] = "Calle Demo 1" };

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("cliente.nombre", out _));
    }

    [Fact]
    public async Task PostOrderWithoutTechnician_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order.Remove("tecnico");

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("tecnico", out _));
    }

    [Fact]
    public async Task PostOrderWithoutDate_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order.Remove("fecha");

        var errors = await PostExpectingValidationProblemAsync(order);

        Assert.True(errors.TryGetProperty("fecha", out _));
    }

    [Fact]
    public async Task PostOrderWithoutAddress_ShowsDashForAddress()
    {
        var order = LoadSampleOrder();
        order["cliente"] = new JsonObject { ["nombre"] = "María Ejemplo" };

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var addressLine = Assert.Single(lines, line => line.Contains("Dirección"));
        Assert.Contains("—", addressLine);
    }

    private static JsonObject LoadSampleOrder()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "samples", "installation-order.json");
        return JsonNode.Parse(File.ReadAllText(path))!.AsObject();
    }

    private Task<HttpResponseMessage> PostAsync(JsonObject order) =>
        factory.CreateClient().PostAsJsonAsync(Endpoint, order);

    private async Task<JsonElement> PostExpectingValidationProblemAsync(JsonObject order)
    {
        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(problem.RootElement.TryGetProperty("errors", out var errors), "The response has no errors object.");
        return errors.Clone();
    }

    // Groups the PDF words into visual lines (same baseline), top to bottom and left to right.
    private static async Task<List<string>> ReadPdfLinesAsync(HttpResponseMessage response)
    {
        var bytes = await response.Content.ReadAsByteArrayAsync();
        using var document = PdfDocument.Open(bytes);
        var lines = new List<string>();
        foreach (var page in document.GetPages())
        {
            lines.AddRange(page.GetWords()
                .GroupBy(word => Math.Round(word.Letters[0].StartBaseLine.Y, 1))
                .OrderByDescending(line => line.Key)
                .Select(line => string.Join(" ", line.OrderBy(word => word.BoundingBox.Left).Select(word => word.Text))));
        }
        return lines;
    }
}
