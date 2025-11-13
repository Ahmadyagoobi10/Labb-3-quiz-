using QuizApp.Models;
using System.Windows;

namespace QuizApp.Dialogs
{
    public partial class CreateNewPackDialog : Window
    {
        public QuestionPack? ResultPack { get; private set; }

        public CreateNewPackDialog()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            var name = NameBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Ange ett namn för paketet.", "Validering", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TimeBox.Text, out int time) || time <= 0)
            {
                MessageBox.Show("Ange giltig tid per fråga i sekunder.", "Validering", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var diff = Difficulty.Medium;
            switch (DifficultyBox.SelectedIndex)
            {
                case 0: diff = Difficulty.Easy; break;
                case 1: diff = Difficulty.Medium; break;
                case 2: diff = Difficulty.Hard; break;
            }

            var p = new QuestionPack { Name = name, Difficulty = diff, TimePerQuestion = time };
            ResultPack = p;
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
