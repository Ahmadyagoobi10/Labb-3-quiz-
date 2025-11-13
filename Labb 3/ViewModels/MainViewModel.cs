using QuizApp.Helpers;
using QuizApp.Models;
using QuizApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace QuizApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly JsonService _jsonService;

        public ObservableCollection<QuestionPack> Packs { get; } = new ObservableCollection<QuestionPack>();

        private QuestionPack? _selectedPack;
        public QuestionPack? SelectedPack
        {
            get => _selectedPack;
            set
            {
                _selectedPack = value;
                OnPropertyChanged(nameof(SelectedPack));
                DeletePackCommand.RaiseCanExecuteChanged();
                NewQuestionCommand.RaiseCanExecuteChanged();
                DeleteQuestionCommand.RaiseCanExecuteChanged();
                StartPlayCommand.RaiseCanExecuteChanged();
            }
        }

        private Question? _selectedQuestion;
        public Question? SelectedQuestion
        {
            get => _selectedQuestion;
            set
            {
                _selectedQuestion = value;
                OnPropertyChanged(nameof(SelectedQuestion));
                DeleteQuestionCommand.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<string> AnswerLog { get; } = new ObservableCollection<string>();

        private bool _isPlaying = false;
        public bool IsPlaying
        {
            get => _isPlaying;
            set { _isPlaying = value; OnPropertyChanged(nameof(IsPlaying)); }
        }

        private Question? _currentQuestion;
        public Question? CurrentQuestion
        {
            get => _currentQuestion;
            set { _currentQuestion = value; OnPropertyChanged(nameof(CurrentQuestion)); }
        }

        public ObservableCollection<string> CurrentOptions { get; set; } = new ObservableCollection<string>();

        private int _timeLeft;
        public int TimeLeft
        {
            get => _timeLeft;
            set { _timeLeft = value; OnPropertyChanged(nameof(TimeLeft)); }
        }

        private string _feedback = string.Empty;
        public string Feedback
        {
            get => _feedback;
            set { _feedback = value; OnPropertyChanged(nameof(Feedback)); }
        }

        
        private string _resultText = string.Empty;
        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(nameof(ResultText)); }
        }

        private Visibility _resultVisibility = Visibility.Collapsed;
        public Visibility ResultVisibility
        {
            get => _resultVisibility;
            set { _resultVisibility = value; OnPropertyChanged(nameof(ResultVisibility)); }
        }

        private DispatcherTimer? _timer;
        private int[] _questionOrder = Array.Empty<int>();
        private int _currentIdx = -1;
        private int _currentCorrectIndexInOptions = 0;
        private int _score = 0;

        public RelayCommand NewPackCommand { get; }
        public RelayCommand CreateNewPackCommand { get; set; }
        public RelayCommand DeletePackCommand { get; }
        public RelayCommand SaveCommand { get; }

        public RelayCommand NewQuestionCommand { get; }
        public RelayCommand DeleteQuestionCommand { get; }

        public RelayCommand StartPlayCommand { get; }
        public RelayCommand StopPlayCommand { get; }
        public RelayCommand AnswerCommand { get; }

        public RelayCommand ToggleFullScreenCommand { get; }

        
        public RelayCommand CloseResultCommand { get; }

        public MainViewModel()
        {
            _jsonService = new JsonService();

            NewPackCommand = new RelayCommand(_ => CreateDefaultPack());
            CreateNewPackCommand = new RelayCommand(_ => CreateDefaultPack());
            DeletePackCommand = new RelayCommand(_ => DeleteSelectedPackDirectly(), _ => SelectedPack != null);

            SaveCommand = new RelayCommand(async _ => await SaveAsync());

            NewQuestionCommand = new RelayCommand(_ => AddEmptyQuestion(), _ => SelectedPack != null);
            DeleteQuestionCommand = new RelayCommand(_ => DeleteSelectedQuestion(), _ => SelectedPack != null && SelectedQuestion != null);

            StartPlayCommand = new RelayCommand(_ => StartPlay(), _ => SelectedPack != null && SelectedPack.Questions.Any());
            StopPlayCommand = new RelayCommand(_ => StopPlay(), _ => IsPlaying);
            AnswerCommand = new RelayCommand(param => Answer(param), _ => IsPlaying);

            ToggleFullScreenCommand = new RelayCommand(param => ToggleFullScreen(param));

            CloseResultCommand = new RelayCommand(_ => CloseResult(), _ => true);

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;

            _ = LoadOrSeedAsync();
        }

        private async Task LoadOrSeedAsync()
        {
            var list = await _jsonService.LoadAllAsync().ConfigureAwait(false);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Packs.Clear();
                foreach (var p in list) Packs.Add(p);
                SelectedPack = Packs.FirstOrDefault();
                SelectedQuestion = SelectedPack?.Questions.FirstOrDefault();
            });
        }

        private async Task SaveAsync()
        {
            try
            {
                await _jsonService.SaveAllAsync(Packs).ConfigureAwait(false);
                Application.Current.Dispatcher.Invoke(() =>
                    MessageBox.Show("Sparat lokalt.", "Sparat", MessageBoxButton.OK, MessageBoxImage.Information));
            }
            catch (Exception ex)
            {
                Application.Current.Dispatcher.Invoke(() =>
                    MessageBox.Show($"Fel vid sparande: {ex.Message}", "Fel", MessageBoxButton.OK, MessageBoxImage.Error));
            }
        }

        private void CreateDefaultPack()
        {
            var p = new QuestionPack { Name = "Nytt paket", TimePerQuestion = 60, Difficulty = Difficulty.Medium };
            p.Questions.Add(new Question { Text = "Ny fråga", Options = new System.Collections.Generic.List<string> { "A", "B", "C", "D" }, CorrectIndex = 0 });
            Packs.Add(p);
            SelectedPack = p;
            SelectedQuestion = p.Questions.FirstOrDefault();
        }

        private void DeleteSelectedPackDirectly()
        {
            if (SelectedPack == null) return;

            Packs.Remove(SelectedPack);
            SelectedPack = Packs.FirstOrDefault();
            SelectedQuestion = SelectedPack?.Questions.FirstOrDefault();
        }

        public void AddEmptyQuestion()
        {
            if (SelectedPack == null) return;
            var q = new Question { Text = "Ny fråga", Options = new System.Collections.Generic.List<string> { "Alt 1", "Alt 2", "Alt 3", "Alt 4" }, CorrectIndex = 0 };
            SelectedPack.Questions.Add(q);
            SelectedQuestion = q;
        }

        private void DeleteSelectedQuestion()
        {
            if (SelectedPack == null || SelectedQuestion == null) return;
            SelectedPack.Questions.Remove(SelectedQuestion);
            SelectedQuestion = SelectedPack.Questions.FirstOrDefault();
        }

        private void StartPlay()
        {
            if (SelectedPack == null || !SelectedPack.Questions.Any()) return;

            var rnd = new Random();
            _questionOrder = Enumerable.Range(0, SelectedPack.Questions.Count).OrderBy(_ => rnd.Next()).ToArray();
            _currentIdx = -1;
            _score = 0;
            Feedback = string.Empty;
            ResultText = string.Empty;
            ResultVisibility = Visibility.Collapsed;
            IsPlaying = true;
            NextQuestion();
        }

        private void StopPlay()
        {
            IsPlaying = false;
            _timer?.Stop();
            CurrentQuestion = null;
            CurrentOptions.Clear();
            Feedback = string.Empty;
        }

        private void NextQuestion()
        {
            _currentIdx++;
            if (SelectedPack == null) return;
            if (_currentIdx >= _questionOrder.Length)
            {
                EndGame();
                return;
            }

            var q = SelectedPack.Questions[_questionOrder[_currentIdx]];
            CurrentQuestion = q;

            var rnd = new Random();
            var idxs = Enumerable.Range(0, q.Options.Count).OrderBy(_ => rnd.Next()).ToArray();
            CurrentOptions.Clear();
            foreach (var i in idxs) CurrentOptions.Add(q.Options[i]);
            _currentCorrectIndexInOptions = Array.IndexOf(idxs, q.CorrectIndex);

            TimeLeft = SelectedPack.TimePerQuestion;
            Feedback = string.Empty;
            _timer?.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (TimeLeft > 0) TimeLeft--;
            else
            {
                _timer?.Stop();
                Feedback = $"Tiden slut! Rätt svar: {CurrentOptions.ElementAtOrDefault(_currentCorrectIndexInOptions) ?? "-"}";
                _ = Task.Delay(2000).ContinueWith(_ => Application.Current.Dispatcher.Invoke(NextQuestion));
            }
        }

        private async void Answer(object? param)
        {
            if (param == null) return;

            var chosen = param.ToString() ?? string.Empty;
            var correct = CurrentOptions.ElementAtOrDefault(_currentCorrectIndexInOptions) ?? string.Empty;

            if (chosen == correct)
            {
                _score++;
                AnswerLog.Add("Rätt");
                Feedback = "Rätt!";
            }
            else
            {
                AnswerLog.Add($"Fel! Rätt svar: {correct}");
                Feedback = $"Fel! Rätt svar: {correct}";
            }

           
            await Task.Delay(2500);

            NextQuestion();
        }


        private void EndGame()
        {
            _timer?.Stop();
            CurrentQuestion = null;
            CurrentOptions.Clear();

            TimeLeft = 0;
            Feedback = string.Empty;

            ResultText = $"Slut! Du fick {_score} av {_questionOrder.Length} rätt.\n\nDetaljer:\n" +
                         string.Join("\n", AnswerLog);
            ResultVisibility = Visibility.Visible;

           
        }

        private void CloseResult()
        {
            
            IsPlaying = false;

            
            ResultVisibility = Visibility.Collapsed;
            ResultText = string.Empty;

           
            CurrentQuestion = null;
            CurrentOptions.Clear();
            Feedback = string.Empty;

            
            _currentIdx = -1;
            _score = 0;
            AnswerLog.Clear();
        }


        private void ToggleFullScreen(object? param)
        {
            if (param is Window w)
            {
                if (w.WindowStyle == WindowStyle.None)
                {
                    w.WindowStyle = WindowStyle.SingleBorderWindow;
                    w.WindowState = WindowState.Normal;
                }
                else
                {
                    w.WindowStyle = WindowStyle.None;
                    w.WindowState = WindowState.Maximized;
                }
            }
        }
    }
}
