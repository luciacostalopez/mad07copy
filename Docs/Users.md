
# Marketplace - Práctica MAD - Funcionalidades de User (André)

Aplicación de la asignatura construida sobre la plantilla del profesor, con .NET Framework 4.8, Entity Framework 6 y ASP.NET Web Forms.

La parte implementada del servicio de usuarios permite registrar, consultar y modificar el perfil, cambiar la contraseña, autenticar y comprobar si existe un login. La integración de estas operaciones con las páginas web está pendiente.

## Por dónde empezar

```text
Model/
  DAO/UsuarioDao/              Acceso a USUARIO mediante el DAO genérico
  SERVICES/UsuarioService/     Contrato, reglas, datos de entrada y resultado
    Exceptions/               Error de contraseña incorrecta
    Util/                     Hash y comprobación de contraseñas
  SQL/                        Scripts de la base de desarrollo
  MarketplaceModel.edmx       Modelo de Entity Framework
Test/
  UsuarioServiceTest.cs       Pruebas de integración del servicio de usuarios
  Scripts/                    Preparación de la base de pruebas
  TestManager.cs              Configuración de Ninject para las pruebas
Web/                          Páginas, sesión y presentación
```

Para entender el registro, lee en este orden: `IUsuarioService.cs`, `UsuarioService.cs`, `IUsuarioDao.cs` y `UsuarioServiceTest.cs`. El flujo es **Web → servicio → DAO → Entity Framework → SQL Server**.

### Código escrito y código generado

Los DAO, servicios y pruebas se editan a mano. Las entidades (`USUARIO.cs`, `PRODUCTO.cs`, etc.), los enumerados y el contexto proceden de las plantillas de `MarketplaceModel.edmx`. Las modificaciones del modelo se realizan desde el diseñador de Entity Framework en Visual Studio; editar su código generado puede perderse al regenerarlo.

Se conservan los archivos de la plantilla. `Model1.Context.cs` queda fuera de la compilación porque duplica el contexto `Entities` de `MarketplaceModel.Context.cs`.


### Adaptación de MiniPortal

Se reutiliza la estructura DAO/servicio del ejemplo y `ModelUtil`, con inyección de dependencias mediante Ninject y operaciones transaccionales. Las diferencias son:

* `USUARIO.Login` es una clave de texto; el DAO usa `IGenericDao<USUARIO, string>` y puede buscar directamente con `Find(login)`.
* El login permanece fijo. `UsuarioDetails` contiene los datos editables; cambiar la contraseña es una operación separada.
* Las contraseñas nuevas se guardan con PBKDF2-SHA256 y sal aleatoria. No son compatibles con contraseñas en claro ni con el hash SHA-256 del ejemplo. Los datos de prueba deben crearse mediante el servicio.
* `LoginResult` contiene identidad y preferencias, nunca la contraseña ni su hash. La sesión, el acceso recordado y la salida deberán integrarse en la capa Web.

Las excepciones previstas están documentadas en `IUsuarioService.cs`. Se mantiene el esquema de datos del grupo, sin añadir un rol exclusivo de comprador o vendedor.

### Ejecutar las pruebas

1. En un entorno nuevo, prepara `PracticaMAD_test` ejecutando `Test/Scripts/SqlServerCreateTables.Test.sql` en SQL Server. Conserva la ruta de la plantilla (`C:\SourceCode.SVN\DataBase\`), que debe existir si hay que crear la base. Se detiene si ya contiene tablas; no elimina datos existentes. Si ya está preparada, omite este paso.
2. Comprueba `PracticaMADTestEntities` en `Test/App.config`: por defecto usa `.\SQLEXPRESS`, autenticación de Windows y la base `PracticaMAD_test`. La confianza en el certificado está configurada para este entorno local.
3. En Visual Studio, compila `Test` y ejecuta `UsuarioServiceTest` desde el Explorador de pruebas. Desde la consola de desarrollador también puedes ejecutar:

```powershell
MSBuild Test/Test.csproj /t:Build /p:Configuration=Debug
vstest.console.exe Test/bin/Debug/PracticaMAD.Test.dll /Logger:trx /ResultsDirectory:TestResults
```

Las 22 pruebas cubren casos correctos, usuarios inexistentes, duplicados, contraseñas incorrectas y validaciones. Cada prueba revierte sus datos y utiliza un contexto nuevo. `TestManager` rechaza una conexión dirigida a una base distinta de `PracticaMAD_test`. Los resultados `.trx` se guardan en `TestResults`.

---

## 📂 Estructura de la Solución

La solución de Visual Studio (`.sln`) está compuesta por tres proyectos principales:

1. **`Model` (Capa Modelo):**

* Contiene las entidades del dominio, la lógica de negocio y los servicios necesarios.
* Configurada como proyecto de librería para que genere una .dll que pueda ser llamada desde el proyecto Web. En los pasos inciales puede configurarse como proyecto de consola para que genere un .exe con el que sea más sencillo visualizar por pantalla el estado de ejecución (si no se usa el proyecto de test)
* **Estado actual:** Entidades y servicio de usuarios implementados. Las demás funcionalidades del enunciado se desarrollan por separado.


2. **`Test` (Proyecto de pruebas de integración):**
* Verifica el comportamiento de los servicios del proyecto `Model` contra SQL Server.
* **Estado actual:** Servicio de usuarios cubierto por 22 pruebas.


3. **`Web` (Aplicación ASP.NET Web Forms):**
* Interfaz de usuario o punto de entrada de la aplicación que consume los servicios del proyecto `Model`.
* **Estado actual:**  No funcional. Contiene la configuración inicial pero carece de la funcionalidad completa.



---

## ⚙️ Requisitos Previos

* **Visual Studio** con las herramientas de desarrollo de ASP.NET y el paquete de destino de **.NET Framework 4.8**. La comprobación local se ha realizado con Visual Studio 2022.
* **SQL Server**, con una instancia local `SQLEXPRESS` en la configuración de pruebas predeterminada.
* Las dependencias indicadas en los archivos `packages.config`, restauradas mediante NuGet, y la biblioteca de la asignatura `Lib/ModelUtil.dll`.

---


## ⚙️ Integración GIT

* Puedes gestionar todo el control de versiones (crear ramas, realizar commits, pushes o fusiones) desde consola de comandos o utilizando las herramientas integradas de Git en Visual Studio

* Ventana de Git Changes: Menú View > Git Changes para ver los archivos modificados, gestionar commits y sincronizar cambios con repositorio remoto.

* Gestión de ramas: Menú Git > Manage Branches

* Extensiones compatibles: también se pueden instalar extensiones para la gestión de git (e.g. GitHub Extension for Visual Studio)

---


## 📝 Instrucciones para la Entrega

* Implementa los requisitos detallados en el enunciado de la práctica dentro de los proyectos correspondientes.
* Asegúrate de que todas las pruebas unitarias pasen satisfactoriamente antes de realizar la entrega final.
* Realiza commits frecuentes y descriptivos en tu repositorio.
* Para la primera corrección se creará un tag iteracion-1 que incluirá el código a revisar en la defensa.
* Para la segunda corrección se creará un tag iteracion-2 que incluirá el código a revisar en la defensa. Incluir en el repositorio la memoria de la práctica.
