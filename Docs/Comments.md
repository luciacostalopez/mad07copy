# Comentarios de productos

`IComentarioService` implementa en la capa modelo la creación, modificación y eliminación de comentarios. No depende de HTTP ni autentica peticiones: recibe el login del usuario que el llamador identifica como autor.

## Reglas

* Un usuario puede mantener un único comentario por producto; intentar añadir otro produce `DuplicateCommentException`.
* La valoración es independiente: el mismo usuario puede comentar y valorar el mismo producto.
* Tras eliminar su comentario, el autor puede crear uno nuevo, siempre que se permita la eliminación.
* El servicio establece el autor y la fecha al crear un comentario.
* El texto es obligatorio y admite hasta 2000 caracteres.
* Solo el autor puede modificar o eliminar su comentario.
* La consulta por producto devuelve los comentarios del más reciente al más antiguo, con el login del autor, fecha, texto y estado “En revisión”.
* Un producto sin comentarios produce una lista vacía.

El DAO persiste las entidades con Entity Framework. `TestManager` configura los enlaces de Ninject para el DAO y el servicio.

Los servicios acceden a las relaciones mediante los DAO. `ComentarioService` comprueba el producto con `ProductoDao.Find` y delega la desvinculación de etiquetas en `ComentarioDao.RemoveTags` antes de borrar los reportes y el comentario. Las etiquetas compartidas se conservan. `EtiquetaService` normaliza los nombres, busca o crea las etiquetas y llama a `ComentarioDao.AddTag` para asociarlas sin duplicados. La carga de las relaciones queda dentro del DAO y funciona con la carga diferida desactivada.

## Pruebas

`ComentarioServiceTest` utiliza SQL Server y la base `PracticaMAD_test`. Cada prueba registra sus propios usuarios y producto, y revierte los datos al finalizar. Para preparar una base de pruebas nueva, sigue las instrucciones de [Users.md](./Users.md) y ejecuta `Test/Scripts/SqlServerCreateTables.Test.sql`.
