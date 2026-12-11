using System;
using System.Globalization;
using System.Security.Cryptography;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.UsuarioService.Util
{
    // Formato autocontenido que cabe en USUARIO.Contrasena (varchar(255)).
    // Cada registro utiliza una sal aleatoria; el hash nunca se devuelve a la web.
    internal static class PasswordHasher
    {
        private const int Iterations = 600000;
        private const int SaltLength = 16;
        private const int HashLength = 32;
        private const string Algorithm = "PBKDF2-SHA256";

        internal static string Hash(string password)
        {
            byte[] salt = new byte[SaltLength];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            using (var derivation = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return Algorithm + "$" + Iterations.ToString(CultureInfo.InvariantCulture) + "$"
                    + Convert.ToBase64String(salt) + "$"
                    + Convert.ToBase64String(derivation.GetBytes(HashLength));
            }
        }

        internal static bool Verify(string password, string storedPassword)
        {
            if (password == null || storedPassword == null)
                return false;

            string[] parts = storedPassword.Split('$');
            if (parts.Length != 4 || parts[0] != Algorithm
                || parts[1] != Iterations.ToString(CultureInfo.InvariantCulture))
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                if (salt.Length != SaltLength || expected.Length != HashLength)
                    return false;

                using (var derivation = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] actual = derivation.GetBytes(HashLength);
                    int difference = 0;
                    for (int i = 0; i < HashLength; i++)
                        difference |= actual[i] ^ expected[i];
                    return difference == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
