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

namespace CodeType
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int _currentIndex = 0;
        public string originalText { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            var sample = Utils.GetSampleCode();
            originalText = sample;

            Utils.SetText(codetxt, sample);

            var start = codetxt.CaretPosition.GetPositionAtOffset(0);
            var next = codetxt.CaretPosition.GetPositionAtOffset(1);
            codetxt.CaretPosition = start;
            codetxt.Selection.Select(start, next);

            codetxt.Focus();
        }

        private void codetxt_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            char? charAfter = originalText[_currentIndex];

            // BackSpace to go back to previous position
            // Once corrected, it's not counted as a mistake so accuracy is not affected

            if (e.Key == Key.Space)
            {
                if (charAfter != ' ')
                    Utils.HighlightCharacters(codetxt, _currentIndex, 1, Brushes.Red);
                else
                    Console.WriteLine("Typed space, Good!");

                e.Handled = true;
                MoveCursorForward();
            }

            if (e.Key == Key.Tab)
            {
                if (charAfter != "\\t')
                    Utils.HighlightCharacters(codetxt, _currentIndex, 1, Brushes.Red);
                else
                    Console.WriteLine("Typed space, Good!");

                e.Handled = true;
                MoveCursorForward();
            }

        }

        private void codetxt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char? charAfter = originalText[_currentIndex];

            Console.WriteLine($"Typed key is {e.ControlText} and expected char is {charAfter}");

            if (e.Text != null && charAfter != null && e.Text != charAfter.ToString())
                Utils.HighlightCharacters(codetxt, _currentIndex, 1, Brushes.Red);

            e.Handled = true;

            MoveCursorForward();

        }

        private void MoveCursorForward()
        {
            if (_currentIndex + 1 < originalText.Length)
            {
                _currentIndex++;
                TextPointer caret = Utils.GetTextPointAt(codetxt.Document.ContentStart, _currentIndex);
                codetxt.CaretPosition = caret;
            }
            else
            {
                Console.WriteLine("Typing completed!");
            }
        }

        private void codetxt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}