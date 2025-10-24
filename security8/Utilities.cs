using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab8
{
    internal class Utilities
    {
        // Проверка числа на простоту
        private static bool IsPrime(int number)
        {
            if (number < 1) return false;

            for (var i = 2; i <= Math.Sqrt(number); i++)
                if (number % i == 0) return false;

            return true;
        }

        // Сгенерировать простое число
        private static int GenerateRandomPrime(int bitLength)
        {
            while (true)
            {
                // Генерируем случайное число
                int candidate = RandomOddInteger(bitLength);
                if (IsPrime(candidate))
                {
                    return candidate;
                }
            }
        }

        // Генерация случайного нечетного числа заданной длины в битах
        private static int RandomOddInteger(int bitLength)
        {
            int result;
            var random = new Random();

            do
            {
                result = random.Next(1 << (bitLength - 1), 1 << bitLength);
            } while (result % 2 == 0);

            return result;
        }

        // Метод для генерации двух различных простых чисел p и q
        public static (int p, int q) GenerateDistinctPrimes(int bitLength)
        {
            int p = GenerateRandomPrime(bitLength);
            int q;

            do
            {
                q = GenerateRandomPrime(bitLength);
            } while (p == q);

            return (p, q);
        }

        // Вычислить n
        public static int CalculateN(int p, int q)
        {
            return p * q;
        }

        // Вычислить e
        public static int CalculateEuler(int p, int q)
        {
            return (p - 1) * (q - 1);
        }

        // Выбрать e, взаимно простое с f
        public static int SelectE(int phi)
        {
            var e = 65537;

            while (GCD(e, phi) != 1) e++;

            return e;
        }

        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                var temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        // Вычислить d, обратное к e
        public static int CalculateD(int e, int phi)
        {
            var d = 0;

            for (var k = 1; k < phi; k++)
                if ((e * k) % phi == 1)
                {
                    d = k;
                    break;
                }

            return d;
        }

        public static int ModularExponentiation(int baseVal, int expo, int mod)
        {
            var result = 1;

            while (expo > 0)
            {
                if ((expo & 1) == 1)
                    result = (result * baseVal) % mod;

                baseVal = (baseVal * baseVal) % mod;
                expo >>= 1;
            }
            return result;
        }

        // Шифрование - c = m^e mod n 
        public static int Encrypt(int m, int e, int n)
        {
            return ModularExponentiation(m, e, n);
        }

        // Дешифрование - m = c^e mod n
        public static int Decrypt(int c, int d, int n)
        {
            return ModularExponentiation(c, d, n);
        }
    }
}
