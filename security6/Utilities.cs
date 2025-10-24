using System.Text;

namespace lab6
{
    internal class Utilities
    {
        // Сгенерировать ключ
        public static int[] GetKey()
        {
            var subsequence = Enumerable.Range(0, 256).ToArray();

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

        // Инициализировать генератор
        public static int[] GetGenerator(int[] key)
        {
            var gen = Enumerable.Range(0, 256).ToArray();

            var j = 0;
            for (var i = 0; i < gen.Length; i++)
            {
                j = (j + gen[i] + key[i]) % 256;
                (gen[i], gen[j]) = (gen[j], gen[i]);
            }

            return gen;
        }

        // Получить гамму
        public static int[] GetGamma(int size, int[] gen)
        {
            var gamma = new int[size];
            var gen_temp = new int[gen.Length];
            Array.Copy(gen, gen_temp, gen_temp.Length);

            for (var k = 0; k < size; k++)
            {
                var i = 0;
                var j = 0;
                i = (i + 1) % 256;
                j = (j + gen_temp[i]) % 256;
                (gen_temp[i], gen_temp[j]) = (gen_temp[j], gen_temp[i]);
                gamma[k] = gen_temp[(gen_temp[i] + gen_temp[j]) % 256];
            }

            return gamma;
        }

        // Зашифровать
        public static string Encrypte(string message, int[] gamma)
        {
            var result = new StringBuilder();

            for (var i = 0; i < message.Length; i++)
            {
                var hb = (byte)(message[i] >> 8);
                var lb = (byte)(message[i] & 0xFF);

                lb = (byte)(lb ^ (byte)gamma[i * 2]);
                hb = (byte)(hb ^ (byte)gamma[i * 2]);

                ushort combined = (ushort)((hb << 8) | lb);
                result.Append(Convert.ToChar(combined));
            }

            return result.ToString();
        }

        // Расшифровать
        public static string Decrypte(string message, int[] gamma)
        {
            var result = new StringBuilder();

            for (var i = 0; i < message.Length; i++)
            {
                var hb = (byte)(message[i] >> 8);
                var lb = (byte)(message[i] & 0xFF);

                lb = (byte)(lb ^ (byte)gamma[i * 2]);
                hb = (byte)(hb ^ (byte)gamma[i * 2]);

                ushort combined = (ushort)((hb << 8) | lb);
                result.Append(Convert.ToChar(combined));
            }

            return result.ToString();
        }
    }
}
