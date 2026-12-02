using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using KanalievArstan_Practice16_BoardGameStore.Models;


namespace KanalievArstan_Practice16_BoardGameStore
{
    /// <summary>
    /// Логика взаимодействия для EditorWindow.xaml
    /// </summary>
    public partial class EditorWindow : Window
    {
        public Game CurrentGame { get; set; }  // открытое свойство для передачи объекта в MainWindow

        /// <summary>
        /// Конструктор для добавления игры
        /// </summary>
        public EditorWindow()
        {
            InitializeComponent();

            this.Title = "Добавление игры";
            GenreComboBox.ItemsSource = Enum.GetValues(typeof(GameGenre));

            CurrentGame = new Game();
            GenreComboBox.SelectedItem = CurrentGame.Genre;
        }

        /// <summary>
        /// Конструктор для редактирования игры  
        /// </summary>
        /// <param name="game"></param>
        public EditorWindow(Game game)
        {
            InitializeComponent();

            this.Title = "Редактировние игр";
            GenreComboBox.ItemsSource = Enum.GetValues(typeof(GameGenre));

            CurrentGame = game;

            TitleTextBox.Text = CurrentGame.Title;
            GenreComboBox.SelectedItem = CurrentGame.Genre;
            MinAgeTextBox.Text = CurrentGame.MinAge.ToString();
            PriceTextBox.Text = CurrentGame.Price.ToString();
            IsHitCheckBox.IsChecked = CurrentGame.IsHit;
        }

        /// <summary>
        /// кнопка Сохранить          
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // сброс выделений ошибок перед проверкой
            TitleTextBox.ClearValue(Border.BorderBrushProperty);
            MinAgeTextBox.ClearValue(Border.BorderBrushProperty);
            PriceTextBox.ClearValue(Border.BorderBrushProperty);

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                TitleTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(MinAgeTextBox.Text))
            {
                MinAgeTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                PriceTextBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (!isValid)
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                CurrentGame.Title = TitleTextBox.Text.Trim();
                CurrentGame.Genre = (GameGenre)GenreComboBox.SelectedItem;
                CurrentGame.MinAge = int.Parse(MinAgeTextBox.Text);
                CurrentGame.Price = decimal.Parse(PriceTextBox.Text);
                CurrentGame.IsHit = IsHitCheckBox.IsChecked ?? false;

                DialogResult = true; // результат успешный
                Close(); // закрытие окна
            }

            catch (FormatException)
            {
                if (!int.TryParse(MinAgeTextBox.Text, out int minAge))
                    MinAgeTextBox.BorderBrush = Brushes.Red;

                if (!decimal.TryParse(PriceTextBox.Text, out decimal Price))
                    PriceTextBox.BorderBrush = Brushes.Red;

                MessageBox.Show("Поля минимального возраста и цены должны содержать целые числа", "Ошибка формата", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            catch (ArgumentException ex)
            {
                // Ловим исключение из сеттеров
                if (CurrentGame.Title != TitleTextBox.Text.Trim())
                    TitleTextBox.BorderBrush = Brushes.Red;

                if (int.TryParse(MinAgeTextBox.Text, out int age) && age < 0)
                    MinAgeTextBox.BorderBrush = Brushes.Red;

                if (decimal.TryParse(PriceTextBox.Text, out decimal price) && price < 0)
                    PriceTextBox.BorderBrush = Brushes.Red;

                MessageBox.Show(ex.Message, "Логическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Произошла неизвестная ошибка: {ex.Message}",
                                "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// кнопка Отмена    
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
