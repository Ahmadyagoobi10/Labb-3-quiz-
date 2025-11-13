using System;
using System.Collections.ObjectModel;

namespace QuizApp.Models
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    public class QuestionPack
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "New Pack";
        public Difficulty Difficulty { get; set; } = Difficulty.Medium;
        public int TimePerQuestion { get; set; } = 30;
        public ObservableCollection<Question> Questions { get; set; } = new ObservableCollection<Question>();
    }

}
