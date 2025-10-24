using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab7
{
    internal class Utilities
    {
        // Преобразовать строку в её бинарное представление (16 бит на символ)
        public static string TextToBinary(string text)
        {
            var result = new StringBuilder();
            foreach (char c in text)
                result.Append(Convert.ToString(c, 2).PadLeft(16, '0'));
            return result.ToString();
        }

        // Кодирование строки с использованием шифра Хэмминга (7,4)
        public static string Encrypte(string binaryString)
        {
            var encodedString = new StringBuilder();
            for (int i = 0; i < binaryString.Length; i += 4)
            {
                var chunk = binaryString.Substring(i, Math.Min(4, binaryString.Length - i)).PadRight(4, '0');
                int d1 = chunk[0] - '0';
                int d2 = chunk[1] - '0';
                int d3 = chunk[2] - '0';
                int d4 = chunk[3] - '0';

                int p1 = d1 ^ d2 ^ d4;
                int p2 = d1 ^ d3 ^ d4;
                int p3 = d2 ^ d3 ^ d4;

                encodedString.Append($"{p1}{p2}{d1}{p3}{d2}{d3}{d4}");
            }
            return encodedString.ToString();
        }

        // Ломание строки — инвертировать один случайный бит
        public static string Break(string binaryString)
        {
            var random = new Random();
            int bitToInvert = random.Next(0, binaryString.Length);
            var brokenString = new StringBuilder(binaryString);
            brokenString[bitToInvert] = binaryString[bitToInvert] == '0' ? '1' : '0';
            return brokenString.ToString();
        }

        // Декодирование строки с исправлением ошибки
        public static string Decrypte(string encodedString)
        {
            var decodedString = new StringBuilder();
            for (int i = 0; i < encodedString.Length; i += 7)
            {
                var chunk = encodedString.Substring(i, 7);

                int p1 = chunk[0] - '0';
                int p2 = chunk[1] - '0';
                int d1 = chunk[2] - '0';
                int p3 = chunk[3] - '0';
                int d2 = chunk[4] - '0';
                int d3 = chunk[5] - '0';
                int d4 = chunk[6] - '0';

                int s1 = p1 ^ d1 ^ d2 ^ d4;
                int s2 = p2 ^ d1 ^ d3 ^ d4;
                int s3 = p3 ^ d2 ^ d3 ^ d4;

                int errorPosition = s1 * 1 + s2 * 2 + s3 * 4;

                if (errorPosition != 0)
                {
                    var chunkBuilder = new StringBuilder(chunk);
                    chunkBuilder[errorPosition - 1] = chunk[errorPosition - 1] == '0' ? '1' : '0';
                    chunk = chunkBuilder.ToString();
                }

                decodedString.Append($"{chunk[2]}{chunk[4]}{chunk[5]}{chunk[6]}");
            }
            return decodedString.ToString();
        }

        // Преобразовать бинарную строку в текст (16 бит на символ)
        public static string BinaryToText(string binaryString)
        {
            var result = new StringBuilder();
            for (int i = 0; i < binaryString.Length; i += 16)
            {
                var byteString = binaryString.Substring(i, 16);
                result.Append((char)Convert.ToInt32(byteString, 2));
            }
            return result.ToString();
        }
    }
}
