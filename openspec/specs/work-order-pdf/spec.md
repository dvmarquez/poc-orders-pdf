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

### Requirement: Sección de observaciones en el PDF
La orden de trabajo SHALL admitir el campo opcional de texto `observaciones` en la raíz del JSON.
Cuando `observaciones` tiene al menos un carácter distinto de espacio, el PDF SHALL mostrar, después
de la sección de materiales, una sección con el título `Observaciones` seguida del texto recibido.

#### Scenario: Observaciones con contenido
- **WHEN** se envía a `POST /work-orders/pdf` el contenido de `samples/installation-order.json` con `"observaciones": "Cliente solicita visita en horario de la tarde"`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una línea con el título `Observaciones`
- **AND** la línea siguiente a ese título contiene `Cliente solicita visita en horario de la tarde`
- **AND** el título `Observaciones` aparece después de la última fila de materiales

#### Scenario: Observaciones en una orden sin materiales
- **WHEN** se envía una orden válida con `"materiales": []` y `"observaciones": "Cliente solicita visita en horario de la tarde"`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene `Sin materiales registrados`
- **AND** el título `Observaciones` aparece después de `Sin materiales registrados`, seguido de `Cliente solicita visita en horario de la tarde`

### Requirement: Formato del texto de observaciones
El PDF SHALL mostrar el texto de `observaciones` sin los espacios en blanco del inicio y del final,
y SHALL conservar los saltos de línea internos, mostrando cada línea del texto en una línea
distinta del PDF y en el orden recibido.

#### Scenario: Espacios al inicio y al final eliminados
- **WHEN** se envía una orden válida con `"observaciones": "   Cliente solicita visita en horario de la tarde   "`
- **THEN** la respuesta tiene estado `200`
- **AND** la línea siguiente al título `Observaciones` es exactamente `Cliente solicita visita en horario de la tarde`
- **AND** el texto comienza en la misma posición horizontal que el título `Observaciones`

#### Scenario: Saltos de línea internos conservados
- **WHEN** se envía una orden válida con `"observaciones": "Llamar antes de llegar\nPortón de color verde"`
- **THEN** la respuesta tiene estado `200`
- **AND** la línea siguiente al título `Observaciones` es exactamente `Llamar antes de llegar`
- **AND** la línea posterior es exactamente `Portón de color verde`

### Requirement: Observaciones con un valor que no es texto
Cuando `observaciones` recibe un valor JSON que no es texto ni `null` (número, booleano, objeto o
arreglo), el sistema SHALL responder `400 Bad Request` con la respuesta predeterminada del
framework ante un cuerpo que no se puede deserializar, sin personalizarla, y SHALL NOT generar
el PDF.

#### Scenario: Observaciones con valor no textual
- **WHEN** se envía una orden válida con `observaciones` igual a `123`, `true`, `{}` o `[]`
- **THEN** la respuesta tiene estado `400`
- **AND** el `Content-Type` de la respuesta no es `application/pdf`

### Requirement: Observaciones opcionales
Cuando `observaciones` está ausente, es `null`, está vacío o contiene solo espacios, el sistema
SHALL generar el PDF igualmente, SHALL NOT responder con errores de validación por ese campo y
SHALL NOT mostrar la sección `Observaciones` ni su título. Las órdenes existentes sin el campo
SHALL seguir aceptándose sin cambios en su contenido.

#### Scenario: Observaciones ausentes
- **WHEN** se envía el contenido de `samples/installation-order.json` (sin el campo `observaciones`)
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF no contiene `Observaciones`

#### Scenario: Observaciones nulas
- **WHEN** se envía una orden válida con `"observaciones": null`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF no contiene `Observaciones`

#### Scenario: Observaciones vacías
- **WHEN** se envía una orden válida con `"observaciones": ""`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF no contiene `Observaciones`

#### Scenario: Observaciones en blanco
- **WHEN** se envía una orden válida con `"observaciones": "   "`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF no contiene `Observaciones`

### Requirement: Total de ítems de materiales en el PDF
El PDF SHALL mostrar una línea con el texto `Total de ítems de materiales: N`, donde `N` es la
cantidad de elementos de la lista `materiales` recibida. El total SHALL contar cada elemento una
vez, sin considerar su `cantidad` ni su `unidad`, y SHALL contar por separado los elementos que
repiten la misma `descripcion`. Cuando `materiales` está vacía, es `null` o está ausente, `N`
SHALL ser `0`.

#### Scenario: Total de la orden de ejemplo
- **WHEN** se envía a `POST /work-orders/pdf` el contenido de `samples/installation-order.json`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 3`

#### Scenario: Total independiente de cantidades, unidades y descripciones repetidas
- **WHEN** se envía una orden válida con `"materiales"` igual a `[{ "descripcion": "Conector SC/APC", "cantidad": 10, "unidad": "unidad" }, { "descripcion": "Conector SC/APC", "cantidad": 2, "unidad": "unidad" }, { "descripcion": "Cable de fibra óptica drop", "cantidad": 0.5, "unidad": "m" }]`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 3`

#### Scenario: Total con un material
- **WHEN** se envía una orden válida con `"materiales"` igual a `[{ "descripcion": "Cable de fibra óptica drop", "cantidad": 50, "unidad": "m" }]`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 1`

#### Scenario: Total con cinco materiales
- **WHEN** se envía una orden válida con `"materiales"` igual a `[{ "descripcion": "Cable de fibra óptica drop", "cantidad": 50, "unidad": "m" }, { "descripcion": "ONT", "cantidad": 1, "unidad": "unidad" }, { "descripcion": "Conector SC/APC", "cantidad": 2, "unidad": "unidad" }, { "descripcion": "Roseta óptica", "cantidad": 1, "unidad": "unidad" }, { "descripcion": "Grapa para cable", "cantidad": 20, "unidad": "unidad" }]`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 5`

#### Scenario: Total con lista de materiales vacía
- **WHEN** se envía una orden válida con `"materiales": []`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 0`

#### Scenario: Total con lista de materiales nula
- **WHEN** se envía una orden válida con `"materiales": null`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 0`

#### Scenario: Total con campo materiales ausente
- **WHEN** se envía una orden válida sin el campo `materiales`
- **THEN** la respuesta tiene estado `200`
- **AND** el texto del PDF contiene una única línea que es exactamente `Total de ítems de materiales: 0`

### Requirement: Ubicación del total de ítems de materiales
La línea `Total de ítems de materiales: N` SHALL aparecer después de la última fila de la tabla de
materiales o, si la orden no tiene materiales, después del texto `Sin materiales registrados`.
Cuando el PDF incluye la sección `Observaciones`, la línea del total SHALL aparecer antes del
título `Observaciones`.

#### Scenario: Total después de la tabla de materiales
- **WHEN** se envía el contenido de `samples/installation-order.json`
- **THEN** la línea `Total de ítems de materiales: 3` aparece después de la fila `Conector SC/APC` · `2` · `unidad`

#### Scenario: Total después del mensaje sin materiales
- **WHEN** se envía una orden válida con `"materiales": []`
- **THEN** la línea `Total de ítems de materiales: 0` aparece después de `Sin materiales registrados`

#### Scenario: Total antes de las observaciones con materiales
- **WHEN** se envía el contenido de `samples/installation-order.json` con `"observaciones": "Cliente solicita visita en horario de la tarde"`
- **THEN** la respuesta tiene estado `200`
- **AND** la línea `Total de ítems de materiales: 3` aparece después de la fila `Conector SC/APC` · `2` · `unidad` y antes del título `Observaciones`

#### Scenario: Total antes de las observaciones sin materiales
- **WHEN** se envía una orden válida con `"materiales": []` y `"observaciones": "Cliente solicita visita en horario de la tarde"`
- **THEN** la respuesta tiene estado `200`
- **AND** la línea `Total de ítems de materiales: 0` aparece después de `Sin materiales registrados` y antes del título `Observaciones`
