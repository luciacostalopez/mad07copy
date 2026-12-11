# Reportes de comentarios

`IReporteService` permite que cada usuario reporte una vez un comentario indicando el motivo: `Spam`, `Ofensivo` o `Inapropiado`. El servicio recibe el login de la identidad que le proporciona su llamador; la autenticación HTTP no forma parte de esta capa.

## Reglas de moderación

* La base de datos impone unicidad por comentario y usuario; el servicio también detecta reportes previos y convierte conflictos concurrentes de clave duplicada en `DuplicateReportException`.
* Un comentario alcanza el estado “En revisión” al recibir reportes de 3 usuarios distintos. El umbral es una constante de `ReporteService`.
* El estado se calcula a partir de los reportes persistidos, sin guardar una marca duplicada en `COMENTARIO`.
* Mientras esté en revisión, el comentario sigue visible, pero no se puede modificar ni eliminar. El servicio de comentarios aplica esa regla.
* Los reportes no se eliminan ni administran en esta funcionalidad.

`ReporteServiceTest` cubre motivos, duplicidad, validaciones, el umbral y el bloqueo de cambios. Las pruebas utilizan `PracticaMAD_test` y revierten sus datos al terminar cada caso.

Al consultar los comentarios de un producto, el servicio de comentarios incluye el estado “En revisión” junto al texto, sin ocultarlo. El estado se resuelve en lote para los comentarios devueltos.
