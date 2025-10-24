using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab4
{
    public partial class MainWindow : Window
    {
        private string _text;
        private string _alphabet;
        private int _step;

        private int[,] _matrix;
        private int[,] _inverseMatrix;

        private int[] _vector;

        public MainWindow()
        {
            InitializeComponent();

            wText.Text = "У_АННЫ_НОТЫ";
            wAlphabet.Text = "АОУЫНТ_";
            wStep.Text = "3";

            _text = wText.Text;
            _alphabet = wAlphabet.Text;
            
            _ = int.TryParse(wStep.Text, out _step);
        }

        private void GenerateMatrix_Click(object sender, RoutedEventArgs e)
        {
            _text = wText.Text;
            _alphabet = wAlphabet.Text;

            _ = int.TryParse(wStep.Text, out _step);

            _matrix = Utilities.GenerateMatrix(_step, _alphabet.Length);
            _inverseMatrix = Utilities.NormalizeMatrix(Utilities.GetInverseMatrix(_matrix, _alphabet.Length), _alphabet.Length);

            wOutput.Items.Add($"Сгенерированная матрица: {Utilities.MatrixToString(_matrix)}");
            wOutput.Items.Add($"Обратная матрица: {Utilities.MatrixToString(_inverseMatrix)}");
        }

        private void GenerateVector_Click(object sender, RoutedEventArgs e)
        {
            _alphabet = wAlphabet.Text;
            _text = wText.Text;

            _ = int.TryParse(wStep.Text, out _step);

            _vector = Utilities.GenerateRandomVector(_step);

            wOutput.Items.Add($"Сгенерирован вектор: {Utilities.VectorToString(_vector)}");
        }

        private void Encrypte_Click(object sender, RoutedEventArgs e)
        {
            _text = wText.Text;
            _alphabet = wAlphabet.Text;

            _ = int.TryParse(wStep.Text, out _step);

            // Получаем последовательности
            int[,] subsequences = Utilities.GetSubsequence(_text, _alphabet, _step);

            StringBuilder encryptedTextBuilder = new StringBuilder();

            for (int i = 0; i < subsequences.GetLength(0); i++)
            {
                int[] vector = new int[_step];
                for (int j = 0; j < _step; j++)
                {
                    vector[j] = subsequences[i, j];
                }

                // Шифрование Y = (XA + H) mod N
                int[] encryptedVector = new int[_step];
                for (int j = 0; j < _step; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < _step; k++)
                    {
                        sum += vector[k] * _matrix[k, j];
                    }
                    encryptedVector[j] = (sum + _vector[j]) % _alphabet.Length;
                }

                encryptedTextBuilder.Append(string.Join("", encryptedVector.Select(index => _alphabet[index])));
            }

            wOutput.Items.Add($"Зашифрованный текст: {encryptedTextBuilder}");
        }

        private void Decrypte_Click(object sender, RoutedEventArgs e)
        {
            _text = wText.Text;
            _alphabet = wAlphabet.Text;

            _ = int.TryParse(wStep.Text, out _step);

            int[,] encryptedVectors = Utilities.GetSubsequence(_text, _alphabet, _step);
            StringBuilder decryptedTextBuilder = new StringBuilder();

            for (int i = 0; i < encryptedVectors.GetLength(0); i++)
            {
                int[] encryptedVector = new int[_step];
                for (int j = 0; j < _step; j++)
                {
                    encryptedVector[j] = encryptedVectors[i, j];
                }

                // Расшифровка: X = ((Y - H) * A^-1) mod N
                int[] decryptedVector = new int[_step];
                for (int j = 0; j < _step; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < _step; k++)
                    {
                        int diff = (encryptedVector[k] - _vector[k] + _alphabet.Length) % _alphabet.Length;
                        sum += diff * _inverseMatrix[k, j];
                    }
                    decryptedVector[j] = ((sum % _alphabet.Length) + _alphabet.Length) % _alphabet.Length; // Корректный модуль
                }

                foreach (var index in decryptedVector)
                {
                    if (index < 0 || index >= _alphabet.Length)
                    {
                        throw new ArgumentOutOfRangeException($"Индекс {index} выходит за пределы алфавита длины {_alphabet.Length}.");
                    }

                    decryptedTextBuilder.Append(_alphabet[index]);
                }
            }

            // Удаляем добавленные символы
            string decryptedText = decryptedTextBuilder.ToString();
            decryptedText = decryptedText.Substring(0, _text.Length);

            wOutput.Items.Add($"Расшифрованный текст: {decryptedText}");
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            wOutput.Items.Clear();
        }
    }
}