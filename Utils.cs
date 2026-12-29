using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace CodeType
{
    class Utils
    {
        public static string Text(RichTextBox txt)
        {
            TextRange textRange = new TextRange(txt.Document.ContentStart, txt.Document.ContentEnd);
            return textRange.Text;
        }
        public static void SetText(RichTextBox richTextBox1, string text)
        {
            richTextBox1.Document.Blocks.Clear();
            richTextBox1.Document.Blocks.Add(new Paragraph(new Run(text)));
        }

        public static void HighlightCharactersBackground(RichTextBox rtb, int startIndex, int length, Brush highlightBrush)
        {
            TextPointer start = GetTextPointAt(rtb.Document.ContentStart, startIndex);
            TextPointer end = GetTextPointAt(start, length);

            if (start != null && end != null)
            {
                TextRange range = new TextRange(start, end);
                range.ApplyPropertyValue(TextElement.BackgroundProperty, highlightBrush);
            }
        }
        public static void HighlightCharactersForeGround(RichTextBox rtb, int startIndex, int length, Brush highlightBrush)
        {
            TextPointer start = GetTextPointAt(rtb.Document.ContentStart, startIndex);
            TextPointer end = GetTextPointAt(start, length);

            if (start != null && end != null)
            {
                TextRange range = new TextRange(start, end);
                range.ApplyPropertyValue(TextElement.ForegroundProperty, highlightBrush);
            }
        }
        /*
         */

        public static TextPointer GetTextPointAt(TextPointer from, int pos)
        {
            if (pos < 0)
                throw new ArgumentOutOfRangeException(nameof(pos));

            TextPointer? ret = from;
            int i = 0;

            while (ret != null && i < pos)
            {
                var context = ret.GetPointerContext(LogicalDirection.Forward);

                if (context == TextPointerContext.Text)
                {
                    string textRun = ret.GetTextInRun(LogicalDirection.Forward);
                    int offset = 0;

                    while (offset < textRun.Length && i < pos)
                    {
                        if (textRun[offset] == '\r' &&
                            offset + 1 < textRun.Length &&
                            textRun[offset + 1] == '\n')
                        {
                            offset += 2;
                        }
                        else
                        {
                            offset++;
                        }
                        i++;
                    }

                    ret = ret.GetPositionAtOffset(
                        offset, LogicalDirection.Forward);
                }
                else if (context == TextPointerContext.ElementStart &&
                         ret.GetAdjacentElement(LogicalDirection.Forward)
                             is LineBreak lineBreak)
                {
                    i++;
                    ret = lineBreak.ElementEnd.GetPositionAtOffset(
                        0, LogicalDirection.Forward);
                }
                else
                {
                    ret = ret.GetNextContextPosition(LogicalDirection.Forward);
                }
            }

            if (ret == null || i != pos)
                throw new ArgumentOutOfRangeException(nameof(pos));

            return ret.GetPositionAtOffset(0, LogicalDirection.Forward);
        }

        public static string GetSampleCode()
        {
            return @"public class SimpleBufferPool
                            {
                                private readonly Stack<byte[]> _pool = new();
                                private readonly int _bufferSize;
                                public SimpleBufferPool(int size, int initialCount)
                                {
                                    _bufferSize = size;
                                    for (int i = 0; i < initialCount; i++) _pool.Push(new byte[size]);
                                }
                                public byte[] Rent()
                                {
                                    lock (_pool) return _pool.Count > 0 ? _pool.Pop() : new byte[_bufferSize];
                                }
                                public void Return(byte[] buffer)
                                {
                                    if (buffer.Length != _bufferSize) return;
                                    lock (_pool) _pool.Push(buffer);
                                }
                                public int Available => _pool.Count;
                                public void Clear() { lock (_pool) _pool.Clear(); }
                            }";
        }
    }
}
