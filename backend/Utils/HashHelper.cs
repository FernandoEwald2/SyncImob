using System.Security.Cryptography;
using System.Text;

namespace backend.Utils
{
    public static class HashHelper
    {
        /// <summary>SHA-256 em hexadecimal (64 caracteres).</summary>
        public static string Sha256(string texto) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto))).ToLowerInvariant();

        /// <summary>MD5 em hexadecimal minúsculo, igual ao que o painel calcula no navegador.</summary>
        public static string Md5(string texto) =>
            Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(texto))).ToLowerInvariant();
    }
}
