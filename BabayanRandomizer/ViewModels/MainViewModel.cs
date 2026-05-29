using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BabayanRandomizer.Commands;
using BabayanRandomizer.Interfejsy;
using BabayanRandomizer.Modeli;
using BabayanRandomizer.Servisy;

namespace BabayanRandomizer.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly SelectionHistory _history;
        private readonly IRandomSelection _service;
        private readonly IOptionList<Option> _list;

        private string _inputText = string.Empty;
        public string InputText
        {
            get => _inputText;
            set => SetField(ref _inputText, value);
        }

        private string _resultText = "Результат: —";
        public string ResultText
        {
            get => _resultText;
            set => SetField(ref _resultText, value);
        }

        private int _selectedOptionIndex = -1;
        public int SelectedOptionIndex
        {
            get => _selectedOptionIndex;
            set => SetField(ref _selectedOptionIndex, value);
        }

        public ObservableCollection<string> Options { get; } = new();
        public ObservableCollection<string> History { get; } = new();

        public ICommand AddOptionCommand { get; }
        public ICommand RemoveOptionCommand { get; }
        public ICommand PickRandomCommand { get; }
        public ICommand ClearAllCommand { get; }
        public ICommand SaveOptionsCommand { get; }
        public ICommand LoadOptionsCommand { get; }

        public MainViewModel()
        {
            _history = new SelectionHistory();
            var strategy = new PureRandomStrategy();
            _service = new RandomizerService(_history, strategy);
            _list = new OptionList("Что поесть сегодня?");

            _list.OnOptionsChanged += RefreshOptions;
            _history.OnHistoryChanged += RefreshHistory;

            AddOptionCommand = new RelayCommand(AddOption);
            RemoveOptionCommand = new RelayCommand(RemoveOption);
            PickRandomCommand = new AsyncRelayCommand(PickRandom);
            ClearAllCommand = new RelayCommand(ClearAll);
            SaveOptionsCommand = new AsyncRelayCommand(SaveOptions);
            LoadOptionsCommand = new AsyncRelayCommand(LoadOptions);

            // Начальные данные
            _list.Add(new Option("Пицца"));
            _list.Add(new Option("Суши"));
            _list.Add(new Option("Бургер"));
            _list.Add(new Option("Шаурма"));
            _list.Add(new Option("Паста"));
        }

        private void RefreshOptions()
        {
            Options.Clear();
            foreach (var item in _list.GetAll().Select(o => o.Text))
            {
                Options.Add(item);
            }
        }

        private void RefreshHistory()
        {
            History.Clear();
            foreach (var item in _history.GetAll().Select(r => r.Message))
            {
                History.Add(item);
            }
        }

        private void AddOption()
        {
            var text = InputText?.Trim() ?? string.Empty;
            var command = new AddOptionCommand(_list, text);
            command.Execute();
            InputText = string.Empty;
        }

        private void RemoveOption()
        {
            int index = SelectedOptionIndex;
            var command = new RemoveOptionCommand(_list, index);
            command.Execute();
        }

        private async System.Threading.Tasks.Task PickRandom()
        {
            ResultText = "Выбираем случайный вариант... 🤔";
            
            // Простейшая симуляция асинхронного процесса (например, обращение к БД или сети)
            await System.Threading.Tasks.Task.Delay(1000);

            var command = new PickRandomCommand(_service, _list, result =>
            {
                ResultText = $"Результат: {result.Message} 🎉";
            });
            command.Execute();
        }

        private void ClearAll()
        {
            var command = new ClearOptionsCommand(_list);
            command.Execute();
            ResultText = "Результат: —";
        }

        private async System.Threading.Tasks.Task SaveOptions()
        {
            ResultText = "Сохранение вариантов... 💾";
            try
            {
                var lines = _list.GetAll().Select(o => o.Text).ToArray();
                await System.IO.File.WriteAllLinesAsync("options.txt", lines);
                ResultText = "Варианты успешно сохранены в options.txt! 💾";
            }
            catch (System.Exception ex)
            {
                ResultText = $"Ошибка сохранения: {ex.Message} ❌";
            }
        }

        private async System.Threading.Tasks.Task LoadOptions()
        {
            ResultText = "Загрузка вариантов... 📂";
            try
            {
                if (System.IO.File.Exists("options.txt"))
                {
                    var lines = await System.IO.File.ReadAllLinesAsync("options.txt");
                    _list.ClearAll();
                    foreach (var line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            _list.Add(new Option(line.Trim()));
                        }
                    }
                    ResultText = "Варианты успешно загружены из options.txt! 📂";
                }
                else
                {
                    ResultText = "Файл options.txt не найден! ❌";
                }
            }
            catch (System.Exception ex)
            {
                ResultText = $"Ошибка загрузки: {ex.Message} ❌";
            }
        }
    }
}
