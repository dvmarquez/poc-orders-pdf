public static class WorkOrderValidator
{
    public static readonly string[] AllowedWorkTypes = ["Instalacion", "Reparacion", "Retiro"];

    // Error keys use the JSON contract field names.
    public static Dictionary<string, string[]> Validate(WorkOrder order)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(order.Number))
        {
            errors["numero"] = ["The work order number is required."];
        }

        if (order.Date is null)
        {
            errors["fecha"] = ["The work order date is required."];
        }

        if (!AllowedWorkTypes.Contains(order.WorkType, StringComparer.Ordinal))
        {
            errors["tipoTrabajo"] = [$"The work type must be one of: {string.Join(", ", AllowedWorkTypes)}."];
        }

        if (order.Customer is null)
        {
            errors["cliente"] = ["The customer is required."];
        }
        else if (string.IsNullOrWhiteSpace(order.Customer.Name))
        {
            errors["cliente.nombre"] = ["The customer name is required."];
        }

        if (string.IsNullOrWhiteSpace(order.Technician))
        {
            errors["tecnico"] = ["The technician is required."];
        }

        return errors;
    }
}
