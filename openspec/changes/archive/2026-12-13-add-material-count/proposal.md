# Proposal

## Why

Quien revisa o firma la orden de trabajo impresa no tiene una forma rápida de confirmar cuántos
materiales se registraron: hoy debe contar a mano las filas de la tabla. Mostrar el total de ítems
en el PDF facilita el control del documento y la conciliación con lo entregado al técnico.

## What Changes

- El PDF de la orden de trabajo muestra la línea `Total de ítems de materiales: N`, donde `N` es la
  cantidad de elementos de la lista `materiales`.
- El total cuenta elementos, no unidades: no depende de `cantidad` ni de `unidad`, y los elementos
  con la misma `descripcion` se cuentan cada uno por separado.
- Cuando `materiales` está vacía, es `null` o está ausente, el total es `0`.
- La línea aparece después de la tabla de materiales o del mensaje `Sin materiales registrados`, y
  antes de la sección `Observaciones` cuando esta existe.
- Compatibilidad: el cambio solo agrega contenido al PDF. No cambia el contrato JSON, las
  validaciones, los códigos de estado ni el resto del contenido del PDF.

## Capabilities

### New Capabilities
<!-- Ninguna. -->

### Modified Capabilities
- `work-order-pdf`: se agrega el requisito de mostrar en el PDF el total de ítems de materiales y
  su ubicación respecto de la sección de materiales y de la sección `Observaciones`.

## Impact

- Código: `src/OrdersPdf.Api/WorkOrderPdf.cs` (nueva línea en el contenido del PDF).
  `WorkOrder.cs`, `WorkOrderValidator.cs` y `Program.cs` no cambian.
- Pruebas: nuevas pruebas de integración en `tests/OrdersPdf.Tests/WorkOrderPdfEndpointTests.cs`.
- API pública: sin cambios en el contrato, los endpoints ni los códigos de estado.
- Dependencias: ninguna nueva.
- Fuera de alcance: suma de cantidades, totales por unidad de medida, agrupación de materiales
  repetidos, validación de los elementos de `materiales` y modificación de
  `samples/installation-order.json`.
