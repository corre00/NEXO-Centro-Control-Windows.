# Hoja de ruta revisada

## Fase 0 — Prueba técnica
- [x] Repositorio nuevo y privado.
- [x] Probar compilación y ejecución de una aplicación Windows.
- [x] Verificar lecturas locales básicas de CPU, RAM y disco.
- [ ] Mantener la ventana WPF actual solo como prueba técnica; no distribuirla como producto.

## Fase 1 — Arquitectura residente
- [ ] Evaluar WPF/WinUI 3 para superficie residente independiente.
- [ ] Proceso residente separado de las ventanas de configuración.
- [ ] Icono de bandeja: mostrar, ocultar, configurar y salir.
- [ ] Cerrar configuración sin terminar NEXO.
- [ ] Inicio automático opcional y desactivado por defecto.
- [ ] Instalador, desinstalador y acceso de inicio.

## Fase 2 — Escenario visual
- [ ] Motor de fondos intercambiables.
- [ ] Primer escenario original de centro de control.
- [ ] Controles interactivos superpuestos a la escena.
- [ ] Guardar posiciones y preferencias.
- [ ] Escalado y accesibilidad.

## Fase 3 — Módulos propios
- [ ] Rendimiento: CPU, RAM y procesos.
- [ ] Almacenamiento: unidades y actividad.
- [ ] Red: interfaces, tráfico y conectividad.
- [ ] Hardware: sensores disponibles y límites documentados.
- [ ] Servicios y tareas con permisos adecuados.

## Fase 4 — Validación
- [ ] Pruebas de sesión prolongada.
- [ ] Pruebas de cerrar/abrir paneles y recuperar la superficie.
- [ ] Medición de consumo en reposo y actividad.
- [ ] Instalación, actualización y desinstalación en Windows 11 limpio.
- [ ] Recuperación tras errores de módulos.
- [ ] Publicación de instalador solo tras superar los criterios.

## Criterio de entrega
Una compilación que solo abre una ventana y lanza herramientas de Windows no cuenta como avance funcional del producto. Cada entrega debe demostrar una capacidad propia de NEXO.
