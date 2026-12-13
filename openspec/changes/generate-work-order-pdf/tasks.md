# Tasks

> Orden TDD pedido explícitamente: primero se escriben **todas** las pruebas (grupo 2), se ejecutan
> y se confirma que fallan por aserción (grupo 3), y recién después se implementa (grupo 4).
> Ninguna prueba se modifica, comenta ni salta para que pase; si alguna parece incorrecta, detenerse y preguntar.

## 1. Preparación (sin comportamiento)

- [x] 1.1 Agregar `QuestPDF` a `src/OrdersPdf.Api` y `Microsoft.AspNetCore.Mvc.Testing` 10.0.12 y `PdfPig` (namespace `UglyToad.PdfPig`) a `tests/OrdersPdf.Tests`; verificar con `dotnet build` sin errores
- [x] 1.2 Copiar `samples/installation-order.json` al directorio de salida de las pruebas (ítem `None`/`Content` con `CopyToOutputDirectory` en el `.csproj` de pruebas); verificar que el archivo aparece en `bin/` tras `dotnet build`
- [x] 1.3 Reemplazar la plantilla de `Program.cs`: quitar `/weatherforecast`, agregar `public partial class Program;` y un esqueleto `MapPost("/work-orders/pdf", ...)` que responda `501 Not Implemented`, junto con los records `WorkOrder`, `Customer` y `Material` (propiedades en inglés con `[JsonPropertyName]` en español); verificar con `dotnet build`
- [x] 1.4 Eliminar `tests/OrdersPdf.Tests/UnitTest1.cs` (prueba vacía de plantilla); verificar con `dotnet build`

## 2. Pruebas (todas antes de implementar)

Clase `WorkOrderPdfEndpointTests` con `WebApplicationFactory<Program>`, que carga la orden de ejemplo
y extrae el texto del PDF con PdfPig (helpers privados en la propia clase de pruebas: uno que agrupa
las palabras por línea con tolerancia de 2 puntos en la línea base y `LineStartingWith(lines, label)`
para verificar cada etiqueta con su valor en la misma línea).

- [x] 2.1 Prueba `PostSampleOrder_ReturnsPdf`: 200, `application/pdf`, cuerpo empieza con `%PDF` (escenario "Orden de instalación de ejemplo"); verificar que compila
- [x] 2.2 Prueba `PostSampleOrder_PdfContainsGeneralData`: cada etiqueta aparece con su valor en la misma línea (`Número`–`OT-2026-000123`, `Fecha`–`11/12/2026`, `Tipo de trabajo`–`Instalación`, `Cliente`–`María Ejemplo`, `Dirección`–`Av. Ficticia N12-34 y Calle Prueba, Quito`, `Técnico`–`Carlos Demo`) (escenario "Datos generales visibles"); verificar que compila
- [x] 2.3 Prueba `PostSampleOrder_PdfContainsMaterialRowsInOrder`: las tres líneas siguientes al encabezado de la tabla (`Skip` + `Take`) son exactamente las tres filas completas (descripción, cantidad y unidad) en el orden recibido (escenario "Materiales listados"); verificar que compila
- [x] 2.4 Pruebas `PostOrderWithEmptyMaterials_ShowsNoMaterialsMessage` y `PostOrderWithoutMaterialsField_ShowsNoMaterialsMessage`: 200 y texto `Sin materiales registrados`; verificar que compilan
- [x] 2.5 Pruebas `PostOrderWithoutNumber_ReturnsBadRequest` y `PostOrderWithBlankNumber_ReturnsBadRequest`: 400, `application/problem+json`, `errors.numero` presente; verificar que compilan
- [x] 2.6 Prueba teórica `PostOrderWithAllowedWorkType_ReturnsPdfWithWorkTypeLabel` (`[Theory]` con pares `Instalacion`/`Instalación`, `Reparacion`/`Reparación`, `Retiro`/`Retiro`): 200 y la línea que empieza con `Tipo de trabajo` contiene la etiqueta (escenario "Tipos válidos aceptados"); verificar que compila
- [x] 2.7 Pruebas `PostOrderWithoutWorkType_ReturnsBadRequest` (campo ausente, `application/problem+json`), `PostOrderWithInvalidWorkType_ReturnsBadRequest` (`Mantenimiento`) y `PostOrderWithMultipleErrors_ReturnsAllErrors` (sin `numero` + `Mantenimiento`): 400 con `errors.tipoTrabajo` (y `errors.numero` en la última); verificar que compilan
- [x] 2.8 Pruebas `PostOrderWithoutCustomer_ReturnsBadRequest` (400, `application/problem+json`, `errors.cliente` presente y `cliente.nombre` ausente), `PostOrderWithBlankCustomerName_ReturnsBadRequest` (400, clave `cliente.nombre`) , `PostOrderWithoutTechnician_ReturnsBadRequest` (400, `errors.tecnico`) y `PostOrderWithBlankTechnician_ReturnsBadRequest` (400, `errors.tecnico`; escenario "Técnico en blanco") (requisito "Cliente y técnico obligatorios"); verificar que compilan
- [x] 2.9 Prueba `PostOrderWithoutDate_ReturnsBadRequest`: 400, `application/problem+json`, `errors.fecha` presente (escenario "Orden sin fecha"); verificar que compila
- [x] 2.10 Prueba `PostOrderWithoutAddress_ShowsDashForAddress`: orden sin `cliente.direccion` → 200 y la línea del PDF con la etiqueta `Dirección` muestra `—` (escenario "Dirección ausente"); verificar que compila

## 3. Confirmar rojo

- [x] 3.1 Ejecutar `dotnet test` y confirmar que **todas** las pruebas del grupo 2 fallan por aserción (el esqueleto responde 501), no por error de compilación; registrar el resultado (número de pruebas fallidas)
- [x] 3.2 Hacer commit con el mensaje "test: pruebas generate-work-order-pdf" y **detenerse para revisión humana** de las pruebas antes de continuar con el grupo 4

## 4. Implementación (mínima para pasar a verde)

- [x] 4.1 Implementar `WorkOrderValidator.Validate` (claves `numero`, `fecha`, `tipoTrabajo`, `cliente`, `cliente.nombre` y `tecnico`; tipos permitidos exactos) y usarlo en el endpoint con `Results.ValidationProblem`; verificar que pasan las pruebas 2.5, 2.7, 2.8 y 2.9 (`dotnet test --filter "FullyQualifiedName~WorkOrderPdfEndpointTests"`)
- [x] 4.2 Fijar `QuestPDF.Settings.License = LicenseType.Community;` en `Program.cs` e implementar `WorkOrderPdf.Generate` con título, datos generales etiquetados (fecha `dd/MM/yyyy`, tipo de trabajo mapeado a su etiqueta, `—` si falta la dirección) y tabla de materiales; devolver `Results.File(..., "application/pdf", ...)`; verificar que pasan 2.1, 2.2, 2.3, 2.6 y 2.10
- [x] 4.3 Mostrar "Sin materiales registrados" cuando `materiales` es vacío o `null`; verificar que pasa 2.4
- [x] 4.4 Ejecutar `dotnet test` completo y confirmar que todas las pruebas pasan sin haber modificado ninguna prueba
- [x] 4.5 Hacer commit con el mensaje "feat: generar PDF de orden de trabajo"

## 5. Cierre

- [ ] 5.1 Reemplazar la petición de `/weatherforecast` en `src/OrdersPdf.Api/OrdersPdf.Api.http` por un `POST /work-orders/pdf` con el JSON de ejemplo; verificar ejecutando la API (`dotnet run --project src/OrdersPdf.Api`) y obteniendo un PDF que se abre correctamente
- [ ] 5.2 Ejecutar `openspec validate generate-work-order-pdf --strict` sin errores

## Workflow follow-up

- Archivar el cambio con `openspec-archive-change` como **último commit del PR de implementación**, antes del merge.
- Verificar que la spec quedó en `openspec/specs/work-order-pdf/spec.md`.
