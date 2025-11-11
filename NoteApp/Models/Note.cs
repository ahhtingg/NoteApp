using System;

namespace NoteApp.Models
{
    public class NoteApp   // ← 必须 public，XAML 的 x:DataType 才能识别
    {
        public string Filename { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
