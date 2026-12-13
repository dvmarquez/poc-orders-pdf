# Reglas del proyecto

## Contexto

Prueba de concepto para Spec-Driven Development (SDD)
con OpenSpec y desarrollo asistido por agentes de IA.

El proyecto genera PDFs de órdenes de trabajo de una
empresa de telecomunicaciones.

## Stack tecnológico

- .NET 10.
- ASP.NET Core Minimal API.
- xUnit para pruebas.
- WebApplicationFactory para pruebas de integración.
- QuestPDF con licencia Community, únicamente para evaluación.
- PdfPig para extracción y verificación del contenido de PDFs
  durante las pruebas.

## Estructura del proyecto

- `src/OrdersPdf.Api/`: proyecto de la API.
- `tests/OrdersPdf.Tests/`: proyecto de pruebas.
- `samples/`: datos ficticios de ejemplo en formato JSON.
- `openspec/specs/`: especificaciones vigentes.
- `openspec/changes/`: cambios activos.
- `openspec/changes/archive/`: historial de cambios archivados.
- `openspec/config.yaml`: configuración de OpenSpec.
- `OrdersPdf.slnx`: solución en formato XML (.slnx, no .sln).

## Fuentes de verdad

Consultar las siguientes fuentes según el tipo de información:

- Comportamiento esperado: `openspec/specs/`.
- Alcance y comportamiento de un cambio aprobado:
  `openspec/changes/<cambio>/`.
- Implementación existente: `src/`.
- Comportamiento verificado: `tests/`.
- Dependencias y versiones: archivos `.csproj`.
- Ejemplos de datos de entrada: `samples/`.

Antes de implementar un cambio, revisar las especificaciones
vigentes, los artefactos del cambio activo y la implementación
relacionada.

Si existen contradicciones entre las especificaciones, el código
y las pruebas, reportarlas antes de realizar modificaciones
para resolverlas.

No asumir que el comportamiento del código existente representa
necesariamente el comportamiento esperado.

## Contrato de datos

- El comportamiento y los requisitos del contrato de la API
  se establecen en las especificaciones aprobadas.
- Los archivos de `samples/` representan ejemplos ficticios
  del contrato, no su definición completa.
- Mantener en español los nombres de los campos del contrato
  JSON de la API.
- Mantener en inglés los identificadores internos del código.
- No introducir cambios incompatibles en el contrato sin
  una especificación aprobada.

## Principios de desarrollo

- Mantener la solución simple: es una prueba de concepto.
- Implementar únicamente el alcance aprobado.
- Evitar abstracciones y dependencias innecesarias.
- Reutilizar componentes existentes cuando sea apropiado.
- No realizar refactorizaciones ajenas al cambio.
- No introducir nuevas funcionalidades por iniciativa propia.
- No ocultar errores ni debilitar validaciones para conseguir
  que las pruebas pasen.
- Reportar las incertidumbres y los impedimentos encontrados.
- No asumir decisiones de negocio que no estén definidas
  o aprobadas.

## Flujo de trabajo con OpenSpec

El proyecto utiliza el schema estándar `spec-driven` de OpenSpec.

Los artefactos de cada cambio tienen responsabilidades diferentes:

- `proposal.md`: motivación y alcance del cambio.
- `specs/`: requisitos y escenarios del comportamiento esperado.
- `design.md`: decisiones y enfoque técnico.
- `tasks.md`: actividades necesarias para implementar y verificar
  el cambio.

### 1. Exploración

Utilizar `/opsx:explore` cuando existan incertidumbres
funcionales o técnicas relevantes, especialmente en:

- Requerimientos ambiguos.
- Reglas de negocio no definidas.
- Integraciones con sistemas externos.
- Cambios de arquitectura.
- Errores cuya causa no se conoce.
- Cambios con impacto significativo sobre otros componentes.

Durante la exploración:

- Analizar las especificaciones y el código existente.
- Identificar componentes afectados y dependencias.
- Identificar riesgos, restricciones e incertidumbres.
- Presentar alternativas y sus implicaciones.
- Consultar las decisiones funcionales o técnicas relevantes
  que estén pendientes.
- No implementar funcionalidades ni modificar archivos
  del repositorio.
- Solicitar autorización antes de realizar experimentos
  que requieran modificaciones.

La exploración no es obligatoria para cambios simples
cuyo alcance y solución estén suficientemente claros.

### 2. Propuesta

- Crear una rama `proposal/<change>` desde `main` actualizado.
- Generar los artefactos mediante `/opsx:propose` o la skill
  equivalente de OpenSpec.
- Definir requisitos y escenarios verificables.
- Mantener coherencia entre proposal, specs, design y tasks.
- Organizar las tareas siguiendo las fases RED, GREEN,
  REFACTOR y VERIFICATION.
- Incluir un punto explícito de aprobación humana entre
  RED y GREEN.
- Validar la propuesta mediante:

  `openspec validate <cambio> --strict`

- Reportar los resultados reales de la validación.

No iniciar la implementación hasta que la propuesta haya sido
revisada, aprobada e integrada en `main`.

### 3. Implementación

- Crear una rama `feature/<change>` desde `main` actualizado,
  después de integrar la propuesta aprobada.
- Revisar todos los artefactos del cambio.
- Utilizar `/opsx:apply` o la skill equivalente de OpenSpec.
- Ejecutar las tareas respetando las reglas TDD de este archivo.
- Respetar los puntos de aprobación humana.
- No ampliar el alcance del cambio sin autorización.
- No marcar tareas como completadas si no se han ejecutado
  realmente.

La primera ejecución de `/opsx:apply` debe detenerse
al finalizar RED.

### 4. Verificación y archivado

- Verificar la implementación contra los artefactos aprobados.
- Ejecutar las verificaciones técnicas correspondientes.
- Utilizar `/opsx:verify` cuando esté disponible en el perfil
  de OpenSpec configurado.
- Reportar inconsistencias, tareas pendientes y escenarios
  que no hayan podido verificarse.
- No considerar que el cambio está completo únicamente
  porque las pruebas pasan.
- Solicitar autorización humana antes de archivar.
- Utilizar `/opsx:archive` o la skill equivalente una vez
  autorizado.

El archivado debe realizarse antes de integrar el cambio
de implementación en `main`.

## Desarrollo dirigido por pruebas (TDD)

TDD es obligatorio para cambios de comportamiento funcional
y correcciones de errores.

Los cambios exclusivamente documentales o de formato que no
alteren el comportamiento no requieren crear nuevas pruebas
sin una justificación técnica.

Las pruebas deben derivarse de los escenarios definidos
en las especificaciones aprobadas de OpenSpec.

Trabajar con bloques funcionales pequeños y coherentes,
evitando generar grandes cantidades de pruebas antes de
implementar el comportamiento correspondiente.

Cada bloque funcional debe respetar las siguientes fases.

### Fase RED

Objetivo: demostrar mediante pruebas que el comportamiento
esperado todavía no está implementado.

- Ejecutar las pruebas existentes para establecer una línea
  base antes de introducir cambios.
- Si existen fallos previos, reportarlos y solicitar
  instrucciones antes de continuar.
- Identificar los escenarios de OpenSpec correspondientes
  al bloque funcional.
- Crear las pruebas necesarias para verificar dichos escenarios.
- Priorizar comportamientos observables sobre detalles internos
  de implementación.
- Incluir casos positivos, negativos y condiciones límite
  cuando sean relevantes.
- Utilizar aserciones significativas que realmente demuestren
  el cumplimiento del comportamiento esperado.
- Ejecutar las nuevas pruebas.
- Confirmar que fallan por la ausencia o incorrección del
  comportamiento esperado.
- No considerar como RED válido un fallo causado por errores
  accidentales de sintaxis, configuración o infraestructura.
- No implementar el comportamiento de producción.
- No eliminar, deshabilitar ni debilitar pruebas existentes.

Excepción para lenguajes fuertemente tipados:

Se permite crear las estructuras mínimas de producción
necesarias para que las pruebas compilen y puedan ejecutarse,
como interfaces, clases vacías o métodos sin implementación
funcional.

Estas estructuras deben reportarse explícitamente.

Si una prueba nueva pasa antes de implementar el cambio,
investigar y reportar el motivo. No modificarla artificialmente
para provocar un fallo.

### Reporte de RED

Al finalizar RED, presentar un reporte que incluya:

- Resultado de la suite de pruebas inicial.
- Pruebas nuevas creadas.
- Escenarios de OpenSpec cubiertos por cada prueba.
- Resultado de las pruebas nuevas.
- Motivo de cada fallo esperado.
- Archivos modificados.
- Estructuras mínimas de producción creadas, si existen.
- Comandos ejecutados.
- Incertidumbres o impedimentos encontrados.

### Punto de aprobación humana: RED → GREEN

- Detener la ejecución al finalizar RED.
- Esperar una aprobación humana explícita antes de iniciar GREEN.
- No interpretar la finalización de las tareas RED como una
  autorización para continuar.
- No marcar como completada la aprobación humana por
  iniciativa propia.
- No continuar automáticamente con las tareas de GREEN.
- Esta restricción aplica también al ejecutar `/opsx:apply`
  o cualquier skill equivalente de implementación.

### Línea base de pruebas RED aprobadas

Una vez recibida la aprobación humana explícita de RED,
el agente debe establecer una línea base verificable
de las pruebas aprobadas mediante Git.

La aprobación humana de RED autoriza exclusivamente
la creación del commit correspondiente a esta fase.

Antes de iniciar GREEN:

- Revisar el estado del repositorio y los cambios preparados
  para el commit.
- Verificar que los archivos modificados corresponden
  exclusivamente al alcance aprobado de RED.
- No incorporar modificaciones ajenas al cambio.
- Incluir únicamente las pruebas aprobadas, sus funciones
  auxiliares, el registro de tareas y las estructuras mínimas
  de producción expresamente aprobadas, cuando existan.
- Crear un commit con el prefijo `test:`.
- Obtener el hash completo del commit mediante
  `git rev-parse HEAD`.
- Registrar el hash y los resultados de RED en `tasks.md`.
- Verificar que las pruebas coinciden con la línea base creada.
- Comprobar que no existen archivos de pruebas nuevos
  sin rastrear.
- Reportar la creación de la línea base al usuario.

Si no es posible crear o verificar la línea base,
detenerse y reportar el impedimento.

No iniciar GREEN hasta que la línea base esté establecida
y los controles de protección correspondientes estén activos.

No modificar, reemplazar ni eliminar la referencia de la
línea base sin autorización humana.

No realizar push, merge ni otros commits por iniciativa
propia como consecuencia de esta aprobación.

### Fase GREEN

Objetivo: implementar el comportamiento mínimo necesario
para satisfacer las especificaciones y las pruebas aprobadas.

Iniciar únicamente después de recibir la aprobación humana
correspondiente al bloque funcional.

- Implementar lo mínimo necesario para satisfacer el
  comportamiento especificado.
- Ejecutar las pruebas nuevas.
- Ejecutar las pruebas de regresión.
- Corregir la implementación hasta que las pruebas pasen.
- No introducir comportamientos fuera del alcance aprobado.
- No modificar, eliminar, comentar, deshabilitar ni debilitar
  las pruebas previamente aprobadas.
- No modificar las especificaciones aprobadas para adaptarlas
  a la implementación.

Si una prueba o especificación requiere una modificación:

1. Detener la implementación.
2. Explicar el motivo.
3. Identificar el impacto del cambio.
4. Solicitar autorización humana.
5. Volver a validar el comportamiento afectado.

### Fase REFACTOR

Objetivo: mejorar la calidad del código sin modificar
el comportamiento aprobado.

- Revisar la legibilidad y mantenibilidad del código.
- Eliminar duplicación innecesaria.
- Reducir complejidad accidental.
- Mantener la solución simple.
- Respetar las convenciones y arquitectura del proyecto.
- Limitar la refactorización al alcance del cambio.
- Mantener intactas las pruebas aprobadas.
- Ejecutar nuevamente las pruebas después de refactorizar.

No realizar refactorizaciones innecesarias únicamente
para completar esta fase.

Si no se requieren mejoras, reportarlo explícitamente.

### Fase VERIFICATION

Objetivo: comprobar que el cambio cumple las especificaciones
y no introduce regresiones.

- Ejecutar `dotnet build`.
- Ejecutar `dotnet test`.
- Verificar el cumplimiento de los escenarios aprobados.
- Revisar que las pruebas aprobadas no hayan sido modificadas
  sin autorización.
- Revisar que no existan cambios fuera del alcance aprobado.
- Revisar que las tareas marcadas como completadas hayan sido
  ejecutadas realmente.
- Reportar los resultados reales de todas las verificaciones.
- Identificar cualquier escenario que no haya podido verificarse.
- Verificar que el commit RED registrado existe.
- Comprobar que el commit RED pertenece al historial
  de la rama de implementación.
- Comparar el contenido de `tests/` con el commit RED
  aprobado mediante `git diff --exit-code`.
- Comprobar que no existen archivos de pruebas nuevos
  sin rastrear.
- Reportar cualquier diferencia respecto de la línea
  base aprobada.
- No archivar el cambio si existen modificaciones
  no autorizadas respecto de la línea base RED.

No archivar el cambio si existen fallos, inconsistencias
o impedimentos relevantes sin resolver.

### Cambios con múltiples bloques funcionales

Si un cambio requiere varios bloques funcionales:

- Ejecutar RED, aprobación humana, GREEN y REFACTOR
  para cada bloque.
- No utilizar la aprobación de un bloque como autorización
  automática para implementar otro.
- Ejecutar la verificación integral una vez completados
  todos los bloques.

## Control de versiones

- Utilizar Git para mantener la trazabilidad de los cambios.
- Revisar el estado del repositorio antes de modificar archivos.
- Respetar las modificaciones existentes realizadas por el usuario.
- No sobrescribir ni eliminar cambios ajenos a la tarea.
- No reescribir el historial de Git mediante reset, rebase,
  amend o force-push sin autorización expresa.
- No integrar ramas ni aprobar Pull Requests por iniciativa propia.
- No realizar commits ni push sin autorización humana.
- La aprobación explícita de RED autoriza al agente
  a crear exclusivamente el commit de la línea base RED.
- Esta autorización no se extiende a otros commits,
  push, merge ni modificaciones del historial.
- Mantener separados los cambios de propuesta e implementación.

Convenciones de ramas:

- `proposal/<change>`: definición y aprobación del cambio.
- `feature/<change>`: implementación de nuevas funcionalidades.
- `fix/<change>`: corrección de errores.
- `refactor/<change>`: refactorización.
- `chore/<change>`: configuración y mantenimiento.
- `docs/<change>`: documentación.

Utilizar nombres de ramas en inglés y formato kebab-case.
Mantener el mismo identificador del cambio de OpenSpec
en las ramas de propuesta e implementación.

## Comandos del proyecto

Compilar:

    dotnet build

Ejecutar todas las pruebas:

    dotnet test

Ejecutar una prueba específica:

    dotnet test --filter "FullyQualifiedName~NombreClase.NombreMetodo"

Ejecutar la API:

    dotnet run --project src/OrdersPdf.Api

URL local habitual:

    http://localhost:5048

Consultar `src/OrdersPdf.Api/OrdersPdf.Api.http`
para ejemplos de peticiones HTTP.

Validar un cambio de OpenSpec:

    openspec validate <cambio> --strict

## Protección de datos

- Utilizar exclusivamente datos ficticios.
- Nunca utilizar datos reales de clientes.
- No incorporar credenciales, secretos ni información sensible
  en el código, pruebas, documentación o archivos de ejemplo.

## Idioma y convenciones

### Código

Utilizar inglés para:

- Clases.
- Interfaces.
- Métodos.
- Variables.
- Propiedades internas.
- Endpoints.
- Nombres de pruebas.
- Mensajes de error de la API.
- Comentarios en el código.

### Documentación

Utilizar español para:

- Artefactos de OpenSpec: proposal, specs, design y tasks.
- README.
- ADRs.
- Descripciones de Pull Requests.
- Reportes de implementación y verificación.

### Commits

Utilizar mensajes en español con prefijos en inglés,
siguiendo las convenciones de Conventional Commits.

Ejemplos:

- `docs: definir especificación de orden de trabajo`
- `test: agregar pruebas de validación de materiales`
- `feat: generar PDF de orden de trabajo`
- `fix: corregir validación de cantidades`
- `refactor: simplificar generación del PDF`

### Contrato de la API y textos de usuario

- Mantener en español los nombres de los campos JSON
  del contrato de la API.
- Mantener en español los textos que ve el usuario final,
  incluyendo el contenido de los PDFs.
- Los identificadores internos del código permanecen en inglés.

### Formato de OpenSpec

Mantener en inglés los encabezados, palabras clave y estructuras
requeridas por el formato de OpenSpec.

Por ejemplo:

- `## ADDED Requirements`
- `## MODIFIED Requirements`
- `## REMOVED Requirements`
- `## RENAMED Requirements`
- `### Requirement:`
- `#### Scenario:`
- `SHALL`
- `MUST`
- `GIVEN`
- `WHEN`
- `THEN`
- `AND`

El contenido descriptivo debe escribirse en español.

## Aprobaciones humanas

La aprobación humana es obligatoria para:

1. Aprobar la propuesta antes de iniciar su implementación.
2. Aprobar las pruebas RED antes de iniciar GREEN.
3. Autorizar modificaciones de pruebas o especificaciones
   previamente aprobadas.
4. Autorizar cambios fuera del alcance original.
5. Autorizar el archivado de un cambio.
6. Aprobar e integrar los Pull Requests.

El agente no debe asumir, simular ni registrar una aprobación
humana que no haya recibido realmente.