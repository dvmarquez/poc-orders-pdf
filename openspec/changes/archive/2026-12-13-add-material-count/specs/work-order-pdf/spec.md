## ADDED Requirements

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
