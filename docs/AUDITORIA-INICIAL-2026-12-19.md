# Auditoría inicial de NEXO y comparación con Enhancer 0.5.5

Fecha: 2026-12-19

## Repositorios identificados

- `corre00/enhancer-windows-es`: referencia funcional Enhancer; rama `stable-0.5.5`.
- `corre00/NEXO-Centro-Control-Windows.`: prototipo Windows; rama disponible `main`.
- `corre00/NEXO-Windows`: documentación de arquitectura multiplataforma; ramas `main` y `develop`.

Este repositorio NEXO Windows tiene un punto final en el nombre. No confundirlo con `NEXO-Windows`.

## Comparación funcional

Enhancer 0.5.5 contiene código para widgets, tareas, recordatorios, reproducción multimedia, centro de control, notificaciones, noticias, fondos, temas, personalización y gestión de escritorios virtuales.

El prototipo NEXO actual no contiene una migración de esos módulos. Incluye una aplicación WPF pequeña con lecturas básicas de CPU/RAM, datos de discos, procesos y red, una ventana de superficie de escritorio y una ventana principal.

No hay evidencia en esta auditoría de que las funciones originales hayan sido borradas de Enhancer. En NEXO están pendientes de migración o de una implementación equivalente. Los repositorios no comparten una historia Git común que permita hablar de una fusión o una eliminación de archivos entre ambos.

## Hallazgos técnicos en NEXO

1. `App.xaml` utiliza `StartupUri="MainWindow.xaml"` y `App.xaml.cs` crea además `DesktopSurfaceWindow`. La gestión de arranque y de ventanas necesita consolidarse.
2. `DesktopSurfaceWindow.xaml.cs` utiliza `SetParent` para asociarse a una ventana `WorkerW`. Esta técnica no demuestra aislamiento por escritorio virtual y debe tratarse como prototipo.
3. Los tres botones de la superficie (`OpenPerformance`, `OpenStorage`, `OpenNetwork`) muestran la ventana principal; no navegan a módulos concretos.
4. La ventana principal presenta datos locales básicos, pero no equivale todavía a los módulos completos requeridos.
5. No se encontraron en el árbol actual motores de escenarios, galería de fondos, sistema de widgets/módulos extensible, reproductor multimedia, recordatorios, tareas, noticias ni persistencia completa de perfiles.
6. No se encontró un instalador Inno Setup/MSIX/WiX ni un flujo de publicación de instalador. La acción actual publica un ejecutable de prueba como artefacto temporal.
7. No se encontraron pruebas automatizadas de integración o de ciclo de vida residente en el árbol examinado.

## GitHub Actions

La rama `main` tiene 23 ejecuciones del flujo `Compilar NEXO Windows`. Las ejecuciones 16–23 fallan. La ejecución 23 falla en la fase `dotnet publish` por:
- CS0104: `Application` ambiguo entre WPF y Windows Forms.
- CS0123: las firmas de los controladores `HideToTray` y `ExitNexo` no coinciden con `RoutedEventHandler`.

La restauración de dependencias sí termina correctamente. La subida del artefacto se omite por el fallo de compilación.

Ejecución revisada: https://github.com/corre00/NEXO-Centro-Control-Windows./actions/runs/49019187365

## Riesgos prioritarios

- Integración de escritorio basada en WorkerW sin prueba de aislamiento por escritorio virtual.
- Ciclo de vida dividido entre ventana principal y superficie de escritorio.
- Funciones presentadas como botones que no ejecutan acciones específicas.
- Falta de pruebas automatizadas para mostrar/ocultar, bandeja, salida, reinicio y cambio de escritorio.
- Falta de instalador y de validación de instalación/desinstalación.
- Falta de inventario de capacidades y equivalencia entre Enhancer y NEXO.

## Decisiones recomendadas

- Mantener intacta la rama `main` mientras se valida esta auditoría.
- No borrar ramas ni fusionar repositorios.
- Mantener Enhancer 0.5.5 como referencia funcional; no copiar la barra transformada ni sus mecanismos invasivos.
- Usar `NEXO-Windows` como documentación de arquitectura multiplataforma, no como segundo código de producto.
- Desarrollar NEXO Windows como aplicación modular dentro de un único repositorio, evitando repositorios separados por cada módulo.
- Prototipar y validar el aislamiento por escritorio virtual en Windows 11 antes de fijar la arquitectura de la superficie.

## Limitaciones

Esta es una auditoría estática de los archivos, historiales y ejecuciones accesibles en GitHub. No se ejecutó el instalador ni el binario, ni se hizo una prueba física de escritorio. Las conclusiones sobre funcionamiento en Windows real requieren validación en el equipo.
