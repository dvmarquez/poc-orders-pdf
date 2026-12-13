# CLAUDE.md

Este archivo provee la guía a Claude Code (claude.ai/code)
cuando esté trabajando con código en este repositorio..

@AGENTS.md

## Reglas específicas de Claude Code

- Respetar todas las reglas compartidas definidas en `AGENTS.md`.
- Utilizar las skills de OpenSpec disponibles en el proyecto
  para las actividades correspondientes.
- Respetar los puntos de aprobación humana, incluso cuando
  una skill permita continuar automáticamente.
- Respetar las restricciones de herramientas y permisos
  configuradas en `.claude/settings.json` y
  `.claude/settings.local.json`.

## Protección temporal de pruebas

La restricción de escritura sobre `tests/` durante las fases
GREEN y REFACTOR se administra mediante:

`.claude/settings.local.json`

Esta restricción depende de la etapa del desarrollo y no debe
configurarse permanentemente en `.claude/settings.json`.

- No modificar los archivos de configuración de permisos
  sin autorización humana.
- No desactivar ni eliminar restricciones activas.
- No utilizar comandos de terminal, scripts, subagentes
  u otros mecanismos para eludir restricciones de escritura.
- Si una restricción impide completar una actividad legítima,
  detenerse, explicar el motivo y solicitar autorización.

## Skills de OpenSpec

Utilizar los comandos o skills equivalentes disponibles
según el perfil de OpenSpec instalado en el proyecto:

- Exploración: `/opsx:explore`.
- Propuesta: `/opsx:propose` o `openspec-propose`.
- Implementación: `/opsx:apply` o `openspec-apply-change`.
- Verificación: `/opsx:verify`, cuando esté disponible.
- Archivado: `/opsx:archive` o `openspec-archive-change`.

La ejecución de una skill no constituye una autorización
para omitir las reglas ni los puntos de aprobación humana
establecidos en `AGENTS.md`.