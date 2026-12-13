# work-order-pdf Specification

## Purpose

Permite obtener, a partir de una orden de trabajo enviada en JSON a la API, un documento PDF
con sus datos (número, fecha, tipo de trabajo, cliente, técnico y materiales) listo para imprimir.

## Requirements

### Requirement: Generar PDF de una orden de trabajo válida
El sistema SHALL exponer `POST /work-orders/pdf`, que recibe una orden de trabajo en JSON con los
campos `numero`, `fecha`, `tipoTrabajo`, `cliente { nombre, direccion }`, `tecnico` y
`materiales[] { descripcion, cantidad, unidad }`, y SHALL responder `200 OK` con
`Content-Type: application/pdf` y un documento PDF válido en el cuerpo.

#### Scenario: Orden de instalación de ejemplo
- **WHEN** se envía a `POST /work-orders/pdf` el contenido de `samples/installation-order.json`
- **THEN** la respuesta tiene estado `200`
- **AND** el `Content-Type` es `application/pdf`
- **AND** el cuerpo comienza con la firma `%PDF`

### Requirement: Contenido de los datos generales en el PDF
El PDF SHALL mostrar el número de la orden, la fecha, el tipo de trabajo, el nombre y la dirección
del cliente y el nombre del técnico, cada uno con su etiqueta en español: `Número`, `Fecha`,
`Tipo de trabajo`, `Cliente`, `Dirección` y `Técnico`. La fecha, recibida como `yyyy-MM-dd`,
SHALL mostrarse en formato `dd/MM/yyyy`. El tipo de trabajo SHALL mostrarse con su etiqueta en
español con tilde: `Instalacion` → `Instalación`, `Reparacion` → `Reparación`, `Retiro` → `Retiro`.

#### Scenario: Datos generales visibles
- **WHEN** se genera el PDF de `samples/installation-order.json`
- **THEN** el texto del PDF contiene las etiquetas `Número`, `Fecha`, `Tipo de trabajo`, `Cliente`, `Dirección` y `Técnico`
- **AND** contiene los valores `OT-2026-000123`, `11/12/2026`, `Instalación`, `María Ejemplo`, `Av. Ficticia N12-34 y Calle Prueba, Quito` y `Carlos Demo`

### Requirement: Dirección del cliente opcional
`cliente.direccion` es opcional. Cuando está ausente, es `null` o está vacía o en blanco, el sistema
SHALL generar el PDF igualmente y SHALL mostrar `—` junto a la etiqueta `Dirección`.

#### Scenario: Dirección ausente
- **WHEN** se envía una orden válida con `"cliente": { "nombre": "María Ejemplo" }` (sin `direccion`)
- **THEN** la respuesta tiene estado `200`
- **AND** la línea del PDF con la etiqueta `Dirección` muestra `—` como valor

### Requirement: Tabla de materiales en el PDF
Cuando la orden tiene materiales, el PDF SHALL mostrar una tabla con columnas de descripción,
cantidad y unidad, con una fila por material en el orden recibido.

#### Scenario: Materiales listados
- **WHEN** se genera el PDF de `samples/installation-order.json`
- **THEN** el PDF contiene exactamente tres filas de materiales, cada una con su descripción, cantidad y unidad juntas
- **AND** las filas aparecen en este orden: `Cable de fibra óptica drop` · `50` · `m`; `ONT` · `1` · `unidad`; `Conector SC/APC` · `2` · `unidad`

### Requirement: Orden sin materiales
Cuando la lista `materiales` está vacía o ausente, el PDF SHALL mostrar el texto
"Sin materiales registrados" en lugar de la tabla de materiales.

#### Scenario: Lista de materiales vacía
- **WHEN** se envía una orden válida con `"materiales": []`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene `Sin materiales registrados`

#### Scenario: Campo materiales ausente
- **WHEN** se envía una orden válida sin el campo `materiales`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene `Sin materiales registrados`

### Requirement: Número de orden obligatorio
El sistema MUST rechazar una orden cuyo `numero` esté ausente, sea `null` o esté vacío o en blanco,
respondiendo `400 Bad Request` con un cuerpo `application/problem+json` cuyo objeto `errors`
incluya la clave `numero`. El sistema SHALL NOT generar el PDF.

#### Scenario: Orden sin número
- **WHEN** se envía una orden sin el campo `numero`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo es `application/problem+json` con `errors.numero`

#### Scenario: Número en blanco
- **WHEN** se envía una orden con `"numero": "  "`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo contiene `errors.numero`

### Requirement: Fecha obligatoria
El sistema MUST rechazar una orden cuya `fecha` esté ausente o sea `null`, respondiendo
`400 Bad Request` con un cuerpo `application/problem+json` cuyo objeto `errors` incluya la clave
`fecha`. El sistema SHALL NOT generar el PDF.

#### Scenario: Orden sin fecha
- **WHEN** se envía una orden sin el campo `fecha`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo es `application/problem+json` con `errors.fecha`

### Requirement: Tipo de trabajo permitido
El sistema MUST aceptar como `tipoTrabajo` solo los valores exactos `Instalacion`, `Reparacion` o
`Retiro`. Cualquier otro valor, incluido ausente o vacío, SHALL responder `400 Bad Request` con
`application/problem+json` cuyo objeto `errors` incluya la clave `tipoTrabajo`. El sistema
SHALL NOT generar el PDF.

#### Scenario: Tipos válidos aceptados
- **WHEN** se envía una orden válida con `tipoTrabajo` igual a `Instalacion`, `Reparacion` o `Retiro`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene la etiqueta correspondiente: `Instalación`, `Reparación` o `Retiro`

#### Scenario: Tipo de trabajo ausente
- **WHEN** se envía una orden sin el campo `tipoTrabajo`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo es `application/problem+json` con `errors.tipoTrabajo`

#### Scenario: Tipo no permitido
- **WHEN** se envía una orden con `"tipoTrabajo": "Mantenimiento"`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo contiene `errors.tipoTrabajo`

#### Scenario: Varios errores a la vez
- **WHEN** se envía una orden sin `numero` y con `"tipoTrabajo": "Mantenimiento"`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo contiene `errors.numero` y `errors.tipoTrabajo`

### Requirement: Cliente y técnico obligatorios
El sistema MUST rechazar una orden sin `cliente`, o cuyo `cliente.nombre` o `tecnico` esté
ausente, `null`, vacío o en blanco, respondiendo `400 Bad Request` con `application/problem+json`
cuyo objeto `errors` incluya la clave `cliente`, `cliente.nombre` o `tecnico` según el caso.
El sistema SHALL NOT generar el PDF.

#### Scenario: Orden sin cliente
- **WHEN** se envía una orden sin el campo `cliente`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo es `application/problem+json` con `errors.cliente`
- **AND** `errors` no contiene la clave `cliente.nombre`

#### Scenario: Nombre del cliente en blanco
- **WHEN** se envía una orden con `"cliente": { "nombre": "  ", "direccion": "Calle Demo 1" }`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo contiene `errors.cliente.nombre` (clave `cliente.nombre`)

#### Scenario: Orden sin técnico
- **WHEN** se envía una orden sin el campo `tecnico`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo contiene `errors.tecnico`

#### Scenario: Técnico en blanco
- **WHEN** se envía una orden con `"tecnico": "  "`
- **THEN** la respuesta tiene estado `400`
- **AND** el cuerpo contiene `errors.tecnico`
