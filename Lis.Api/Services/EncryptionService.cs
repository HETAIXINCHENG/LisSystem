using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

namespace Lis.Api.Services;

public class EncryptionService : IEncryptionService
{
    private readonly string _aesKey;
    private readonly int _keySize = 256;
    private readonly int _blockSize = 128;

    public EncryptionService(IConfiguration configuration)
    {
        _aesKey = configuration["Encryption:AESKey"] ?? throw new InvalidOperationException("AES Key not configured");
        
        // 确保密钥长度为32字节
        if (_aesKey.Length < 32)
        {
            _aesKey = _aesKey.PadRight(32, '0');
        }
        else if (_aesKey.Length > 32)
        {
            _aesKey = _aesKey.Substring(0, 32);
        }
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        using (var aes = Aes.Create())
        {
            aes.KeySize = _keySize;
            aes.BlockSize = _blockSize;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = Encoding.UTF8.GetBytes(_aesKey);
            aes.GenerateIV();

            using (var encryptor = aes.CreateEncryptor())
            {
                var plainBytes = Encoding.UTF8.GetBytes(plainText);
                var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // 将IV和密文组合
                var result = new byte[aes.IV.Length + cipherBytes.Length];
                Array.Copy(aes.IV, 0, result, 0, aes.IV.Length);
                Array.Copy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

                return Convert.ToBase64String(result);
            }
        }
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return string.Empty;

        try
        {
            var fullCipher = Convert.FromBase64String(cipherText);

            using (var aes = Aes.Create())
            {
                aes.KeySize = _keySize;
                aes.BlockSize = _blockSize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = Encoding.UTF8.GetBytes(_aesKey);

                // 提取IV
                var iv = new byte[16];
                Array.Copy(fullCipher, 0, iv, 0, iv.Length);
                aes.IV = iv;

                // 提取密文
                var cipher = new byte[fullCipher.Length - iv.Length];
                Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);

                using (var decryptor = aes.CreateDecryptor())
                {
                    var plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
        }
        catch
        {
            return string.Empty;
        }
    }

    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }
}

