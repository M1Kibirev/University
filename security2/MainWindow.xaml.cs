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

namespace lab2
{
    public partial class MainWindow : Window
    {
        private readonly string _alphabet;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация алфавита
            _alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ"; // абвгдеёжзийклмнопрстуфхцчшщъыьэюя

            vText.Text = "МЕТОД ПРЯМОГО ПЕРЕБОРА";
            vKey.Text = "ВЫБРАТЬ";
        }

        private void Encrypt_Click(object sender, RoutedEventArgs e)
        {
            var result = string.Empty;
            var k = 0;

            foreach (var c in vText.Text)
            {
                var i = _alphabet.IndexOf(c);

                if (i != -1)
                {
                    var j = _alphabet.IndexOf(vKey.Text[k % vKey.Text.Length]);

                    result += _alphabet[(i + j) % _alphabet.Length];

                    k++;
                }
                else
                {
                    result += c;
                }
            }

            vResult.Items.Add(result);
            Debug.WriteLine(result);
        }

        private void Decrypt_Click(object sender, RoutedEventArgs e)
        {
            var result = string.Empty;
            var k = 0;

            foreach (var c in vText.Text)
            {
                var i = _alphabet.IndexOf(c);

                if (i != -1)
                {
                    var j = _alphabet.IndexOf(vKey.Text[k % vKey.Text.Length]);

                    result += _alphabet[(i - j + _alphabet.Length) % _alphabet.Length];

                    k++;
                }
                else
                    result += c;
            }

            vResult.Items.Add(result);
            Debug.WriteLine(result);
        }
    }
}