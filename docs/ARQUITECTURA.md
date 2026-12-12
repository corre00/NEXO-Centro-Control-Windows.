# Arquitectura objetivo de NEXO Windows

## Principio
NEXO será una aplicación residente de escritorio con interfaz propia. La integración se realizará mediante ventanas y servicios propios y APIs documentadas de Windows. No se modificará Explorer, no se inyectarán DLL ni se sustituirá el shell de Windows.

## Componentes
1. **Proceso residente**: ciclo de vida, bandeja de notificación, inicio opcional, recuperación y cierre explícito.
2. **Capa de escritorio**: superficie visual propia, posicionamiento y gestión de interacción. No dependerá de que una ventana principal convencional permanezca abierta.
3. **Motor de escenarios**: fondos intercambiables, composición de capas, escalado y posiciones persistentes.
4. **Sistema de controles**: componentes interactivos reales, accesibles, con estados, acciones y ayuda contextual.
5. **Módulos NEXO**: vistas funcionales propias para rendimiento, almacenamiento, red, hardware, servicios y sistema.
6. **Servicios de datos**: muestreo controlado, caché y notificaciones de cambios.
7. **Adaptadores Windows**: APIs documentadas, WMI/CIM y otras interfaces oficiales. Cada adaptador declara permisos y disponibilidad.
8. **Configuración y diagnóstico**: preferencias locales, registro de errores y recuperación segura.

## Separación de responsabilidades
Los fondos solo aportan la escena visual. No contendrán botones rasterizados ni lógica. Los controles se dibujan como elementos reales por encima del escenario y se conectan a servicios tipados. Ningún recurso gráfico ejecutará comandos arbitrarios.

## Ciclo de vida
El proceso residente y la superficie de escritorio no dependen de la ventana de ajustes. Cerrar ajustes solo cierra esa ventana. Ocultar la superficie no termina el proceso. Salir desde la bandeja detiene servicios y cierra todo limpiamente.

## Integración segura
- No inyección de DLL.
- No hooks ni parches a Explorer.
- No reemplazo de shell.
- No modificación de procesos ajenos.
- No elevación global: solicitar permisos solo para una acción concreta cuando sea imprescindible.
- Acciones sensibles con confirmación y registro.

## Decisión tecnológica
La prueba WPF demuestra que puede compilarse una aplicación Windows, pero no valida por sí sola la arquitectura residente, la composición de escritorio ni el consumo. Antes de fijar la tecnología definitiva se debe prototipar la superficie residente y medir su comportamiento en Windows 11. Se evaluará WPF/WinUI 3 u otra opción compatible, priorizando estabilidad y mantenimiento.

## Criterio de aceptación
La aplicación no se considerará NEXO funcional hasta que el escritorio residente, el ciclo de vida independiente, un escenario visual interactivo y al menos un módulo nativo propio funcionen conjuntamente.
