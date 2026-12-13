## ADDED Requirements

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
