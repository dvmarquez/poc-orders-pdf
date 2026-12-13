# Design

## Context

- `WorkOrderPdf.Generate` arma el contenido en una sola `Column`. Al inicio normaliza la lista con
  `var materials = order.Materials ?? [];`, así que una lista `null` y un campo ausente ya se tratan
  igual que una lista vacía: se muestra `Sin materiales registrados`.
- Después del bloque de materiales (`if/else` entre el mensaje y la tabla) viene la sección
  condicional `Observaciones`. Ese es el punto donde corresponde la nueva línea.
- Las etiquetas de los datos generales se muestran con el helper `LabeledValue`, que escribe
  `"<etiqueta>: "` en negrita seguido del valor.
- Requisitos: ver `specs/work-order-pdf/spec.md`. Motivación: ver `proposal.md`.

## Goals / Non-Goals

**Goals:**
- Agregar la línea del total con un único cambio en `WorkOrderPdf.Generate`.

**Non-Goals:**
- Cambiar el modelo `WorkOrder`, el validador o el endpoint.
- Validar los elementos de `materiales` (por ejemplo, elementos `null` dentro de la lista). El
  comportamiento actual ante esos casos no cambia y queda fuera de este cambio.

## Decisions

### 1. Contar los elementos de la lista ya normalizada
`N` es `materials.Count` sobre la variable `materials` existente. Así los casos vacía, `null` y
ausente dan `0` sin lógica adicional, y el total no depende de `cantidad`, `unidad` ni
`descripcion`.
*Alternativa:* sumar `cantidad` o agrupar por `descripcion` → contradice el requisito, que cuenta
elementos.

### 2. Línea con `LabeledValue`, fuera del `if/else` de materiales
Se llama a `LabeledValue(column, "Total de ítems de materiales", materials.Count.ToString(CultureInfo.InvariantCulture))`
inmediatamente después del `if/else` de materiales y antes de la sección `Observaciones`. Al estar
fuera del `if/else`, se muestra tanto después de la tabla como después del mensaje
`Sin materiales registrados`, y siempre antes de `Observaciones`.

Se reutiliza `LabeledValue` para mantener el mismo estilo `etiqueta: valor` que los datos
generales. La extracción de texto de las pruebas une las palabras de la línea con un espacio, así
que la línea extraída es exactamente `Total de ítems de materiales: N`, independientemente de la
negrita.
*Alternativa:* un texto plano `$"Total de ítems de materiales: {n}"` → igualmente válido, pero
introduce un segundo estilo para el mismo tipo de dato.
*Alternativa:* agregar la línea como fila final de la tabla → no existe cuando no hay materiales y
mezclaría el total con las filas de datos.

## Risks / Trade-offs

- [La spec vigente "Orden sin materiales" menciona solo lista vacía o ausente, no `null`] → el
  código ya muestra `Sin materiales registrados` con `null`, pero ese comportamiento no está
  especificado. Este cambio especifica el total `0` con `null` y no amplía el requisito existente;
  por eso los escenarios de ubicación usan `"materiales": []` y no `null`. Si se desea, puede
  especificarse en un cambio aparte.
- [El texto de la línea depende de cómo PdfPig agrupa las palabras] → las pruebas reutilizan el
  helper `ReadPdfLinesAsync`, que ya verifica con éxito líneas `etiqueta: valor` similares.
