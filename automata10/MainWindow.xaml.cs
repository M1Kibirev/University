using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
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

namespace automata10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Search_MP_Click(object sender, RoutedEventArgs e)
        {
            string text = new TextRange(vText.Document.ContentStart, vText.Document.ContentEnd).Text;
            string pattern = vSubstring.Text;

            if (string.IsNullOrEmpty(pattern))
            {
                MessageBox.Show("Введите подстроку для поиска.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int n = text.Length;
            int m = pattern.Length;

            var transition = new Dictionary<int, Dictionary<char, int>>();
            for (int state = 0; state <= m; state++)
            {
                transition[state] = [];
                foreach (char c in GetUniqueCharacters(text + pattern))
                {
                    transition[state][c] = GetNextState(pattern, m, state, c);
                }
            }

            vText.SelectAll();
            vText.Selection.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Transparent);

            int currentState = 0;
            for (int i = 0; i < n; i++)
            {
                char c = text[i];

                if (transition[currentState].TryGetValue(c, out int value))
                    currentState = value;
                else
                    currentState = 0;

                if (currentState == m)
                {
                    HighlightText(vText, i - m + 1, m);
                }
            }
        }

        private static HashSet<char> GetUniqueCharacters(string input)
        {
            var uniqueChars = new HashSet<char>();
            foreach (char c in input)
            {
                uniqueChars.Add(c);
            }
            return uniqueChars;
        }

        private static int GetNextState(string pattern, int m, int state, char x)
        {
            if (state < m && x == pattern[state])
                return state + 1;

            for (int nextState = state; nextState > 0; nextState--)
            {
                if (pattern[nextState - 1] == x)
                {
                    bool match = true;
                    for (int j = 0; j < nextState - 1; j++)
                    {
                        if (pattern[j] != pattern[state - nextState + 1 + j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                        return nextState;
                }
            }

            return 0;
        }

        private void Search_KMP_Click(object sender, RoutedEventArgs e)
        {
            string text = new TextRange(vText.Document.ContentStart, vText.Document.ContentEnd).Text;
            string pattern = vSubstring.Text;

            if (string.IsNullOrEmpty(pattern))
            {
                MessageBox.Show("Введите подстроку для поиска.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int n = text.Length;
            int m = pattern.Length;

            int[] lps = BuildLPS(pattern, m);

            vText.SelectAll();
            vText.Selection.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Transparent);

            int i = 0;
            int j = 0;
            while (i < n)
            {
                if (text[i] == pattern[j])
                {
                    i++;
                    j++;
                }

                if (j == m)
                {
                    HighlightText(vText, i - j, m);
                    j = lps[j - 1];
                }
                else if (i < n && text[i] != pattern[j])
                {
                    if (j != 0)
                        j = lps[j - 1];
                    else
                        i++;
                }
            }
        }

        private static int[] BuildLPS(string pattern, int m)
        {
            int[] lps = new int[m];
            int length = 0;
            int i = 1;

            while (i < m)
            {
                if (pattern[i] == pattern[length])
                {
                    length++;
                    lps[i] = length;
                    i++;
                }
                else
                {
                    if (length != 0)
                    {
                        length = lps[length - 1];
                    }
                    else
                    {
                        lps[i] = 0;
                        i++;
                    }
                }
            }

            return lps;
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Выберите текстовый файл"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                var _path = openFileDialog.FileName;

                string fileContent = File.ReadAllText(_path);

                vText.Document.Blocks.Clear();

                Paragraph paragraph = new();
                paragraph.Inlines.Add(new Run(fileContent));

                vText.Document.Blocks.Add(paragraph);
            }
        }

        private static void HighlightText(RichTextBox richTextBox, int startIndex, int length)
        {
            TextPointer start = richTextBox.Document.ContentStart;
            TextPointer? startPosition = GetTextPointerAt(start, startIndex);
            TextPointer? endPosition = GetTextPointerAt(start, startIndex + length);

            if (startPosition != null && endPosition != null)
            {
                TextRange range = new(startPosition, endPosition);
                range.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.LightGreen);
            }
        }

        private static TextPointer? GetTextPointerAt(TextPointer start, int index)
        {
            TextPointer pointer = start;
            int count = 0;

            while (pointer != null)
            {
                if (pointer.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = pointer.GetTextInRun(LogicalDirection.Forward);
                    if (index <= count + textRun.Length - 1)
                        return pointer.GetPositionAtOffset(index - count);

                    count += textRun.Length;
                }

                pointer = pointer.GetNextContextPosition(LogicalDirection.Forward);
            }

            return null;
        }
    }
}