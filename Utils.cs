using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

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


        public static void HighlightCharacters(RichTextBox rtb, int startIndex, int length, Brush highlightBrush)
        {
            TextPointer start = GetTextPointAt(rtb.Document.ContentStart, startIndex);
            TextPointer end = GetTextPointAt(start, length);

            if (start != null && end != null)
            {
                TextRange range = new TextRange(start, end);
                range.ApplyPropertyValue(TextElement.BackgroundProperty, highlightBrush);
            }
        }

        public static TextPointer GetTextPointAt(TextPointer from, int pos)
        {
            TextPointer ret = from;
            int i = 0;

            while ((i < pos) && (ret != null))
            {
                if (ret.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = ret.GetTextInRun(LogicalDirection.Forward);
                    if (i + textRun.Length >= pos)
                    {
                        return ret.GetPositionAtOffset(pos - i);
                    }
                    i += textRun.Length;
                    ret = ret.GetPositionAtOffset(textRun.Length);
                }
                else
                {
                    ret = ret.GetNextContextPosition(LogicalDirection.Forward);
                }
            }
            return ret;
        }

        public static char? GetNextChar(TextPointer caret)
        {
            TextPointer current = caret;
            while (current != null)
            {
                if (current.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string txt = current.GetTextInRun(LogicalDirection.Forward);
                    if (txt.Length > 0) return txt[0];
                }
                current = current.GetNextContextPosition(LogicalDirection.Forward);
            }
            return null;
        }

        public static string NormalizeIdentation()
        {
            var builder = new StringBuilder();

            var lines = GetSampleCode().Split("\n");
            
            foreach(var line in lines)
            {
                if(line.Contains(" ")
            }
        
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
