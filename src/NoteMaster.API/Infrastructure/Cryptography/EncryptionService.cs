using System.Security.Cryptography;
using System.Text;

namespace NoteMaster.API.Infrastructure.Cryptography
{
    public class EncryptionService
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;

        public EncryptionService(IConfiguration configuration)
        {
            var key = configuration["Encryption:Key"]
                ?? throw new InvalidOperationException("Encryption:Key não configurada.");
            var iv = configuration["Encryption:IV"]
                ?? throw new InvalidOperationException("Encryption:IV não configurada.");

            _key = Convert.FromBase64String(key);
            _iv = Convert.FromBase64String(iv);
        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;

            var encryptor = aes.CreateEncryptor();
            var inputBytes = Encoding.UTF8.GetBytes(plainText);
            var result = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

            return Convert.ToBase64String(result);
        }

        public string Decrypt(string cipherText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;

            var decryptor = aes.CreateDecryptor();
            var inputBytes = Convert.FromBase64String(cipherText);
            var result = decryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

            return Encoding.UTF8.GetString(result);
        }
    }
}
