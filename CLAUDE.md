# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

# Reglas del proyecto

## Contexto
Prueba de concepto para spec-driven development con OpenSpec.
Genera PDFs de órdenes de trabajo de una empresa de telecomunicaciones.

## Stack
- .NET 10, ASP.NET Core minimal API.
- Pruebas con xUnit. Pruebas de integración con WebApplicationFactory.
- Para generar PDF usar QuestPDF con licencia Community (solo evaluación).

## Estructura
- src/OrdersPdf.Api: la API.
- tests/OrdersPdf.Tests: las pruebas (referencia al proyecto de la API).
- samples/: datos de ejemplo en JSON.
- openspec/: specs y cambios de OpenSpec (`config.yaml` con `schema: spec-driven`).
- Solución: `OrdersPdf.slnx` (formato XML nuevo, no `.sln`).

## Estado actual
- Endpoint `POST /work-orders/pdf` en `Program.cs`; lógica en `src/OrdersPdf.Api`:
  `WorkOrder.cs` (modelo), `WorkOrderValidator.cs` (400 con ValidationProblemDetails) y
  `WorkOrderPdf.cs` (PDF con QuestPDF).
- Pruebas de integración en `tests/OrdersPdf.Tests/WorkOrderPdfEndpointTests.cs`
  (WebApplicationFactory + extracción de texto con PdfPig).
- Dependencias: QuestPDF (API); `Microsoft.AspNetCore.Mvc.Testing` 10.0.12 (alineado con
  .NET 10) y el paquete `PdfPig` (namespace `UglyToad.PdfPig`) en pruebas.
- Specs archivadas: `openspec/specs/work-order-pdf/spec.md`.
- La regla que bloquea `tests/` durante la implementación va en `.claude/settings.local.json`
  (depende de la etapa), no en `.claude/settings.json`.

## Modelo de datos
`samples/installation-order.json` define la forma de una orden de trabajo, con nombres de
campos en español: `numero`, `fecha`, `tipoTrabajo`, `cliente { nombre, direccion }`,
`tecnico`, `materiales[] { descripcion, cantidad, unidad }`. Mantener esos nombres en el
contrato JSON de la API.

## Forma de trabajar
- TDD obligatorio: primero escribir la prueba, ejecutarla y confirmar que falla,
  luego implementar lo mínimo para que pase.
- Nunca modificar, comentar ni saltar una prueba para que pase.
  Si una prueba parece incorrecta, detenerse y preguntar.
- Mantener la solución simple: es una prueba de concepto.
- No reescribir el historial de git (reset, rebase, amend) sin consultarme antes.
- Flujo OpenSpec: proponer un cambio (`openspec/changes/<cambio>/` con proposal, design,
  specs y tasks), implementar sus tareas con TDD y archivarlo al terminar
  (pasa a `openspec/changes/archive/` y sus specs a `openspec/specs/`).
  Hay skills para cada paso: `openspec-propose`, `openspec-apply-change`, `openspec-archive-change`.

## Comandos
- Compilar: `dotnet build`
- Probar: `dotnet test`
- Una sola prueba: `dotnet test --filter "FullyQualifiedName~NombreClase.NombreMetodo"`
- Ejecutar la API: `dotnet run --project src/OrdersPdf.Api` (http://localhost:5048).
  `src/OrdersPdf.Api/OrdersPdf.Api.http` tiene peticiones de ejemplo.

## Datos
- Usar solo datos ficticios. Nunca datos reales de clientes.

## Idioma
- Código en inglés: clases, métodos, variables, propiedades, endpoints,
  nombres de pruebas, mensajes de error de la API y comentarios en el código.
- Documentación en español: archivos de OpenSpec (proposal, spec, design,
  tasks), README, ADRs y descripciones de PR.
- Mensajes de commit en español, con el prefijo en inglés
  (ej.: "feat: generar PDF de orden de trabajo").
- Textos que ve el usuario final (contenido del PDF)
  en español.
- En los archivos de OpenSpec, mantener en inglés los encabezados y palabras
  clave de su formato (## ADDED Requirements, ### Requirement:, #### Scenario:,
  SHALL, MUST, WHEN, THEN, AND). Solo el contenido va en español.
