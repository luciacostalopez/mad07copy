# Validación de la integración Web

Base: rama `main` (`9cc9081`), que incorpora `web/de8864b` de Lucía.

Esta entrega integra las páginas existentes con los servicios y la base de datos. Las mejoras adicionales de usuarios, búsqueda y valoraciones se entregan por separado.

## Comprobaciones

- Compilación de la solución y precompilación de ASP.NET correctas.
- Dos pruebas HTTP de la categoría `WebIntegration` correctas contra IIS Express y `PracticaMAD_test`: búsqueda pública con el servicio real y publicación de login, registro y CSS.
- Las pruebas crean sus propios usuarios y productos y eliminan únicamente sus datos al terminar.
- Permanecen avisos existentes de documentación XML y validación de dependencias.

Desde la raíz de la solución:

```powershell
powershell -ExecutionPolicy Bypass -File .\Test\Scripts\Test-Web.ps1 -Filter "TestCategory=WebIntegration"
```

Los resultados TRX y los logs se guardan en `TestResults/Web-*`, sin incluirlos en Git. La ejecución requiere SQL Server Express con el esquema de `PracticaMAD_test` instalado; no crea ni modifica ese esquema.

## Límites de esta entrega

Las dos pruebas de integración no validan por sí solas los recorridos completos de perfil, sesión persistente, comentarios o valoraciones. La validación adicional de usuarios se detalla a continuación. Los enlaces a funcionalidades pendientes pueden devolver 404 hasta integrar sus páginas.

En la revisión previa de la suite del modelo pasaron 72 de 74 pruebas. Las dos restantes (`DatabaseRejectsDuplicateCommentWithoutServiceCheck` y `DatabaseRejectsDuplicateRatingWithoutServiceCheck`) requieren las restricciones únicas ausentes en la base de pruebas. Esta entrega no altera el esquema; su corrección se coordina con la parte de datos.

## Segunda entrega: usuarios

La rama de usuarios incorpora la integración de la PR #17 (`5593ee2`). Su PR se compara con `andre/integracion-web` mientras la primera entrega esté pendiente; después se debe dirigir a `main`.

Se añaden siete pruebas HTTP (`WebUsers`): registro con retorno al destino, login desde una página privada, contraseña incorrecta, recuperación de sesión persistente y logout, sesión sin persistencia, edición de perfil/cambio de contraseña y rechazo de retorno externo. Se ejecutan junto con las dos de integración contra una publicación aislada con `PracticaMAD_test`.

```powershell
powershell -ExecutionPolicy Bypass -File .\Test\Scripts\Test-Web.ps1
```

Los datos de cada prueba se eliminan al terminar. Las páginas reutilizan `IUsuarioService`; esta entrega no cambia el modelo ni el esquema SQL. Las nuevas cadenas de interfaz se proporcionan en español mediante `Marketplace.resx`.

Resultado de la segunda entrega: **9/9 pruebas HTTP correctas** (7 de usuarios y 2 de integración), con compilación y precompilación ASP.NET correctas.
