using System.Diagnostics;
using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace CodeType
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int _keyStrokeCount { get; set; }
        public int _mistakesCount { get; set; }
        Stopwatch _stopwatch = new Stopwatch();

        int _currentIndex = 0;
        public string originalText { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            _keyStrokeCount = 0;
            _mistakesCount = 0;

            var sample = Utils.GetSampleCode();

            originalText = sample.ReplaceLineEndings("\n");


            Console.WriteLine($"the sample : {originalText.IndexOf('\n')}");
            Utils.SetText(codetxt, sample);

            var start = codetxt.CaretPosition.GetPositionAtOffset(0);
            var next = codetxt.CaretPosition.GetPositionAtOffset(1);
            codetxt.CaretPosition = start;
            codetxt.Selection.Select(start, next);
            codetxt.Focus();
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {

        }

        private void codetxt_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            char? charAfter = originalText[_currentIndex];

            if (e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Down || e.Key == Key.Up)
                e.Handled = true;

            // BackSpace to go back to previous position
            // Once corrected, it's not counted as a mistake so accuracy is not affected

            if (e.Key == Key.Back)
            {
                MoveCursorBackward();
                e.Handled = true;
            }

            if (e.Key == Key.Space)
            {
                if (charAfter != ' ')
                    Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Red);
                else
                {
                    Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Transparent);
                    Console.WriteLine("Typed space, Good!");
                }

                e.Handled = true;
                MoveCursorForward();
            }

            if (e.Key == Key.Tab)
            {
                int offset = originalText.Length - _currentIndex;

                if(offset >= 4)
                {
                    if (!originalText.Substring(_currentIndex, 4).Equals("    "))
                    {
                        Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Red);
                        MoveCursorForward();
                    }
                    else
                    {
                        Console.WriteLine("Typed tab, Good!");
                        Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Transparent);

                        for (var i = 0; i < 4; i++)
                        {
                            MoveCursorForward();
                        }
                    }
                }

                e.Handled = true;

            }

            if (e.Key == Key.Enter)
            {
                if (charAfter != '\n')
                    Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Red);
                else
                {
                    Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Transparent);
                    Console.WriteLine("Typed Enter, Good!");

                    MoveCursorForward();


                    while (_currentIndex < originalText.Length)
                    {
                        if (originalText[_currentIndex] == ' ' || originalText[_currentIndex] == '\t')
                            _currentIndex++;

                        else
                            break;
                    }

                    TextPointer caret = Utils.GetTextPointAt(codetxt.Document.ContentStart, _currentIndex);
                    codetxt.CaretPosition = caret;
                }

                e.Handled = true;
            }

        }

        private void codetxt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
           _stopwatch.Start();
            _keyStrokeCount++;

            timerTxt.Text = WordsPerMinute().ToString();

            char? charAfter = originalText[_currentIndex];

            //Console.WriteLine($"Typed key is {e.ControlText} and expected char is {charAfter}");

            if (e.Text != null && charAfter != null)
                if (e.Text != charAfter.ToString())
                {
                    Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Red);
                    _mistakesCount++;
                }
                else
                    Utils.HighlightCharactersBackground(codetxt, _currentIndex, 1, Brushes.Transparent);

            e.Handled = true;

            MoveCursorForward();

        }

      
        private void MoveCursorForward()
        {
            Utils.HighlightCharactersForeGround(codetxt, _currentIndex, 1, Brushes.White);

            if (_currentIndex + 1 < originalText.Length)
            {
                _currentIndex++;
                TextPointer caret = Utils.GetTextPointAt(codetxt.Document.ContentStart, _currentIndex);
                codetxt.CaretPosition = caret;
            }
            else
            {
                Console.WriteLine("Typing completed!");
                _stopwatch.Stop();
                TimeSpan ts = _stopwatch.Elapsed;
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                     ts.Hours, ts.Minutes, ts.Seconds,
                     ts.Milliseconds / 10);

                timerTxt.Text = elapsedTime;
            }
        }

        private void MoveCursorBackward()
        {
            if (_currentIndex > 0)
            {
                _currentIndex--;
                TextPointer caret = Utils.GetTextPointAt(codetxt.Document.ContentStart, _currentIndex);
                codetxt.CaretPosition = caret;
            }
            else
            {
                Console.WriteLine("Back to start!");
            }
        }

        private double WordsPerMinute()
        {
            double minutes = _stopwatch.Elapsed.TotalMinutes;
            double wpm = 0;

            if(minutes > 0)
             wpm = (_currentIndex / 5.0) / minutes;

            return Math.Round(wpm);
        }


        private void codetxt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}