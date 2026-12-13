# Proposal

## Why

La prueba de concepto necesita su primera capacidad real: convertir una orden de trabajo
(instalación, reparación o retiro) recibida en JSON en un documento PDF imprimible para el
técnico y el cliente. Hoy la API solo contiene la plantilla `/weatherforecast`.

## What Changes

- Nuevo endpoint `POST /work-orders/pdf` que recibe una orden de trabajo en JSON con el
  contrato de `samples/installation-order.json` (campos en español: `numero`, `fecha`,
  `tipoTrabajo`, `cliente { nombre, direccion }`, `tecnico`, `materiales[]`) y responde
  `200 OK` con `application/pdf`.
- El PDF muestra número, fecha, tipo de trabajo, cliente (nombre y dirección), técnico y una
  tabla de materiales (descripción, cantidad, unidad). Los textos del PDF están en español:
  la fecha en formato `dd/MM/yyyy` y el tipo de trabajo con tilde (`Instalación`, `Reparación`,
  `Retiro`), aunque el contrato JSON lo reciba sin tilde.
- Si la orden no tiene materiales, el PDF muestra "Sin materiales registrados" en lugar de la tabla.
- `cliente.direccion` es opcional: si falta, el PDF muestra "—" junto a la etiqueta Dirección.
- Validación de entrada con respuesta `400 Bad Request` (ValidationProblemDetails):
  - `numero` ausente o vacío → error que nombra el campo `numero`.
  - `fecha` ausente → error que nombra el campo `fecha`.
  - `tipoTrabajo` ausente o distinto de `Instalacion`, `Reparacion` o `Retiro` → error que
    nombra el campo `tipoTrabajo`.
  - `cliente` ausente, o `cliente.nombre` o `tecnico` ausente o vacío → error que nombra el
    campo (`cliente`, `cliente.nombre` o `tecnico`).
- Se elimina el endpoint de plantilla `/weatherforecast` y la prueba vacía `UnitTest1.cs`.
- Se agregan las dependencias QuestPDF (licencia Community), `Microsoft.AspNetCore.Mvc.Testing`
  10.0.12 y la librería de lectura de PDF `PdfPig` solo para pruebas.

## Capabilities

### New Capabilities
- `work-order-pdf`: generación de un PDF a partir de una orden de trabajo recibida por la API,
  incluyendo el contenido del documento y la validación de la orden recibida.

### Modified Capabilities
<!-- Ninguna: no existen specs archivadas. -->

## Impact

- Código: `src/OrdersPdf.Api/Program.cs` (reemplaza la plantilla), nuevos tipos para la orden y
  el generador de PDF; `src/OrdersPdf.Api/OrdersPdf.Api.http` (petición de ejemplo).
- Pruebas: nuevas pruebas de integración con `WebApplicationFactory` en `tests/OrdersPdf.Tests`.
- API pública: nuevo endpoint `POST /work-orders/pdf`; desaparece `GET /weatherforecast`.
- Dependencias: `QuestPDF` (API), `Microsoft.AspNetCore.Mvc.Testing` 10.0.12 (alineado con
  .NET 10; la serie 11.x solo admite net11.0) y `PdfPig` (paquete NuGet `PdfPig`, namespace
  `UglyToad.PdfPig`; el id `UglyToad.PdfPig` en NuGet solo tiene versiones preliminares) (pruebas).
- Fuera de alcance: persistencia de órdenes, autenticación, validación de campos distintos de
  `numero`, `fecha`, `tipoTrabajo`, `cliente`, `cliente.nombre` y `tecnico`, diseño visual elaborado del PDF (logo, estilos corporativos).
