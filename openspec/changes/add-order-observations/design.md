# Design

## Context

- El modelo `WorkOrder` es un `record` con propiedades en inglés y `[JsonPropertyName]` en español.
  System.Text.Json ignora los campos ausentes y deja `null` en propiedades anulables.
- `WorkOrderPdf.Generate` construye el contenido en una sola `Column`. El bloque de materiales
  termina con `return` cuando la lista está vacía, por lo que todo lo que se agregue después de ese
  punto no se mostraría en órdenes sin materiales.
- Requisitos: ver `specs/work-order-pdf/spec.md`. Motivación: ver `proposal.md`.

## Goals / Non-Goals

**Goals:**
- Agregar la sección de observaciones con el menor cambio posible en el modelo y en el generador.

**Non-Goals:**
- Validar `observaciones` (longitud, caracteres). No se modifica `WorkOrderValidator`.
- Personalizar la respuesta si `observaciones` no es un texto JSON (número, booleano, objeto o
  arreglo): falla la deserialización y queda el `400` por defecto del framework, igual que con
  otros tipos inválidos. Solo se verifica el código `400` y que no se devuelve un PDF (escenario
  "Observaciones con valor no textual"); el cuerpo de esa respuesta no forma parte del contrato.

## Decisions

### 1. Propiedad `Observations` (`string?`) mapeada a `observaciones`
Se agrega `[property: JsonPropertyName("observaciones")] string? Observations = null` como último
parámetro del record `WorkOrder`. Al ser anulable y opcional, las órdenes actuales siguen
deserializándose igual: System.Text.Json asigna el valor predeterminado del parámetro cuando el
campo falta en el JSON.

Valor predeterminado `null`: hoy no hay instanciaciones directas de `WorkOrder` en `src/` ni en
`tests/` (solo lo crea el deserializador), así que no es necesario para compilar. Se declara igual
porque mantiene compatible el constructor posicional ante cualquier uso futuro, sin costo ni efecto
en el comportamiento.
*Alternativa:* parámetro sin valor predeterminado → obligaría a modificar toda instanciación
directa que se agregue sin aportar nada.
*Alternativa:* un objeto anidado (`observaciones { texto }`) → más complejo sin beneficio actual.

### 2. Sección condicional al final del contenido
Si `string.IsNullOrWhiteSpace(order.Observations)` es falso, se agrega el título `Observaciones`
con el mismo estilo que `Materiales` (tamaño 14, negrita, separación superior) y, debajo, el texto.
Se usa la misma comprobación que para `cliente.direccion` para cubrir ausente, `null`, vacío y
en blanco con una sola regla.

El `return` temprano del bloque de materiales se reemplaza por un `if/else` para que la sección
de observaciones se agregue también en órdenes sin materiales (escenario "Observaciones en una
orden sin materiales").
*Alternativa:* agregar las observaciones antes de los materiales → evita tocar el `return`, pero
contradice la ubicación definida en la spec.

### 3. Texto mostrado sin espacios al inicio ni al final
Se muestra `order.Observations.Trim()`. Los saltos de línea internos se conservan tal como llegan;
QuestPDF los representa como líneas separadas y ajusta el texto largo al ancho de la página
(escenarios "Espacios al inicio y al final eliminados" y "Saltos de línea internos conservados").

Verificación del recorte: la extracción de texto con PdfPig separa por palabras e ignora los
espacios, así que el recorte inicial se verifica por posición (la primera palabra del texto empieza
en la misma coordenada horizontal que el título, con tolerancia de 2 puntos, la misma usada para
agrupar líneas). Los espacios finales no producen ningún efecto visible en el PDF; su recorte queda
cubierto por la misma llamada a `Trim()`, sin una aserción propia.

## Risks / Trade-offs

- [Observaciones muy largas ocupan varias páginas] → QuestPDF pagina el contenido de la `Column`
  automáticamente; no se define un límite de longitud en este cambio.
- [QuestPDF podría no dibujar los espacios iniciales] → en ese caso la prueba de posición pasaría
  aun sin `Trim()`. En RED falla de todos modos porque la sección no existe; si en GREEN se observa
  que pasa sin recortar, reportarlo en lugar de forzar la prueba.
- [El texto puede contener caracteres no soportados por la fuente] → mismo riesgo que los demás
  campos de texto libre; fuera del alcance de este cambio.
