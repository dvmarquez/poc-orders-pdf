# Proposal

## Why

Los técnicos y coordinadores necesitan dejar indicaciones adicionales sobre la orden de trabajo
(por ejemplo, horario preferido de visita o referencias de acceso al domicilio) que hoy no tienen
dónde registrarse ni aparecen en el PDF impreso.

## What Changes

- Nuevo campo opcional `observaciones` (texto) en la raíz del JSON de la orden de trabajo que recibe
  `POST /work-orders/pdf`.
- Cuando `observaciones` tiene contenido, el PDF muestra una sección titulada `Observaciones` con el
  texto recibido, después de la sección de materiales. Se eliminan los espacios del inicio y del
  final y se conservan los saltos de línea internos.
- Si `observaciones` recibe un valor JSON que no es texto (número, booleano, objeto o arreglo), la
  API responde `400` con la respuesta predeterminada del framework, sin personalizarla.
- Cuando `observaciones` está ausente, es `null`, está vacío o contiene solo espacios, el PDF no
  muestra la sección ni su título. Estos casos no generan errores de validación.
- Compatibilidad: el cambio es aditivo. Las órdenes que no envían `observaciones` (como
  `samples/installation-order.json`) siguen siendo válidas y producen el mismo contenido que hoy.
  No cambia ningún campo, validación ni respuesta existente. Hoy un `observaciones` no textual se
  ignora (es un campo desconocido) y responde `200`; tras el cambio responde `400`, lo que solo
  afecta a clientes que ya enviaban un campo que el contrato no definía.

## Capabilities

### New Capabilities
<!-- Ninguna. -->

### Modified Capabilities
- `work-order-pdf`: se agrega el campo opcional `observaciones` al contrato de la orden y el
  requisito de mostrar la sección `Observaciones` en el PDF solo cuando tiene contenido.

## Impact

- Código: `src/OrdersPdf.Api/WorkOrder.cs` (nueva propiedad) y `src/OrdersPdf.Api/WorkOrderPdf.cs`
  (nueva sección condicional). `WorkOrderValidator.cs` y `Program.cs` no cambian.
- Pruebas: nuevas pruebas de integración en `tests/OrdersPdf.Tests/WorkOrderPdfEndpointTests.cs`.
- API pública: contrato ampliado de forma compatible; sin cambios en endpoints ni códigos de estado.
- Dependencias: ninguna nueva.
- Fuera de alcance: límite de longitud de `observaciones`, formato enriquecido del texto,
  observaciones por material y modificación de `samples/installation-order.json`.
