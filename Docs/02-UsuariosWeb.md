# A2 — Usuarios, sesión y retorno

Depende de A1. Parte de las páginas de Lucía y del patrón de MiniPortal: Page_Load con `!IsPostBack`, validadores, SessionManager, DTO de perfil, servicio y excepciones convertidas en mensajes.

## Comportamiento

- Registro crea el usuario, autentica y retorna al destino local solicitado. El enlace de registro desde login conserva ReturnUrl.
- Login usa IUsuarioService.Login con la contraseña introducida; «recordar» controla la persistencia del ticket FormsAuthentication. No guarda contraseñas ni hashes en cookies.
- Con ticket válido y una sesión nueva, se recarga el perfil desde el servicio. Una sesión sin autenticación válida no mantiene una identidad antigua.
- Logout borra datos de sesión, abandona la sesión y elimina el ticket. Un nuevo acceso privado vuelve al login.
- Guardar perfil muestra confirmación y actualiza el saludo. Cambiar contraseña usa el servicio existente y muestra el resultado.
- Navigation centraliza el retorno local; no permite salir del sitio mediante ReturnUrl externo. Las operaciones usan el login de sesión, nunca uno enviado como identidad por el formulario.
- Los textos de formularios y feedback están en App_GlobalResources/Marketplace.resx. Se conserva Common para la maestra y sus idiomas existentes. Esta entrega añade una versión española de los textos nuevos, como permite el enunciado.

## Referencias y adaptaciones

MiniPortal 4.2.1: Pages/User/{Authentication,Register,UpdateUserProfile,ChangePassword,Logout}.aspx y Web/HTTP/Session/SessionManager.cs. Lucía agrupa el cambio de contraseña con el perfil y la salida en la maestra; se mantiene esa decisión.

Adaptaciones: login string en lugar de userProfileId numérico; UsuarioDetails/LoginResult existentes; cookie de autenticación protegida en lugar de recuperar credenciales antiguas desde el navegador. No se modifica PasswordHasher ni se reimplementa el servicio.

## Comprobaciones automáticas

UsersWebTest recorre por HTTP registro y retorno, login tras ruta privada, contraseña incorrecta, ticket persistente, reinicio sin persistencia, logout, perfil/contraseña y rechazo del retorno externo. No simula resultados del servicio: comprueba la base real de pruebas.

```powershell
powershell -ExecutionPolicy Bypass -File .\Test\Scripts\Test-Web.ps1 -Filter 'TestCategory=WebUsers'
```

Para validación visual: registrar una cuenta, cambiar nombre y contraseña, salir, intentar la contraseña anterior y entrar con la nueva. Probar también el retorno desde una acción privada. Las páginas de comentarios/reportes las integra Juan.
