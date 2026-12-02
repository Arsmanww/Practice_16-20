using KanalievArstan_Practice16_BoardGameStore.Models;
using KanalievArstan_Practice16_BoardGameStore.Service;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KanalievArstan_Practice16_BoardGameStore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string filePath = "games.json";

        private List<Game> _allGames = new(); // бд всех загруженных объектов

        private ObservableCollection<Game> _displayedGames = new(); // список отображаемых объектов (для фильтрации)

        public MainWindow()
        {
            InitializeComponent();

            MainDataGrid.ItemsSource = _displayedGames; // привязываем таблицу к списку
            TestSerialization();
            LoadData();
        }

        private void TestSerialization()
        {
            List<Game> games = new()
            {
                new Game {
                    Title = "Шахматы",
                    Genre = GameGenre.Strategy,
                    MinAge = 6,
                    Price = 2500,
                    IsHit = true
                },


                new Game {
                    Title = "Alias",
                    Genre = GameGenre.Party,
                    MinAge = 10,
                    Price = 900,
                    IsHit = true
                },


                new Game { 
                    Title = "Каркассон",
                    Genre = GameGenre.Family,
                    MinAge = 7, 
                    Price = 2490, 
                    IsHit = true
                },


                new Game {
                    Title = "UNO",
                    Genre = GameGenre.Card,
                    MinAge = 7,
                    Price = 3700,
                    IsHit = true
                },


                new Game { 
                    Title = "Мафия", 
                    Genre = GameGenre.Detective, 
                    MinAge = 14, 
                    Price = 500, 
                    IsHit = true 
                },
            };

            DataManager.SaveData(games, filePath);

            var loadData = DataManager.LoadData<Game>(filePath);

            MessageBox.Show($"количество загруженных объектов из файла {loadData.Count()}");
        }

        private void LoadData()
        {
            _allGames = DataManager.LoadData<Game>(filePath).ToList();
            UpdateDisplayedGames(_allGames);

            UpdateState();
        }

        /// <summary>
        /// обновление отобаражаемого списка
        /// </summary>
        /// <param name="data"></param>
        private void UpdateDisplayedGames(IEnumerable<Game> data)
        {
            _displayedGames.Clear();
            foreach (Game game in data)
                _displayedGames.Add(game);
        }

        /// <summary>
        /// пользователь что-то ввел или удалил в поиске
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                UpdateDisplayedGames(_allGames);
                return;
            }

            var filterResult = _allGames.Where(game => 
                                                    game.Title.ToLower().Contains(searchText) ||
                                                    game.Genre.ToString().ToLower().Contains(searchText));

            UpdateDisplayedGames(filterResult);

            UpdateState();
        }

        /// <summary>
        /// обработчик нажатия клавиши когда фокус на таблице      
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainDataGrid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete && MainDataGrid.SelectedItem is Game selectedGame)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить запись «{selectedGame.Title}»?","Удаление",
                    MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    _allGames.Remove(selectedGame);
                    _displayedGames.Remove(selectedGame);

                    DataManager.SaveData(_allGames, filePath); // сохраняем новый список в JSON
                }
            }
        }


        /// <summary>
        /// кнопка Добавить   
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditorWindow();
            editWindow.Owner = this;

            // если пользователь нажал "Сохранить" (DialogResult == true)
            if (editWindow.ShowDialog() == true)
            {
                _allGames.Add(editWindow.CurrentGame);
                _displayedGames.Add(editWindow.CurrentGame);
                DataManager.SaveData(_allGames, filePath);   // сохраняем в JSON

                UpdateState();
            }

        }

        /// <summary>
        /// кпопка Изменить         
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainDataGrid.SelectedItem is Game selectedGame)
            {
                var editWindow = new EditorWindow(selectedGame);
                editWindow.Owner = this;

                if (editWindow.ShowDialog() == true)
                {
                    // Объект selectedGame обновился по ссылке, таблица сама перерисуется
                    DataManager.SaveData(_allGames, filePath); // сохраняем изменения в JSON
                }
                UpdateState();
            }
            else MessageBox.Show("Выберите игру в таблице для редактирования!");
        }


        /// <summary>
        /// кнопка Удалить       
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainDataGrid.SelectedItem is Game selectedGame)
            {
                MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить {selectedGame.Title}", "Удаление", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _allGames.Remove(selectedGame);
                    _displayedGames.Remove(selectedGame);
                    DataManager.SaveData(_allGames, filePath);
                }
                UpdateState();
            }
            else MessageBox.Show("Выберите игру в таблице для удаления!");
        }


        /// <summary>
        /// кнопка Сформировать отчет        
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            var reportWindow = new ReportWindow(_allGames);
            reportWindow.Owner = this;
            reportWindow.ShowDialog();

            UpdateState();
        }

        
        private void MainDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MainDataGrid.SelectedItem != null)
            {
                EditButton_Click(sender, e);
            }
        }

        /// <summary>
        /// обновление состояния юзерконтрола     
        /// </summary>
        private void UpdateState()
        {
            int totalCount = _displayedGames.Count();
            decimal totalSum = _displayedGames.Sum(g => g.Price);

            MainStatCard.UpdateData(totalCount, totalSum);
        }
    }
}