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

namespace lab1
{
    public partial class MainWindow : Window
    {
        private readonly string _alphabet;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация алфавита
            _alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ"; // абвгдеёжзийклмнопрстуфхцчшщъыьэюя

            vText.Text = "ПРИВЕТ, МИР!";
            vKey.Text = "4";
        }

        private void Encrypt_Click(object sender, RoutedEventArgs e)
        {
            var result = string.Empty;

            foreach (char c in vText.Text)
            {
                var i = _alphabet.IndexOf(c);

                if (i != -1)
                {
                    var j = (i + int.Parse(vKey.Text)) % _alphabet.Length;
                    result += _alphabet[j];
                }
                else
                    result += c;
            }

            vResult.Items.Add(result);
            Debug.WriteLine(result);
        }

        private void Decrypt_Click(object sender, RoutedEventArgs e)
        {
            var result = string.Empty;

            foreach (char c in vText.Text)
            {
                var i = _alphabet.IndexOf(c);

                if (i != -1)
                {
                    var j = (i - int.Parse(vKey.Text) + _alphabet.Length) % _alphabet.Length;
                    result += _alphabet[j];
                }
                else
                    result += c;
            }

            vResult.Items.Add(result);
            Debug.WriteLine(result);
        }
    }
}