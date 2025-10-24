using System.Diagnostics;
using System.Text;

namespace lab5
{
    internal static class Utilities
    {
        // Преобразовать символ в его двоичное представление 
        public static string CharToBinary(char symbol)
        {
            return Convert.ToString(symbol, 2).PadLeft(16, '0');
        }

        // Конкатенировать двоичные представления символов
        public static string Concatenate(string[] subsequence)
        {
            var result = new StringBuilder();

            foreach (var item in subsequence)
                result.Append(item);

            return result.ToString();
        }

        // Вернуть случайную перестановку методом Фишера-Йейтса
        public static int[] Permute(int size)
        {
            var subsequence = Enumerable.Range(0, size).ToArray();

            var result = new int[subsequence.Length];
            Array.Copy(subsequence, result, subsequence.Length);

            var random = new Random();
            var n = result.Length;

            while (n > 1)
            {
                n--;
                var k = random.Next(0, n + 1);

                (result[n], result[k]) = (result[k], result[n]);
            }

            return result;
        }

        // Зашифровать строку по блоку перестановок
        public static string EncrypteByPermutation(string word, int[] permutation)
        {
            var result = new StringBuilder();

            for (var i = 0; i < permutation.Length; i++)
                result.Append(word[permutation[i]]);

            return result.ToString();
        }

        // Расшифровать строку по блоку перестановок
        public static string DecrypteByPermutation(string word, int[] permutation)
        {
            var result = new char[word.Length];

            for (var i = 0; i < permutation.Length; i++)
                result[permutation[i]] = word[i];

            return new string(result);
        }

        // Перевести число из двоичной в десятичную систему
        private static int BinaryToDecimal(string number)
        {
            return Convert.ToInt32(number, 2);
        }

        // Перевести число из десятичной в двоичную систему
        private static string DecimalToBinary(int number)
        {
            Debug.WriteLine(Convert.ToString(number, 2).PadLeft(4, '0'));
            return Convert.ToString(number, 2).PadLeft(4, '0');
        }

        // Зашифровать часть строки по блоку замены
        private static string EncrypteBySBlock(string part, int[] premutation)
        {
            return DecimalToBinary(premutation[BinaryToDecimal(part)]);
        }

        // Расшифровать часть строки по блоку замены
        private static string DecrypteBySBlock(string part, int[] premutation)
        {
            return DecimalToBinary(Array.IndexOf(premutation, BinaryToDecimal(part)));
        }

        // Шифрующий S-блок
        public static string EncrypteBySubstitutions(string word, int[] premutation)
        {
            var countOfParts = word.Length / 4;
            var encryptedParts = new string[countOfParts];

            for (var i = 0; i < countOfParts; i++)
            {
                encryptedParts[i] = EncrypteBySBlock(word.Substring(i * 4, 4), premutation);
            }

            var result = new StringBuilder();

            for (var i = 0; i < countOfParts; i++)
            {
                result.Append(encryptedParts[i]);
            }

            return result.ToString();
        }

        // Дешифрующий S-блок
        public static string DecrypteBySubstitutions(string word, int[] premutation)
        {
            var countOfParts = word.Length / 4;
            var decryptedParts = new string[countOfParts];

            for (var i = 0; i < countOfParts; i++)
            {
                decryptedParts[i] = DecrypteBySBlock(word.Substring(i * 4, 4), premutation);
            }

            var result = new StringBuilder();

            for (var i = 0; i < countOfParts; i++)
            {
                result.Append(decryptedParts[i]);
            }

            return result.ToString();
        }

        // Преобразовать бинарную последовательность в символ
        public static string BinaryToString(string word)
        {
            var result = new StringBuilder();

            for (var i = 0; i < word.Length; i += 16)
            {
                result.Append(Convert.ToChar(Convert.ToInt32(word.Substring(i, 16), 2)));
            }

            return result.ToString();
        }
    }
}
