# Reglas del proyecto

## Contexto
Prueba de concepto para spec-driven development con OpenSpec.
Genera PDFs de órdenes de trabajo de una empresa de telecomunicaciones.

## Stack
- .NET 10, ASP.NET Core minimal API.
- Pruebas con xUnit. Pruebas de integración con WebApplicationFactory.
- Para generar PDF usar QuestPDF con licencia Community (solo evaluación).

## Estructura
- src/OrdersPdf.Api: la API.
- tests/OrdersPdf.Tests: las pruebas.
- samples/: datos de ejemplo en JSON.

## Forma de trabajar
- TDD obligatorio: primero escribir la prueba, ejecutarla y confirmar que falla,
  luego implementar lo mínimo para que pase.
- Nunca modificar, comentar ni saltar una prueba para que pase.
  Si una prueba parece incorrecta, detenerse y preguntar.
- Mantener la solución simple: es una prueba de concepto.

## Comandos
- Compilar: dotnet build
- Probar: dotnet test

## Datos
- Usar solo datos ficticios. Nunca datos reales de clientes.