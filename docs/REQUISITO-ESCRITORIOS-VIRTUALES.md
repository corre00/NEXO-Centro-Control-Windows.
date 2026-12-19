# Requisito de producto: NEXO por escritorio virtual

Estado: requisito aprobado para diseño; implementación pendiente.

## Objetivo

El usuario elige en qué escritorio virtual de Windows aparece NEXO. Los demás escritorios permanecen limpios y conservan el fondo y los iconos normales de Windows.

Ejemplo:
- Escritorio virtual 1: escenario NEXO y módulos interactivos.
- Escritorio virtual 2: escritorio Windows limpio.
- Escritorio virtual 3: opcionalmente otro perfil/escenario NEXO, si la arquitectura lo permite.

La opción predeterminada será no extender NEXO a todos los escritorios.

## Comportamiento requerido

1. Durante la configuración, mostrar la lista de escritorios virtuales disponibles y permitir elegir uno.
2. Asociar la superficie NEXO únicamente al escritorio elegido.
3. Al cambiar a otro escritorio, NEXO no debe quedar visible ni interceptar clics.
4. Al volver al escritorio asignado, NEXO debe reaparecer sin reiniciar el proceso.
5. Mostrar/ocultar NEXO desde su bandeja no debe cambiar el escritorio virtual seleccionado.
6. Cerrar el panel de ajustes no debe cerrar el proceso residente.
7. Salir desde la bandeja debe detener limpiamente superficie, timers, servicios y notificaciones.
8. Tras reiniciar Windows, restaurar la preferencia del usuario y comprobar que el escritorio virtual sigue disponible; si no, pedir reasignación sin bloquear el inicio.

## Enfoque técnico a investigar

Enhancer 0.5.5 contiene `app/escritorios.ps1`, que usa la interfaz COM `IVirtualDesktopManager` para consultar el identificador de escritorio de una ventana, comprobar si está en el escritorio actual y moverla a otro escritorio.

NEXO debe evaluar esa API para asignar la ventana de superficie a un escritorio concreto. No se debe asumir que asociar una ventana hija a `WorkerW` satisface este requisito: el prototipo actual no demuestra aislamiento entre escritorios virtuales.

La solución debe comprobarse en Windows 11 real. La interfaz pública de gestión de ventanas no proporciona por sí sola todas las operaciones necesarias para enumerar, crear, nombrar y escuchar todos los cambios de escritorio; cualquier mecanismo adicional debe documentarse y evaluarse por compatibilidad.

## Pruebas de aceptación

- Crear al menos dos escritorios virtuales.
- Instalar/iniciar NEXO y asignarlo solo al escritorio 1.
- Comprobar que en escritorio 2 no se ve ningún elemento NEXO.
- Comprobar que NEXO no recibe clics ni captura el foco en escritorio 2.
- Cambiar repetidamente entre escritorios sin parpadeos, duplicados ni ventanas huérfanas.
- Ocultar y mostrar NEXO desde la bandeja.
- Cerrar el panel de ajustes y confirmar que el residente sigue activo.
- Salir desde la bandeja y confirmar que no quedan procesos ni ventanas.
- Reiniciar Windows y validar la recuperación de la asignación.
- Repetir pruebas con resolución distinta, escalado DPI y varios monitores.

## Regla de aceptación

No se dará por implementada la selección por escritorio porque el código compile o porque se oculte una ventana manualmente. Solo se acepta tras superar las pruebas anteriores en Windows 11.
