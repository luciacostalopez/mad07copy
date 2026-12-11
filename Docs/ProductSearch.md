# Búsqueda de productos: modelo y servicio

Implementa el caso de uso 3 del enunciado en la capa modelo. Se consulta por una única palabra contenida en el nombre del producto, sin distinguir mayúsculas y minúsculas. La búsqueda no requiere autenticación.

## Organización

* `Model/DAO/ProductoDao/IProductoDao.cs`: extiende el DAO genérico con `FindByName`.
* `Model/DAO/ProductoDao/ProductoDaoEntityFramework.cs`: realiza el filtrado y la ordenación en SQL Server mediante LINQ y Entity Framework.
<!-- Actualiza la firma para reflejar el contrato paginado. -->
* `Model/SERVICES/ProductoService/IProductoService.cs`: define `SearchProducts(string keyword, int startIndex, int count)`.
* `Model/SERVICES/ProductoService/ProductoService.cs`: valida la entrada y convierte los productos en resultados independientes de Entity Framework.
* `Model/SERVICES/ProductoService/ProductoSummary.cs`: datos necesarios para construir la página de resultados.
* `Test/ProductoServiceTest.cs`: pruebas de integración contra `PracticaMAD_test`.

El patrón procede de los DAO con consultas LINQ de MiniBank (`AccountDaoEntityFramework`) y de los servicios con Ninject y `[Transactional]` de MiniBank y MiniPortal. La consulta por nombre, el resultado y sus pruebas se adaptan a `PRODUCTO`; no se modifica el modelo generado.

## Contrato

```csharp
// Devuelve una pagina e indica si quedan mas resultados.
ProductBlock SearchProducts(string keyword, int startIndex, int count);
```

Cada resultado contiene `IdProducto`, `Nombre`, `Categoria`, `NombreCategoria`, `FechaAlta`, `LoginVendedor` y `TieneComentarios`. `NombreCategoria` corresponde al nombre del enumerado actual; la Web puede traducir su etiqueta mediante recursos.

Reglas:

* Se eliminan los espacios exteriores. Una entrada nula, vacía o con espacios interiores entre palabras provoca `ArgumentException`.
* La coincidencia es parcial: buscar `libro` encuentra `Libros de programación`.
* Se busca únicamente en el nombre, no en la descripción ni en los datos del vendedor.
* `%`, `_` y `[` se tratan como texto literal; no permiten introducir patrones SQL.
<!-- Aclara los limites, la paginacion SQL y la unidad que conserva la cache. -->
* Sin coincidencias se devuelve `Products` vacío y `ExistMoreItems = false`.
* Se ordena por nombre y, en caso de empate, por identificador. El DAO pagina en SQL y solicita un elemento extra para calcular `ExistMoreItems`.
* `startIndex` debe ser mayor o igual que cero y `count` debe estar entre 1 e `Int32.MaxValue - 1`; en otro caso se lanza `ArgumentOutOfRangeException`.
* Se guardan en memoria las cinco páginas usadas más recientemente. Las claves combinan palabra normalizada, desplazamiento y tamaño; al entrar una sexta página se expulsa la menos recientemente utilizada. Cada resultado devuelve una copia de la lista para proteger la caché.

El DAO de productos devuelve la página sin cargar relaciones. El servicio obtiene los identificadores de productos con comentarios mediante `ComentarioDao.FindProductIdsWithComments`, en una consulta conjunta para la página. Así calcula `TieneComentarios` sin acceder a propiedades de navegación ni cargar el texto de los comentarios. El servicio devuelve únicamente los datos resumidos.

## Integración Web pendiente

La página deberá mostrar nombre, categoría, fecha y seudónimo del vendedor. Usará `IdProducto` para enlazar con añadir/ver comentarios y `LoginVendedor` para enlazar con las valoraciones. El enlace para ver comentarios se mostrará cuando `TieneComentarios` sea verdadero. La Web gestionará la autenticación al acceder a las acciones que la requieren.

Este cambio no implementa páginas, rutas ni sesión, y conserva los servicios de usuarios.

## Pruebas

<!-- Actualiza la cobertura tras adaptar el contrato y comprobar sus casos limite. -->
Con la base `PracticaMAD_test` ya preparada, compilar el proyecto `Test` y ejecutar `ProductoServiceTest` desde el Explorador de pruebas de Visual Studio. Sus trece pruebas cubren los campos del resultado, coincidencias parciales, mayúsculas, ausencia de coincidencias, espacios exteriores, ordenación, comentarios, caracteres especiales, palabras inválidas, paginación, límites y protección y reutilización de la caché.

Los datos del catálogo se crean dentro de la transacción de cada prueba y se revierten al terminar. Las pruebas desactivan la carga diferida y separan las entidades del contexto antes de consultar, para comprobar que los resultados proceden de la base de datos. Una prueba verifica también la reutilización de resultados y la expulsión LRU al superar cinco consultas.
