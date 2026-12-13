# Design

## Context

- `Program.cs` es aún la plantilla de `dotnet new webapi`; no hay QuestPDF ni
  `Microsoft.AspNetCore.Mvc.Testing` instalados. `UnitTest1.cs` es una prueba vacía.
- El contrato JSON usa nombres en español (ver `samples/installation-order.json`), pero el código
  debe estar en inglés.
- Requisitos: ver `specs/work-order-pdf/spec.md`. Motivación: ver `proposal.md`.

## Goals / Non-Goals

**Goals:**
- Solución mínima: un endpoint, un modelo, un validador y un generador de PDF en el proyecto API.
- Pruebas de integración de extremo a extremo (HTTP → PDF → texto extraído) que verifiquen cada
  escenario de la spec.

**Non-Goals:**
- Capas de servicio/repositorio, interfaces con una sola implementación, inyección de dependencias
  del generador (es una función pura).
- Validar campos distintos de `numero`, `fecha`, `tipoTrabajo`, `cliente`, `cliente.nombre` y
  `tecnico` (p. ej. los materiales). `cliente.direccion` es opcional y no se valida.
- Personalizar la respuesta ante una `fecha` con formato inválido: falla la deserialización y queda
  el `400` por defecto del framework, igual que con JSON malformado.
- Personalizar la respuesta de JSON malformado (queda el `400` por defecto del framework).

## Decisions

### 1. Modelo con propiedades en inglés y `[JsonPropertyName]` en español
`WorkOrder(Number, Date, WorkType, Customer, Technician, Materials)`, `Customer(Name, Address)` y
`Material(Description, Quantity, Unit)` como `record`, con `[JsonPropertyName("numero")]`, etc.
Cumple la regla "código en inglés" sin romper el contrato.
*Alternativa:* propiedades en español → viola la convención de idioma del código.

`WorkType` se modela como `string?` (no `enum`): así un tipo de trabajo inválido llega al validador
y produce el `400` con `errors.tipoTrabajo` que pide la spec, en lugar de un fallo de
deserialización genérico. `Date` es `DateOnly?`: System.Text.Json lee `yyyy-MM-dd` de forma nativa
y el PDF solo necesita reformatearla; al ser anulable, su ausencia llega al validador. `Customer`
es `Customer?`, y `Customer.Name`, `Customer.Address` y `Technician` son `string?`, para que su
ausencia llegue al validador (o, en el caso de la dirección, al generador del PDF). `Quantity` es `decimal` (admite 1.5 m de cable) y se
muestra sin decimales sobrantes. `Materials` es `List<Material>?`; `null` se trata como vacía.

### 2. Validación manual con `Results.ValidationProblem`
Una función estática `WorkOrderValidator.Validate(WorkOrder) -> Dictionary<string, string[]>` que
devuelve errores con claves del contrato JSON:
- `numero`: ausente, `null`, vacío o en blanco.
- `fecha`: ausente o `null`. Un formato inválido no llega aquí: falla antes, al deserializar.
- `tipoTrabajo`: distinto de `Instalacion`, `Reparacion`, `Retiro` (comparación exacta, ordinal),
  lo que incluye ausente o vacío.
- `cliente`: ausente o `null`. En ese caso no se evalúa `cliente.nombre`.
- `cliente.nombre`: con `cliente` presente, nombre ausente, `null`, vacío o en blanco. La clave
  lleva el punto literal (`errors["cliente.nombre"]`), como hace ASP.NET Core con rutas anidadas.
- `tecnico`: ausente, `null`, vacío o en blanco.

Se acumulan todos los errores. Si hay alguno, el endpoint responde
`Results.ValidationProblem(errors)` (`application/problem+json`) y no genera el PDF.
*Alternativa:* validación integrada de .NET 10 (`AddValidation` + DataAnnotations). Se descarta
porque estas seis reglas no encajan de forma directa en atributos:
- las claves de error deben ser las del contrato JSON (`fecha`, `cliente.nombre`), no los nombres
  de propiedades C# (`Date`, `Customer.Name`), lo que exigiría configuración adicional;
- `tipoTrabajo` requiere una lista de valores permitidos con comparación exacta;
- `cliente.nombre` es condicional: solo se evalúa si `cliente` existe, para no informar dos errores
  por la misma causa.

Una función de unas pocas líneas, que se lee junto a la spec regla por regla, es más simple que
combinar atributos, configuración y reglas personalizadas.

### 3. Generación del PDF con QuestPDF en una clase estática
`WorkOrderPdf.Generate(WorkOrder) -> byte[]` usando `Document.Create(...).GeneratePdf()`.
Diseño: A4, título "Orden de trabajo", bloque de datos con etiquetas (Número, Fecha,
Tipo de trabajo, Cliente, Dirección, Técnico) y tabla de materiales (Descripción, Cantidad,
Unidad), o el texto "Sin materiales registrados" si no hay materiales.

- **Fecha:** `Date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)` (el validador ya
  garantiza que no es `null`). La cultura invariante
  es necesaria: con la cultura del servidor, `/` se reemplazaría por su separador de fecha.
- **Tipo de trabajo:** un `switch` en `WorkOrderPdf` mapea el valor del contrato a la etiqueta
  del PDF: `Instalacion` → `Instalación`, `Reparacion` → `Reparación`, `Retiro` → `Retiro`. El
  validador ya garantiza que solo llegan esos tres valores. El contrato JSON no cambia (sin tildes).
- **Dirección:** si `Customer.Address` es `null`, vacía o en blanco, se muestra `—`.

La licencia se fija una vez al inicio de `Program.cs`:
`QuestPDF.Settings.License = LicenseType.Community;` (solo evaluación, según CLAUDE.md).

### 4. Endpoint
`app.MapPost("/work-orders/pdf", (WorkOrder order) => ...)` en `Program.cs`, que valida y devuelve
`Results.File(bytes, "application/pdf", $"{order.Number}.pdf")`. Se elimina `/weatherforecast`.
Se agrega `public partial class Program;` para que `WebApplicationFactory<Program>` lo encuentre.

### 5. Pruebas: integración con `WebApplicationFactory` + extracción de texto con PdfPig
Las pruebas publican JSON al endpoint real y, para verificar el contenido, extraen el texto del
PDF con el paquete NuGet `PdfPig` (namespace `UglyToad.PdfPig`; solo en el proyecto de pruebas).
El paquete se llama `PdfPig`: el id `UglyToad.PdfPig` en NuGet solo publica versiones
preliminares. `Microsoft.AspNetCore.Mvc.Testing` se fija en 10.0.12, porque la serie 11.x solo
admite net11.0. Así los escenarios de la spec
se prueban por comportamiento observable y no por la estructura interna de QuestPDF.
Un helper agrupa las palabras de PdfPig en líneas visuales: dos palabras están en la misma línea
si sus líneas base difieren en menos de 2 puntos (tolerancia, en lugar de redondear, para no
partir una línea por diferencias mínimas de posición).
Las filas de materiales se verifican completas y en orden: las pruebas toman las tres líneas
siguientes al encabezado de la tabla (`Descripción`, `Cantidad`, `Unidad`) y las comparan con
`Cable de fibra óptica drop 50 m`, `ONT 1 unidad` y `Conector SC/APC 2 unidad`, en lugar de buscar
valores sueltos (`1` o `m` aparecen en otras partes del documento).
Los datos generales se verifican por línea: un helper `LineStartingWith(lines, label)` obtiene la
única línea que empieza con la etiqueta y la prueba comprueba que contiene el valor esperado
(p. ej. `Número` con `OT-2026-000123`), de modo que una etiqueta y un valor sueltos en lugares
distintos del documento no pasan la prueba. El mismo helper verifica la etiqueta del tipo de
trabajo y el `—` en la línea de `Dirección`.
La orden de ejemplo se carga desde `samples/installation-order.json` (copiado al directorio de
salida de pruebas) para no duplicar datos. Las variantes se construyen modificando ese JSON
(`JsonNode`).
*Alternativa:* solo verificar `%PDF` y longitud → no prueba el contenido exigido.

### 6. Orden TDD
Primero se instalan dependencias y se deja la API compilando con el endpoint existente en forma de
esqueleto que responde `501 Not Implemented`; luego se escriben **todas** las pruebas, se ejecutan
y se confirma que fallan por aserción (no por compilación); finalmente se implementa.
El esqueleto evita que el "rojo" sea un error de compilación, que no demuestra nada sobre el
comportamiento.

## Risks / Trade-offs

- [La extracción de texto de PdfPig puede separar o unir palabras según el layout] → Las aserciones
  verifican cada etiqueta con su valor en la misma línea; el diseño del PDF debe mantener cada
  dato general (incluida la dirección) en una sola línea junto a su etiqueta.
- [Caracteres acentuados (`María`, `óptica`) mal codificados en el PDF] → La fuente por defecto de
  QuestPDF cubre Latin-1; la prueba de datos generales lo detectaría.
- [El guion largo `—` (U+2014) está fuera de Latin-1 y podría no tener glifo en la fuente] → La
  prueba "Dirección ausente" lo detectaría; si falla por eso, detenerse y consultar antes de cambiar
  la fuente o el carácter.
- [QuestPDF Community no es apta para producción comercial] → Aceptado: es una prueba de concepto
  de evaluación; documentado en CLAUDE.md.
- [Se elimina `GET /weatherforecast`] → Era solo plantilla; no hay consumidores.
