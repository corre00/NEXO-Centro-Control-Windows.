# NEXO Windows — Centro de Control

NEXO es una aplicación independiente para Windows 11 que reúne herramientas, supervisión del equipo y accesos del sistema en una interfaz de centro de control tecnológico.

## Principios

- Proyecto nuevo e independiente.
- Código, arquitectura, interfaz y recursos propios.
- Interfaz íntegramente en español de España.
- Integración con Windows mediante mecanismos oficiales y documentados.
- Prioridad: estabilidad, rendimiento, seguridad y mantenimiento.
- Sin inyección de DLL ni modificaciones de Explorer.
- Las acciones deben ser transparentes, seguras y reversibles.

## Experiencia de uso

La interfaz podrá ofrecer distintos entornos visuales —centro de mando terrestre, estación espacial o laboratorio tecnológico— mediante fondos originales y componentes interactivos reales superpuestos. Los fondos serán únicamente escenarios visuales: los controles funcionales serán elementos de interfaz independientes.

## Alcance inicial

1. Aplicación de escritorio para Windows 11.
2. Panel principal de centro de control.
3. Información del sistema y estado del equipo.
4. Accesos a herramientas y funciones nativas de Windows.
5. Sistema modular para incorporar nuevas funciones sin comprometer el núcleo.
6. Configuración de apariencia y escenarios visuales.

## Estado

Primera aplicación WPF en construcción: panel de estado con lecturas locales de CPU, RAM y unidad C:, accesos a herramientas nativas de Windows y compilación automatizada para Windows x64. Versión preliminar; pendiente de validar mediante compilación y pruebas en equipos reales. No se considera estable ninguna versión hasta superar pruebas de instalación, ejecución, actualización y recuperación.

## Idioma

Español de España.


Primera iteración de interfaz y monitorización publicada. Compilación automatizada en validación.

Compilación reconfigurada para evitar la limitación del runner Windows con el nombre actual del repositorio.

Compilación cruzada: restauración y publicación configuradas para Windows x64.
