# Decisiones de Diseño

## 1. Estructura del Dominio
[¿Cómo modelaste las entidades? ¿Por qué?]
Tomé al Paquete como el elemento principal porque todo el sistema gira alrededor de él.
La Ruta la mantuve como una entidad independiente y el Historial de estados como parte del paquete para llevar registro de sus cambios.

## 2. Ubicación de Reglas de Negocio  
[¿Dónde pusiste las validaciones y por qué?]
Las validaciones importantes las puse dentro del Paquete, porque ahí es donde realmente vive el negocio.
En la aplicación solo validé que los datos y las entidades existieran antes de usarlos.

En la capa de aplicación solo validé cosas básicas como que el paquete o la ruta existieran antes de operar con ellos.
## 3. Patrones Utilizados
[¿Qué patrones aplicaste? ¿Cuál fue tu razonamiento?]
Usé una arquitectura por capas para mantener el código ordenado y fácil de mantener.
También usé repositorios para centralizar el acceso a la base de datos y MediatR para organizar los comandos.
## 4. Trade-offs y Limitaciones
[¿Qué dejaste fuera por tiempo? ¿Cómo lo resolverías?]
No implementé notificaciones automáticas ni pruebas completas por falta de tiempo.
Tampoco consideré múltiples rutas por paquete, algo que podría agregarse más adelante.
Hice mis pruebas directo con el swagger y no pude hacerlas con postman por falta de tiempo y problemas con mi quipo para instalarlo 
## 5. Supuestos
[¿Qué asumiste que no estaba explícito en los requerimientos?]
 - que un paquete solo puede tener una ruta activa a la vez.
 - que las rutas ya existen antes de asignarlas.
 - que el historial de estados no se modifica una vez creado.