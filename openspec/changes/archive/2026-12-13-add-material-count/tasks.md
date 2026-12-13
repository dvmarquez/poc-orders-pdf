# Tasks

> Un único bloque funcional: línea `Total de ítems de materiales: N` en el PDF. Las pruebas se
> agregan en `tests/OrdersPdf.Tests/WorkOrderPdfEndpointTests.cs` y reutilizan los helpers
> existentes (`LoadSampleOrder`, `PostAsync`, `ReadPdfLinesAsync`, `SingleLineIndex`). Ninguna
> prueba existente se modifica. Todas las pruebas nuevas incluyen `MaterialCount` en su nombre
> para poder filtrarlas.
>
> Todas las pruebas nuevas deben fallar en RED: hoy el PDF no muestra ninguna línea de total, así
> que `SingleLineIndex` no encuentra la línea esperada.

## 1. RED — Pruebas del total de ítems de materiales

### Línea base

- [x] 1.1 Ejecutar `dotnet test` en la rama `feature/add-material-count` (creada desde `main` actualizado, después de integrar la propuesta) y registrar la línea base; si hay fallos previos, reportarlos y detenerse a pedir instrucciones

### Pruebas nuevas

- [x] 1.2 Prueba `PostSampleOrder_ShowsMaterialCountAfterMaterials`: orden de ejemplo → 200, existe una única línea exactamente `Total de ítems de materiales: 3` y su índice es mayor que el de la fila `Conector SC/APC 2 unidad` (requisitos "Total de ítems de materiales en el PDF" y "Ubicación del total de ítems de materiales", escenarios "Total de la orden de ejemplo" y "Total después de la tabla de materiales"). Fallo esperado: no existe la línea del total; verificar que compila
- [x] 1.3 Prueba `PostOrderWithRepeatedMaterials_MaterialCountCountsEachItem`: `materiales` con los tres elementos del escenario (dos `Conector SC/APC` con cantidades `10` y `2`, y `Cable de fibra óptica drop` con `0.5` `m`) → 200 y una única línea exactamente `Total de ítems de materiales: 3` (requisito "Total de ítems de materiales en el PDF", escenario "Total independiente de cantidades, unidades y descripciones repetidas"). Fallo esperado: no existe la línea del total; verificar que compila
- [x] 1.4 Prueba teórica `PostOrderWithMaterials_MaterialCountMatchesItemCount` con `[Theory]` e `[InlineData(1)]` e `[InlineData(5)]`: el parámetro indica cuántos elementos tomar, en orden, de la lista de cinco materiales del escenario "Total con cinco materiales" (`Cable de fibra óptica drop` 50 m, `ONT` 1 unidad, `Conector SC/APC` 2 unidad, `Roseta óptica` 1 unidad, `Grapa para cable` 20 unidad); con 1 se obtiene exactamente la lista del escenario "Total con un material". → 200 y una única línea exactamente `Total de ítems de materiales: N`, con `N` igual al parámetro (requisito "Total de ítems de materiales en el PDF", escenarios "Total con un material" y "Total con cinco materiales"). Evita que un total constante satisfaga las pruebas. Fallo esperado: no existe la línea del total; verificar que compila
- [x] 1.5 Prueba teórica `PostOrderWithoutMaterials_ShowsZeroMaterialCount` con `[Theory]` para tres casos: `"materiales": []`, `"materiales": null` y campo `materiales` eliminado → 200 y una única línea exactamente `Total de ítems de materiales: 0` (requisito "Total de ítems de materiales en el PDF", escenarios "Total con lista de materiales vacía", "Total con lista de materiales nula" y "Total con campo materiales ausente"). Fallo esperado: no existe la línea del total; verificar que compila
- [x] 1.6 Prueba `PostOrderWithEmptyMaterials_ShowsMaterialCountAfterNoMaterialsMessage`: `"materiales": []` → 200 y el índice de la línea `Total de ítems de materiales: 0` es mayor que el de la línea `Sin materiales registrados` (requisito "Ubicación del total de ítems de materiales", escenario "Total después del mensaje sin materiales"). Fallo esperado: no existe la línea del total; verificar que compila
- [x] 1.7 Prueba `PostOrderWithObservations_ShowsMaterialCountBeforeObservations`: orden de ejemplo con `"observaciones": "Cliente solicita visita en horario de la tarde"` → 200 y el índice de `Total de ítems de materiales: 3` es mayor que el de `Conector SC/APC 2 unidad` y menor que el del título `Observaciones` (requisito "Ubicación del total de ítems de materiales", escenario "Total antes de las observaciones con materiales"). Fallo esperado: no existe la línea del total; verificar que compila
- [x] 1.8 Prueba `PostOrderWithObservationsAndNoMaterials_ShowsMaterialCountBeforeObservations`: `"materiales": []` y las mismas observaciones → 200 y el índice de `Total de ítems de materiales: 0` es mayor que el de `Sin materiales registrados` y menor que el del título `Observaciones` (requisito "Ubicación del total de ítems de materiales", escenario "Total antes de las observaciones sin materiales"). Fallo esperado: no existe la línea del total; verificar que compila

### Confirmación y reporte

- [x] 1.9 Ejecutar `dotnet test --filter "FullyQualifiedName~MaterialCount"` y confirmar que 1.2 a 1.8 fallan por aserción porque no existe la línea del total, no por compilación ni infraestructura. Ejecutar también `dotnet test` completo y confirmar que las pruebas existentes siguen pasando. Si alguna prueba nueva pasa, investigar y reportar el motivo sin modificarla
- [x] 1.10 Presentar el reporte de RED definido en `AGENTS.md` (línea base, pruebas nuevas, escenarios cubiertos, resultado y motivo de fallo de cada prueba, archivos modificados, comandos ejecutados, incertidumbres). No se requieren estructuras mínimas de producción: las pruebas envían JSON y compilan sin cambios en `src/`

## 2. Aprobación humana RED → GREEN

- [x] 2.1 **Detenerse** y esperar la aprobación humana explícita de las pruebas RED antes de iniciar GREEN. El agente no marca esta tarea por iniciativa propia

## 3. Línea base de pruebas RED aprobadas

- [x] 3.1 Revisar `git status` y confirmar que los cambios corresponden únicamente al alcance aprobado de RED: `tests/OrdersPdf.Tests/WorkOrderPdfEndpointTests.cs` y `openspec/changes/add-material-count/tasks.md`. Preparar únicamente esos archivos, nombrándolos de forma explícita con `git add <archivo>` (sin `git add .` ni `git add -A`). Después de prepararlos y antes de ejecutar el commit, revisar `git diff --cached --stat` y `git diff --cached` y confirmar que no incluyen cambios ajenos; si los incluyen, detenerse y reportarlo. Crear el commit con el prefijo `test:` (por ejemplo, `test: agregar pruebas del total de ítems de materiales`); verificar con `git log -1` que el commit existe
- [x] 3.2 Obtener el hash completo con `git rev-parse HEAD` y registrarlo en `tasks.md` junto con el resultado de RED (sección "Registro de la línea base RED" al final de este archivo); verificar que el hash registrado coincide con la salida del comando
- [x] 3.3 Verificar la integridad de la línea base RED: `git diff --exit-code <hash> -- tests/` sin diferencias y `git status --porcelain -- tests/` sin archivos de pruebas nuevos sin rastrear. Reportar los resultados reales de ambos comandos. Si alguna comprobación falla, no continuar y reportar el impedimento
- [x] 3.4 **Detenerse** y esperar la confirmación humana de que la protección de escritura sobre `tests/` configurada en `.claude/settings.local.json` está activa. El agente no modifica ese archivo ni marca esta tarea por iniciativa propia. No iniciar GREEN sin esta confirmación

## 4. GREEN — Implementación mínima

- [x] 4.1 En `src/OrdersPdf.Api/WorkOrderPdf.cs`, inmediatamente después del `if/else` de materiales y antes de la sección `Observaciones`, agregar `LabeledValue(column, "Total de ítems de materiales", materials.Count.ToString(CultureInfo.InvariantCulture))`; verificar con `dotnet test --filter "FullyQualifiedName~MaterialCount"` que pasan 1.2 a 1.8
- [x] 4.2 Ejecutar `dotnet test` completo y confirmar que todas las pruebas pasan sin haber modificado ninguna prueba aprobada

## 5. REFACTOR

- [x] 5.1 Revisar el cambio en `WorkOrderPdf.cs` (legibilidad y coherencia de estilo) y refactorizar solo si aporta claridad; si no se requieren mejoras, reportarlo explícitamente. Verificar con `dotnet test` completo

## 6. VERIFICATION

- [x] 6.1 Ejecutar `dotnet build` sin errores ni advertencias nuevas y `dotnet test` con todas las pruebas en verde; reportar los resultados reales
- [x] 6.2 Comprobar que cada escenario de `specs/work-order-pdf/spec.md` tiene su prueba (1.2 a 1.8) y que las tareas marcadas como completadas se ejecutaron realmente
- [x] 6.3 Verificar la línea base RED: el commit registrado existe y `git cat-file -t <hash>` devuelve exactamente `commit`, pertenece al historial de la rama (`git merge-base --is-ancestor <hash> HEAD`), `git diff --exit-code <hash> -- tests/` no muestra diferencias y `git status --porcelain -- tests/` no muestra archivos de pruebas nuevos sin rastrear; reportar cualquier diferencia y no archivar si existe
- [x] 6.4 Comprobar que no hay cambios fuera del alcance (`git diff main --stat`: solo `WorkOrderPdf.cs`, el archivo de pruebas y los artefactos del cambio) y que `samples/installation-order.json`, `WorkOrder.cs`, `WorkOrderValidator.cs` y `Program.cs` no cambiaron
- [x] 6.5 Ejecutar `openspec validate add-material-count --strict` sin errores

## Registro de la línea base RED

- Commit RED: `0c1a661dcc0037fcc4ab615ea2d77d049cd45d8a` (`test: agregar pruebas del total de ítems de materiales`), rama `feature/add-material-count`.
- Línea base previa a RED: 31 pruebas superadas, 0 con error.
- Pruebas nuevas (`FullyQualifiedName~MaterialCount`): 7 pruebas, 10 ejecuciones; las 10 fallan por aserción (`Assert.Single()` no encuentra la línea `Total de ítems de materiales: N`), con respuesta `200`.
- Suite completa tras RED: 41 pruebas; 31 superadas y 10 con error (todas nuevas).

## Workflow follow-up

- Solicitar autorización humana para archivar el cambio y archivarlo con `/opsx:archive` antes de integrar la rama de implementación en `main`, conservando el registro de la línea base RED.
