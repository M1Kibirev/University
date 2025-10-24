using System.Diagnostics;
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

namespace lab3
{
    public partial class MainWindow : Window
    {
        private readonly string _alphabet;

        public MainWindow()
        {
            InitializeComponent();

            _alphabet = "АОИНТК_";
            // АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя

            vText.Text = "НИТКА_И_КОТ";
            vKeyA.Text = "5";
            vKeyB.Text = "8";
        }

        private void Encrypt_Click(object sender, RoutedEventArgs e)
        {
            if (MathNet.Numerics.Euclid.GreatestCommonDivisor(int.Parse(vKeyA.Text), _alphabet.Length) != 1)
            {
                MessageBox.Show("Выберите взаимно простое А", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                // 1, 5, 7, 13, 17, 19, 23, 25, 29, 31, 35, 37, 41, 43, 47, 49, 53, 55, 59, 61, 65
                return;
            }

            var result = string.Empty;

            foreach (var c in vText.Text)
            {
                var i = _alphabet.IndexOf(c);

                if (i != -1)
                {
                    var j = (int.Parse(vKeyA.Text) * i + int.Parse(vKeyB.Text)) % _alphabet.Length;

                    result += _alphabet[j];
                }
                else
                    result += c;
            }

            vResult.Items.Add(result);
        }

        private void Decrypt_Click(object sender, RoutedEventArgs e)
        {
            if (MathNet.Numerics.Euclid.GreatestCommonDivisor(int.Parse(vKeyA.Text), _alphabet.Length) != 1)
            {
                MessageBox.Show("Выберите взаимно простое А", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                // 1, 5, 7, 13, 17, 19, 23, 25, 29, 31, 35, 37, 41, 43, 47, 49, 53, 55, 59, 61, 65
                return;
            }

            var result = string.Empty;

            foreach (var c in vText.Text)
            {
                var i = _alphabet.IndexOf(c);

                try
                {
                    var a = Inverse(int.Parse(vKeyA.Text), _alphabet.Length);

                    if (i != -1)
                    {
                        var j = a * (i - int.Parse(vKeyB.Text) + _alphabet.Length) % _alphabet.Length;

                        result += _alphabet[j];
                    }
                    else
                        result += c;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            vResult.Items.Add(result);
        }

        private static int Inverse(int a, int m)
        {
            a = a % m;
            for (int x = 1; x < m; x++)
            {
                if (a * x % m == 1)
                {
                    return x;
                }
            }
            throw new Exception("Число не имеет обратного");
        }
    }
}