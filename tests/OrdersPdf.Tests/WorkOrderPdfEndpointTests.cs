using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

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
        var lines = await ReadPdfLinesAsync(response);
        (string Label, string Value)[] expected =
        [
            ("Número", "OT-2026-000123"),
            ("Fecha", "11/12/2026"),
            ("Tipo de trabajo", "Instalación"),
            ("Cliente", "María Ejemplo"),
            ("Dirección", "Av. Ficticia N12-34 y Calle Prueba, Quito"),
            ("Técnico", "Carlos Demo"),
        ];
        foreach (var (label, value) in expected)
        {
            Assert.Contains(value, LineStartingWith(lines, label));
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
        Assert.Equal(expectedRows, lines.Skip(headerIndex + 1).Take(expectedRows.Length).ToArray());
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
        Assert.Contains(label, LineStartingWith(await ReadPdfLinesAsync(response), "Tipo de trabajo"));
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
    public async Task PostOrderWithBlankTechnician_ReturnsBadRequest()
    {
        var order = LoadSampleOrder();
        order["tecnico"] = "  ";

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
        Assert.Contains("—", LineStartingWith(await ReadPdfLinesAsync(response), "Dirección"));
    }

    private const string ObservationsTitle = "Observaciones";
    private const string SampleObservations = "Cliente solicita visita en horario de la tarde";

    [Fact]
    public async Task PostOrderWithObservations_ShowsObservationsSectionAfterMaterials()
    {
        var order = LoadSampleOrder();
        order["observaciones"] = SampleObservations;

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var titleIndex = SingleLineIndex(lines, ObservationsTitle);
        Assert.Contains(SampleObservations, lines[titleIndex + 1]);
        Assert.True(titleIndex > SingleLineIndex(lines, "Conector SC/APC 2 unidad"),
            "The observations section must appear after the last material row.");
    }

    [Fact]
    public async Task PostOrderWithObservationsAndNoMaterials_ShowsObservationsSection()
    {
        var order = LoadSampleOrder();
        order["materiales"] = new JsonArray();
        order["observaciones"] = SampleObservations;

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var titleIndex = SingleLineIndex(lines, ObservationsTitle);
        Assert.True(titleIndex > SingleLineIndex(lines, "Sin materiales registrados"),
            "The observations section must appear after the no-materials message.");
        Assert.Contains(SampleObservations, lines[titleIndex + 1]);
    }

    [Fact]
    public async Task PostOrderWithPaddedObservations_ShowsTrimmedText()
    {
        var order = LoadSampleOrder();
        order["observaciones"] = $"   {SampleObservations}   ";

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfWordLinesAsync(response);
        var titleIndex = lines.FindIndex(line => JoinWords(line) == ObservationsTitle);
        Assert.True(titleIndex >= 0, "The observations title was not found.");
        Assert.True(titleIndex + 1 < lines.Count, "The observations text was not found.");
        var textLine = lines[titleIndex + 1];
        Assert.Equal(SampleObservations, JoinWords(textLine));
        Assert.InRange(textLine[0].BoundingBox.Left - lines[titleIndex][0].BoundingBox.Left,
            -SameLineTolerance, SameLineTolerance);
    }

    [Fact]
    public async Task PostOrderWithMultilineObservations_KeepsLineBreaks()
    {
        var order = LoadSampleOrder();
        order["observaciones"] = "Llamar antes de llegar\nPortón de color verde";

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var titleIndex = SingleLineIndex(lines, ObservationsTitle);
        Assert.Equal(
            ["Llamar antes de llegar", "Portón de color verde"],
            lines.Skip(titleIndex + 1).Take(2).ToArray());
    }

    [Theory]
    [InlineData("123")]
    [InlineData("true")]
    [InlineData("{}")]
    [InlineData("[]")]
    public async Task PostOrderWithNonTextObservations_ReturnsBadRequest(string observationsJson)
    {
        var order = LoadSampleOrder();
        order["observaciones"] = JsonNode.Parse(observationsJson);

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotEqual("application/pdf", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PostSampleOrderWithoutObservations_HidesObservationsSection()
    {
        var response = await PostAsync(LoadSampleOrder());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(ObservationsTitle, string.Join(" ", await ReadPdfLinesAsync(response)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task PostOrderWithEmptyObservations_HidesObservationsSection(string? observations)
    {
        var order = LoadSampleOrder();
        order["observaciones"] = observations;

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(ObservationsTitle, string.Join(" ", await ReadPdfLinesAsync(response)));
    }

    private const string LastSampleMaterialRow = "Conector SC/APC 2 unidad";
    private const string NoMaterialsMessage = "Sin materiales registrados";

    private static string MaterialCountLine(int count) => $"Total de ítems de materiales: {count}";

    [Fact]
    public async Task PostSampleOrder_ShowsMaterialCountAfterMaterials()
    {
        var response = await PostAsync(LoadSampleOrder());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var countIndex = SingleLineIndex(lines, MaterialCountLine(3));
        Assert.True(countIndex > SingleLineIndex(lines, LastSampleMaterialRow),
            "The material count must appear after the last material row.");
    }

    [Fact]
    public async Task PostOrderWithRepeatedMaterials_MaterialCountCountsEachItem()
    {
        var order = LoadSampleOrder();
        order["materiales"] = new JsonArray(
            Material("Conector SC/APC", 10, "unidad"),
            Material("Conector SC/APC", 2, "unidad"),
            Material("Cable de fibra óptica drop", 0.5m, "m"));

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        SingleLineIndex(await ReadPdfLinesAsync(response), MaterialCountLine(3));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public async Task PostOrderWithMaterials_MaterialCountMatchesItemCount(int count)
    {
        JsonObject[] fiveMaterials =
        [
            Material("Cable de fibra óptica drop", 50, "m"),
            Material("ONT", 1, "unidad"),
            Material("Conector SC/APC", 2, "unidad"),
            Material("Roseta óptica", 1, "unidad"),
            Material("Grapa para cable", 20, "unidad"),
        ];
        var order = LoadSampleOrder();
        order["materiales"] = new JsonArray(fiveMaterials.Take(count).ToArray<JsonNode?>());

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        SingleLineIndex(await ReadPdfLinesAsync(response), MaterialCountLine(count));
    }

    // materialsJson: the JSON value of "materiales", or null to remove the field.
    [Theory]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData(null)]
    public async Task PostOrderWithoutMaterials_ShowsZeroMaterialCount(string? materialsJson)
    {
        var order = LoadSampleOrder();
        if (materialsJson is null)
        {
            order.Remove("materiales");
        }
        else
        {
            order["materiales"] = JsonNode.Parse(materialsJson);
        }

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        SingleLineIndex(await ReadPdfLinesAsync(response), MaterialCountLine(0));
    }

    [Fact]
    public async Task PostOrderWithEmptyMaterials_ShowsMaterialCountAfterNoMaterialsMessage()
    {
        var order = LoadSampleOrder();
        order["materiales"] = new JsonArray();

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var countIndex = SingleLineIndex(lines, MaterialCountLine(0));
        Assert.True(countIndex > SingleLineIndex(lines, NoMaterialsMessage),
            "The material count must appear after the no-materials message.");
    }

    [Fact]
    public async Task PostOrderWithObservations_ShowsMaterialCountBeforeObservations()
    {
        var order = LoadSampleOrder();
        order["observaciones"] = SampleObservations;

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var countIndex = SingleLineIndex(lines, MaterialCountLine(3));
        Assert.True(countIndex > SingleLineIndex(lines, LastSampleMaterialRow),
            "The material count must appear after the last material row.");
        Assert.True(countIndex < SingleLineIndex(lines, ObservationsTitle),
            "The material count must appear before the observations section.");
    }

    [Fact]
    public async Task PostOrderWithObservationsAndNoMaterials_ShowsMaterialCountBeforeObservations()
    {
        var order = LoadSampleOrder();
        order["materiales"] = new JsonArray();
        order["observaciones"] = SampleObservations;

        var response = await PostAsync(order);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lines = await ReadPdfLinesAsync(response);
        var countIndex = SingleLineIndex(lines, MaterialCountLine(0));
        Assert.True(countIndex > SingleLineIndex(lines, NoMaterialsMessage),
            "The material count must appear after the no-materials message.");
        Assert.True(countIndex < SingleLineIndex(lines, ObservationsTitle),
            "The material count must appear before the observations section.");
    }

    private static JsonObject Material(string description, decimal quantity, string unit) => new()
    {
        ["descripcion"] = description,
        ["cantidad"] = quantity,
        ["unidad"] = unit,
    };

    private static int SingleLineIndex(List<string> lines, string text)
    {
        Assert.Single(lines, line => line == text);
        return lines.IndexOf(text);
    }

    private static string JoinWords(List<Word> line) => string.Join(" ", line.Select(word => word.Text));

    // Same grouping as ReadPdfLinesAsync, but keeps the words (sorted left to right) so tests can
    // check their positions.
    private static async Task<List<List<Word>>> ReadPdfWordLinesAsync(HttpResponseMessage response)
    {
        var bytes = await response.Content.ReadAsByteArrayAsync();
        using var document = PdfDocument.Open(bytes);
        var lines = new List<List<Word>>();
        foreach (var page in document.GetPages())
        {
            var pageLines = new List<(double Baseline, List<Word> Words)>();
            foreach (var word in page.GetWords().OrderByDescending(Baseline))
            {
                if (pageLines.Count > 0 && Math.Abs(pageLines[^1].Baseline - Baseline(word)) < SameLineTolerance)
                {
                    pageLines[^1].Words.Add(word);
                }
                else
                {
                    pageLines.Add((Baseline(word), [word]));
                }
            }
            lines.AddRange(pageLines.Select(line => line.Words.OrderBy(word => word.BoundingBox.Left).ToList()));
        }
        return lines;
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

    private static string LineStartingWith(List<string> lines, string label) =>
        Assert.Single(lines, line => line.StartsWith(label, StringComparison.Ordinal));

    private const double SameLineTolerance = 2;

    // Groups the PDF words into visual lines, top to bottom and left to right: words whose
    // baselines differ by less than SameLineTolerance points belong to the same line.
    private static async Task<List<string>> ReadPdfLinesAsync(HttpResponseMessage response)
    {
        var bytes = await response.Content.ReadAsByteArrayAsync();
        using var document = PdfDocument.Open(bytes);
        var lines = new List<string>();
        foreach (var page in document.GetPages())
        {
            var pageLines = new List<(double Baseline, List<Word> Words)>();
            foreach (var word in page.GetWords().OrderByDescending(Baseline))
            {
                if (pageLines.Count > 0 && Math.Abs(pageLines[^1].Baseline - Baseline(word)) < SameLineTolerance)
                {
                    pageLines[^1].Words.Add(word);
                }
                else
                {
                    pageLines.Add((Baseline(word), [word]));
                }
            }
            lines.AddRange(pageLines.Select(line =>
                string.Join(" ", line.Words.OrderBy(word => word.BoundingBox.Left).Select(word => word.Text))));
        }
        return lines;
    }

    private static double Baseline(Word word) => word.Letters[0].StartBaseLine.Y;
}
