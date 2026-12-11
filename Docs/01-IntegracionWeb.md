# A1 — Integración de la Web

Base: rama `main` (`9cc9081`), que incorpora `web/de8864b` de Lucía. Esta etapa conserva su estructura, clases y páginas. Los namespaces históricos MiniPortal permanecen para evitar un renombrado transversal.

## Cambios

- Incluir las cuatro páginas, la Master Page, code-behind, diseñadores y CSS en Web.csproj. Antes la biblioteca compilaba sin comprobar esas páginas.
- Alinear las referencias y packages.config de Web con las versiones de Castle/Ninject usadas por Model y Test; los binding redirects ya apuntaban a ellas.
- Completar las cabeceras de los recursos Common para que el compilador ASP.NET pueda publicarlos.
- Resolver IProductoService mediante `Application["managerIoC"]`, como las páginas de MiniBank. Un atributo `[Inject]` por sí solo no inyectaba la página.
- Eliminar el catch inalcanzable de ArgumentOutOfRangeException, que ya es ArgumentException.
- Usar el catálogo existente MAD en desarrollo, con los metadatos MarketplaceModel y el nombre de conexión PracticaMADEntities que consume el IoC.
- Mantener autenticación Forms con cookies y abrir explícitamente el login al visitante.
- Conservar el contenedor por aplicación, pero compartir DbContext solo durante una petición y liberarlo en EndRequest. Resolver el servicio de usuarios en cada petición, sin guardarlo en un campo estático.
- Disponer en Application_End el objeto realmente almacenado como managerIoC. Restaurar sesión autenticada en AcquireRequestState.

## Referencias docentes

MiniPortal 4.2.1: Web/HTTP/Util/IoC/IoCManagerNinject.cs, Global.asax.cs y SessionManager.cs. MiniBank 4.2.0: Pages/ShowAccountsByUserID.aspx.cs para resolver servicio y enlazar resultados. La vida por petición del contexto adapta el singleton del ejemplo para evitar compartir el mismo contexto entre usuarios Web.

## Prueba e instalación

Requisitos: Windows, Visual Studio con desarrollo ASP.NET y .NET Framework 4.8, IIS Express y SQL Server Express. Restaurar las versiones de packages.config y conservar Lib/ModelUtil.dll. En un equipo nuevo, restaurar los paquetes NuGet de la solución antes de compilar.

1. Abrir MAD-Template.sln de esta carpeta y compilar.
2. Comprobar `Web/web.config`: PracticaMADEntities → servidor local → catálogo MAD. Si Juan acuerda otro catálogo, ajustar la conexión de desarrollo. No cambiar Test a esa base.
3. La base y el catálogo de demostración los prepara Juan. No ejecutar a ciegas SqlServerCreateTables.sql: contiene DROP TABLE.
4. Establecer Web como proyecto de inicio; usar IIS Express y abrir `/Pages/MainPage.aspx`.
5. Para comprobar publicación y HTTP en un entorno aislado, desde la raíz de esta solución:

```powershell
powershell -ExecutionPolicy Bypass -File .\Test\Scripts\Test-Web.ps1
```

El script compila, precompila las páginas, crea una publicación única en TestResults y cambia solo su conexión a PracticaMAD_test. Inicia IIS Express oculto, ejecuta MSTest y lo cierra al terminar. Si el puerto 5077 está ocupado, usar `-Port 5080`. Las pruebas crean cuentas/productos únicos y limpian solo sus filas; no recrean tablas. Requieren que la base de pruebas ya exista.

La categoría WebIntegration comprueba acceso público a las páginas y CSS y una búsqueda real contra el servicio. Los `.trx` y los logs de compilación/publicación se conservan en TestResults. Sin las variables que prepara el script, las pruebas HTTP se marcan inconclusas en el Explorador de pruebas; las pruebas normales del modelo siguen ejecutándose allí.

La advertencia DV2001 sobre diagramas de validación procede de la configuración de analizadores existente; no equivale a un fallo de compilación.
