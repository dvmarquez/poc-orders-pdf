# Tasks

> Un único bloque funcional: sección `Observaciones` en el PDF. Las pruebas se agregan en
> `tests/OrdersPdf.Tests/WorkOrderPdfEndpointTests.cs` reutilizando los helpers existentes
> (`LoadSampleOrder`, `PostAsync`, `ReadPdfLinesAsync`). Ninguna prueba existente se modifica.
> Texto de ejemplo para las pruebas: `Cliente solicita visita en horario de la tarde`.
>
> Las pruebas nuevas se dividen en dos grupos:
> - **Deben fallar en RED** (1.2 a 1.6): describen comportamiento que todavía no existe.
> - **Protegen comportamiento existente** (1.7 y 1.8): pueden pasar desde el principio, porque el
>   PDF actual nunca muestra la sección `Observaciones`. Su función es evitar regresiones en GREEN.

## 1. RED — Pruebas de observaciones

### Línea base

- [ ] 1.1 Ejecutar `dotnet test` en la rama `feature/add-order-observations` (creada desde `main` actualizado) y registrar la línea base; si hay fallos previos, reportarlos y detenerse a pedir instrucciones

### Pruebas que deben fallar en RED

- [ ] 1.2 Prueba `PostOrderWithObservations_ShowsObservationsSectionAfterMaterials`: orden de ejemplo con `observaciones` → 200, existe una única línea `Observaciones`, la línea siguiente contiene el texto y el índice del título es mayor que el de la fila `Conector SC/APC 2 unidad` (requisito "Sección de observaciones en el PDF", escenario "Observaciones con contenido"). Fallo esperado: no existe la línea `Observaciones`; verificar que compila
- [ ] 1.3 Prueba `PostOrderWithObservationsAndNoMaterials_ShowsObservationsSection`: `"materiales": []` y `observaciones` → 200, contiene `Sin materiales registrados` y, después de esa línea, el título `Observaciones` seguido del texto (requisito "Sección de observaciones en el PDF", escenario "Observaciones en una orden sin materiales"). Fallo esperado: no existe la línea `Observaciones`; verificar que compila
- [ ] 1.4 Prueba `PostOrderWithPaddedObservations_ShowsTrimmedText`: `"observaciones": "   Cliente solicita visita en horario de la tarde   "` → 200, la línea siguiente al título es exactamente el texto sin espacios y la primera palabra del texto empieza en la misma coordenada horizontal que el título `Observaciones` (tolerancia de 2 puntos). Requiere un helper privado nuevo en la clase de pruebas que devuelva la posición izquierda de la primera palabra de una línea (requisito "Formato del texto de observaciones", escenario "Espacios al inicio y al final eliminados"). Fallo esperado: no existe la línea `Observaciones`; verificar que compila
- [ ] 1.5 Prueba `PostOrderWithMultilineObservations_KeepsLineBreaks`: `"observaciones": "Llamar antes de llegar\nPortón de color verde"` → 200 y las dos líneas siguientes al título son exactamente `Llamar antes de llegar` y `Portón de color verde`, en ese orden (requisito "Formato del texto de observaciones", escenario "Saltos de línea internos conservados"). Fallo esperado: no existe la línea `Observaciones`; verificar que compila
- [ ] 1.6 Prueba teórica `PostOrderWithNonTextObservations_ReturnsBadRequest` con `[Theory]` para `123`, `true`, `{}` y `[]` → 400 y el `Content-Type` no es `application/pdf`, sin verificar el cuerpo (requisito "Observaciones con un valor que no es texto", escenario "Observaciones con valor no textual"). Fallo esperado: hoy el campo es desconocido, se ignora y la respuesta es 200 con un PDF; verificar que compila

### Pruebas que protegen comportamiento existente (pueden pasar en RED)

- [ ] 1.7 Prueba `PostSampleOrderWithoutObservations_HidesObservationsSection`: orden de ejemplo sin el campo → 200 y el texto del PDF no contiene `Observaciones` (requisito "Observaciones opcionales", escenario "Observaciones ausentes"); verificar que compila
- [ ] 1.8 Prueba teórica `PostOrderWithEmptyObservations_HidesObservationsSection` con `[Theory]` para `null`, `""` y `"   "` → 200 y el texto del PDF no contiene `Observaciones` (requisito "Observaciones opcionales", escenarios "Observaciones nulas", "Observaciones vacías" y "Observaciones en blanco"); verificar que compila

### Confirmación y reporte

- [ ] 1.9 Ejecutar `dotnet test --filter "FullyQualifiedName~Observations"` y confirmar que 1.2 a 1.6 fallan por aserción por el motivo indicado en cada una, no por compilación ni infraestructura, y que 1.7 y 1.8 pasan. Si alguna prueba del primer grupo pasa, o alguna del segundo falla, investigar y reportar el motivo sin modificarla
- [ ] 1.10 Presentar el reporte de RED definido en `AGENTS.md` (línea base, pruebas nuevas, escenarios cubiertos, resultado de cada prueba separando ambos grupos, motivo de cada fallo, archivos modificados, comandos ejecutados). No se requieren estructuras mínimas de producción: las pruebas envían JSON y compilan sin cambios en `src/`

## 2. Aprobación humana RED → GREEN

- [ ] 2.1 **Detenerse** y esperar la aprobación humana explícita de las pruebas RED antes de iniciar GREEN. El agente no marca esta tarea por iniciativa propia

## 3. GREEN — Implementación mínima

- [ ] 3.1 Agregar `[property: JsonPropertyName("observaciones")] string? Observations = null` como último parámetro del record `WorkOrder` en `src/OrdersPdf.Api/WorkOrder.cs`; verificar con `dotnet build` y que pasa 1.6
- [ ] 3.2 En `src/OrdersPdf.Api/WorkOrderPdf.cs`, reemplazar el `return` temprano del bloque de materiales por `if/else` y agregar al final la sección `Observaciones` (título con el estilo de `Materiales` y texto `Trim()`) solo cuando `!string.IsNullOrWhiteSpace(order.Observations)`; verificar que pasan 1.2 a 1.5 y que 1.7 y 1.8 siguen pasando
- [ ] 3.3 Ejecutar `dotnet test` completo y confirmar que todas las pruebas pasan sin haber modificado ninguna prueba aprobada

## 4. REFACTOR

- [ ] 4.1 Revisar los cambios de `WorkOrderPdf.cs` (legibilidad, duplicación del estilo de títulos de sección) y refactorizar solo si aporta claridad; si no se requieren mejoras, reportarlo explícitamente. Verificar con `dotnet test` completo

## 5. VERIFICATION

- [ ] 5.1 Ejecutar `dotnet build` sin errores ni advertencias nuevas y `dotnet test` con todas las pruebas en verde; reportar los resultados reales
- [ ] 5.2 Comprobar que cada escenario de `specs/work-order-pdf/spec.md` tiene su prueba (1.2 a 1.8) y que `git diff main -- tests/` solo agrega pruebas y helpers nuevos (ninguna prueba existente modificada)
- [ ] 5.3 Comprobar que no hay cambios fuera del alcance (`git diff main --stat`: solo `WorkOrder.cs`, `WorkOrderPdf.cs`, el archivo de pruebas y los artefactos del cambio) y que `samples/installation-order.json` no cambió
- [ ] 5.4 Ejecutar `openspec validate add-order-observations --strict` sin errores

## Workflow follow-up

- Solicitar autorización humana para archivar el cambio y archivarlo con `/opsx:archive` antes de integrar la rama de implementación en `main`.
