using QuestPDF.Infrastructure;

// Community license: evaluation only, see CLAUDE.md.
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/work-orders/pdf", (WorkOrder order) =>
{
    var errors = WorkOrderValidator.Validate(order);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    return Results.File(WorkOrderPdf.Generate(order), "application/pdf", $"{order.Number}.pdf");
});

app.Run();

public partial class Program;
