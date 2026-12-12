# Definición funcional de NEXO Windows

## Qué es NEXO

NEXO es un centro de control visual residente en el escritorio de Windows. Es una aplicación independiente, con proceso, configuración, módulos y ciclo de vida propios. No es un lanzador de accesos directos ni una réplica gráfica de los paneles de Configuración de Windows.

## Experiencia principal

- El escritorio muestra un escenario visual configurable: estación espacial, centro de mando terrestre, laboratorio tecnológico u otros entornos.
- Los controles se integran visualmente en ese escenario y son componentes interactivos reales.
- Los indicadores y paneles se actualizan con datos locales del equipo.
- Al seleccionar un control se abre un módulo propio de NEXO, con información y acciones pertinentes.
- El usuario puede cambiar el escenario sin perder posiciones, preferencias ni funcionalidad de los controles.

## Presencia y ciclo de vida

- NEXO debe poder permanecer residente en el escritorio sin una ventana principal convencional abierta.
- Cerrar el panel de configuración no debe terminar el proceso residente.
- Debe existir una forma clara de mostrar, ocultar, configurar y salir de NEXO.
- Debe incluir icono de área de notificación y opción de inicio automático desactivada por defecto.
- Instalación, actualización y desinstalación deben ser independientes; nunca exigir reinstalar para volver a abrir la aplicación.
- No se debe inyectar código en Explorer ni alterar procesos del shell. La integración con el escritorio debe utilizar ventanas propias y APIs documentadas.

## Módulos funcionales

Los módulos no serán simples enlaces a aplicaciones externas. Cada módulo debe ofrecer una vista NEXO con datos, explicación y controles propios. Cuando una operación requiera una API de Windows, se utilizará el mecanismo oficial correspondiente y se explicará cualquier límite.

Primeros módulos a estudiar:
- Rendimiento: CPU, memoria, procesos y carga.
- Almacenamiento: unidades, capacidad, actividad y estado cuando sea accesible.
- Red: interfaces, tráfico, direcciones y conectividad.
- Hardware: dispositivos y sensores disponibles.
- Servicios y tareas: consulta y gestión con permisos adecuados.
- Energía y sistema: batería, temperaturas y eventos cuando el equipo exponga esos datos.

## Diseño e interacción

- No usar como interfaz principal botones que solo abran Administrador de tareas, Configuración, MMC o cuadros de Windows.
- Los escenarios gráficos no contendrán controles rasterizados. Cada mando, indicador y zona activa será un componente real, accesible y comprobable.
- Los controles deben tener estados visibles, ayuda contextual y confirmación para acciones sensibles.
- Los fondos podrán seleccionarse desde una galería local y personalizarse.

## Requisitos no funcionales

- Bajo consumo en reposo y monitorización configurable.
- Separación entre presentación, servicios y adaptadores de Windows.
- Permisos mínimos y operaciones reversibles.
- Degradación segura cuando un sensor o dato no esté disponible.
- Registro local de errores, sin telemetría.
- Recuperación ante cierre de paneles y fallos de módulos.

## Criterios para considerar útil una primera versión

1. La presencia residente funciona sin mantener abierta una ventana normal.
2. El usuario puede ocultar y recuperar NEXO sin reiniciar ni reinstalar.
3. Hay al menos un escenario propio con controles funcionales integrados.
4. CPU, RAM, almacenamiento y red se consultan desde módulos NEXO.
5. Los controles abren paneles propios, no se limitan a lanzar herramientas de Windows.
6. La instalación crea accesos y permite desinstalar limpiamente.
7. Se valida en Windows 11 real y se documenta consumo, permisos y limitaciones.

## Estado de la prueba inicial

La ventana WPF publicada es únicamente una prueba técnica de lectura básica de CPU, RAM y disco y de apertura de herramientas externas. No satisface la definición funcional de NEXO y no debe presentarse como versión de producto.
