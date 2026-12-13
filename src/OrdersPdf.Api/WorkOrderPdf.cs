using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public static class WorkOrderPdf
{
    // Expects an order already accepted by WorkOrderValidator.
    public static byte[] Generate(WorkOrder order)
    {
        var materials = order.Materials ?? [];

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(style => style.FontSize(11));

                page.Header().Text("Orden de trabajo").FontSize(20).Bold();

                page.Content().PaddingVertical(1, Unit.Centimetre).Column(column =>
                {
                    column.Spacing(4);

                    LabeledValue(column, "Número", order.Number!);
                    LabeledValue(column, "Fecha", order.Date!.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                    LabeledValue(column, "Tipo de trabajo", WorkTypeLabel(order.WorkType!));
                    LabeledValue(column, "Cliente", order.Customer!.Name!);
                    LabeledValue(column, "Dirección",
                        string.IsNullOrWhiteSpace(order.Customer.Address) ? "—" : order.Customer.Address);
                    LabeledValue(column, "Técnico", order.Technician!);

                    column.Item().PaddingTop(16).Text("Materiales").FontSize(14).Bold();
                    if (materials.Count == 0)
                    {
                        column.Item().Text("Sin materiales registrados");
                    }
                    else
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().BorderBottom(1).PaddingVertical(4).Text("Descripción").Bold();
                                header.Cell().BorderBottom(1).PaddingVertical(4).AlignRight().Text("Cantidad").Bold();
                                header.Cell().BorderBottom(1).PaddingVertical(4).PaddingLeft(8).Text("Unidad").Bold();
                            });

                            foreach (var material in materials)
                            {
                                table.Cell().PaddingVertical(4).Text(material.Description);
                                table.Cell().PaddingVertical(4).AlignRight()
                                    .Text(material.Quantity.ToString("0.##", CultureInfo.InvariantCulture));
                                table.Cell().PaddingVertical(4).PaddingLeft(8).Text(material.Unit);
                            }
                        });
                    }

                    LabeledValue(column, "Total de ítems de materiales",
                        materials.Count.ToString(CultureInfo.InvariantCulture));

                    if (!string.IsNullOrWhiteSpace(order.Observations))
                    {
                        column.Item().PaddingTop(16).Text("Observaciones").FontSize(14).Bold();
                        column.Item().Text(order.Observations.Trim());
                    }
                });
            });
        }).GeneratePdf();
    }

    private static void LabeledValue(ColumnDescriptor column, string label, string value) =>
        column.Item().Text(text =>
        {
            text.Span($"{label}: ").Bold();
            text.Span(value);
        });

    private static string WorkTypeLabel(string workType) => workType switch
    {
        "Instalacion" => "Instalación",
        "Reparacion" => "Reparación",
        "Retiro" => "Retiro",
        _ => throw new ArgumentOutOfRangeException(nameof(workType), workType, "Unsupported work type."),
    };
}
