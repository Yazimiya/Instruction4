using System;

namespace Instruction4
{
    public class ReviewData
    {
        public ReviewData(string title, string text, string rating)
        {
            Title = title;
            Text = text;
            Rating = rating;
        }

        public string Title { get; set; }
        public string Text { get; set; }
        public string Rating { get; set; } // Передавайте как строку: "3", "5" и т.д.
    }
}