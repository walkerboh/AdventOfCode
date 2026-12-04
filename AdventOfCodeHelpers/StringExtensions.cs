using System.Security.Cryptography;
using System.Text;

namespace AdventOfCodeHelpers
{
    public static class StringExtensions
    {
        public static string Md5Hash(this string input) => Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(input))).ToLower();
        public static IEnumerable<string> Chunk(this string input, int chunkSize)
        {
            for (int i = 0; i < input.Length; i += chunkSize)
            {
                yield return input.Substring(i, Math.Min(chunkSize, input.Length - i));
            }
        }
    }
}
