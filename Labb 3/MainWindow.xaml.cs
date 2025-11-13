using QuizApp.Dialogs;
using QuizApp.ViewModels;
using System.Windows;

namespace QuizApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

           
            if (DataContext is MainViewModel vm)
            {
                vm.CreateNewPackCommand = new Helpers.RelayCommand(_ =>
                {
                    var dlg = new CreateNewPackDialog();
                    dlg.Owner = this;
                    if (dlg.ShowDialog() == true && dlg.ResultPack != null)
                    {
                        vm.Packs.Add(dlg.ResultPack);
                        vm.SelectedPack = dlg.ResultPack;
                    }
                });
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void ShowConfiguration_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                
                vm.StopPlayCommand.Execute(null);
            }
        }

        private void OpenPackOptions_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedPack != null)
            {
                var dlg = new PackOptionsDialog(vm.SelectedPack) { Owner = this };
                dlg.ShowDialog();
            }
        }
    }
}
