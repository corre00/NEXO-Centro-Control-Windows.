# Arquitectura inicial de NEXO Windows

## Criterios obligatorios

- Separación estricta entre interfaz, lógica de aplicación e integración con Windows.
- Ningún componente visual debe ejecutar acciones del sistema por sí mismo.
- Los comandos del sistema deben pasar por servicios identificables y controlados.
- No modificar procesos protegidos ni inyectar código en Explorer.
- Registrar errores útiles sin almacenar información personal innecesaria.
- Las funciones opcionales no deben impedir el arranque del núcleo.

## Capas propuestas

1. **Presentación**: ventanas, navegación, paneles, temas y escenarios visuales.
2. **Aplicación**: coordinación de módulos, configuración y estado de sesión.
3. **Servicios**: monitorización, accesos directos y operaciones solicitadas por el usuario.
4. **Adaptadores Windows**: integración mediante APIs documentadas, WMI/CIM y mecanismos oficiales cuando proceda.
5. **Diagnóstico**: registro, comprobaciones de integridad y gestión de errores.

## Interfaz visual interactiva

Los escenarios (estación espacial, centro terrestre o laboratorio) serán fondos gráficos. Los botones, indicadores, zonas activas y paneles serán controles reales independientes, superpuestos mediante la interfaz. Así se podrán cambiar imágenes sin perder funcionalidad ni accesibilidad.

## Seguridad y estabilidad

- Permisos mínimos.
- Confirmación antes de operaciones sensibles.
- No ejecutar comandos arbitrarios recibidos desde recursos visuales.
- Distinguir claramente lectura de datos y acciones que modifican el sistema.
- Operaciones reversibles siempre que sea posible.
- Pruebas aisladas para cada adaptador de Windows.

## Decisiones pendientes de validación

El framework de interfaz, el lenguaje y el empaquetado se fijarán tras una prueba técnica comparativa. No se debe comprometer la arquitectura a una tecnología sin verificar primero compatibilidad, consumo y facilidad de mantenimiento en Windows 11.
