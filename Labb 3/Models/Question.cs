using System;
using System.Collections.Generic;

namespace QuizApp.Models
{
    public class Question
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Text { get; set; } = string.Empty;
        
        public List<string> Options { get; set; } = new List<string> { "", "", "", "" };
        
        public int CorrectIndex { get; set; } = 0;
    }
}
