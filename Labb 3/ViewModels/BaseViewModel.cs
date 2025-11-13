using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QuizApp.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void SetProperty<T>(ref T backing, T value, [CallerMemberName] string? propName = null)
        {
            if (!Equals(backing, value))
            {
                backing = value;
                PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propName));
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propName));
        }
    }
}
