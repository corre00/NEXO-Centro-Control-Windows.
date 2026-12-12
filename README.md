# NEXO Windows — Centro de Control

NEXO es un centro de control visual residente en el escritorio de Windows 11. Tendrá escenarios gráficos intercambiables y controles interactivos propios que muestran información y permiten actuar sobre el equipo desde módulos NEXO.

## Qué queremos construir
- Un entorno visual propio: estación espacial, centro de mando terrestre, laboratorio tecnológico y más.
- Controles reales integrados en cada escenario, no botones dibujados dentro de una imagen.
- Monitorización propia de CPU, RAM, almacenamiento, red y hardware disponible.
- Módulos funcionales NEXO; no simples accesos a Administrador de tareas o Configuración.
- Proceso residente, icono de notificación, ocultar/mostrar y cierre controlado.
- Instalador y desinstalador; volver a abrir NEXO nunca debe exigir reinstalarlo.

## Límites técnicos
- Aplicación independiente, sin modificar Explorer.
- Sin inyección de DLL, hooks ni sustitución del shell.
- Integración mediante ventanas propias y APIs documentadas de Windows.
- Permisos mínimos, acciones sensibles confirmadas y operaciones reversibles.
- Interfaz en español de España.

## Estado real
La primera ventana WPF es una prueba técnica, no el producto NEXO. Demuestra lecturas básicas del equipo y compilación, pero sus accesos directos a herramientas de Windows no cumplen el objetivo. No se debe distribuir como versión funcional.

## Documentación
- [Definición funcional](docs/DEFINICION-FUNCIONAL.md)
- [Arquitectura objetivo](docs/ARQUITECTURA.md)
- [Hoja de ruta](docs/HOJA-DE-RUTA.md)
