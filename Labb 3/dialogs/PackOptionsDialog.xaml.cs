using QuizApp.Models;
using System.Windows;

namespace QuizApp.Dialogs
{
    public partial class PackOptionsDialog : Window
    {
        private readonly QuestionPack _pack;

        public PackOptionsDialog(QuestionPack pack)
        {
            InitializeComponent();
            _pack = pack;
            NameBox.Text = _pack.Name;
            TimeBox.Text = _pack.TimePerQuestion.ToString();
            DifficultyBox.SelectedIndex = _pack.Difficulty switch
            {
                Difficulty.Easy => 0,
                Difficulty.Medium => 1,
                Difficulty.Hard => 2,
                _ => 1
            };
            Owner = Application.Current.MainWindow;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var name = NameBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Ange namn.", "Validering", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TimeBox.Text, out int time) || time <= 0)
            {
                MessageBox.Show("Ange giltig tid i sekunder.", "Validering", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var diff = Difficulty.Medium;
            switch (DifficultyBox.SelectedIndex)
            {
                case 0: diff = Difficulty.Easy; break;
                case 1: diff = Difficulty.Medium; break;
                case 2: diff = Difficulty.Hard; break;
            }

            _pack.Name = name;
            _pack.TimePerQuestion = time;
            _pack.Difficulty = diff;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
