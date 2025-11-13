using QuizApp.Models;
using QuizApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace QuizApp.Views
{
    public partial class ConfigurationView : UserControl
    {
        public ConfigurationView()
        {
            InitializeComponent();
        }

        private void OpenPackOptions_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedPack != null)
            {
                var dlg = new Dialogs.PackOptionsDialog(vm.SelectedPack);
                dlg.Owner = Application.Current.MainWindow;
                var result = dlg.ShowDialog();
                if (result == true)
                {
                    
                }
            }
        }

        private void PrevQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedPack != null)
            {
                var list = vm.SelectedPack.Questions;
                if (vm.SelectedQuestion == null && list.Count > 0)
                {
                    vm.SelectedQuestion = list[0];
                    return;
                }

                var idx = list.IndexOf(vm.SelectedQuestion);
                if (idx > 0) vm.SelectedQuestion = list[idx - 1];
            }
        }

        private void NextQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedPack != null)
            {
                var list = vm.SelectedPack.Questions;
                if (vm.SelectedQuestion == null && list.Count > 0)
                {
                    vm.SelectedQuestion = list[0];
                    return;
                }

                var idx = list.IndexOf(vm.SelectedQuestion);
                if (idx < list.Count - 1) vm.SelectedQuestion = list[idx + 1];
            }
        }

        private void OpenPlayer_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.StartPlayCommand.Execute(null);
            }
        }
    }
}
