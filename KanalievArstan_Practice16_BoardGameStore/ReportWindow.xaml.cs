using KanalievArstan_Practice16_BoardGameStore.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KanalievArstan_Practice16_BoardGameStore
{
    /// <summary>
    /// Логика взаимодействия для ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        public ReportWindow(List<Game> items)
        {
            InitializeComponent();
            GenerateReport(items);
        }

        private void GenerateReport(List<Game> items)
        {
            DateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            if (items == null || items.Count == 0)
            {
                ReportTextBlock.Text = "Нет данных для формирования отчета";
                return;
            }

            int total = items.Count();
            int hits = items.Count(g => g.IsHit);
            double hitsShare = (double)hits / total * 100;
            decimal totalPrice = items.Sum(g => g.Price);
            decimal avgPrice = items.Average(g => g.Price);
            double avgAge = items.Average(g => g.MinAge);

            ReportTextBlock.Text = $"Всего игр в ассортименте - {total}\n" +
                $"Хитов продаж - {hits} ({hitsShare:F1}%)\n\n" +
                $"Суммарная стоимость - {totalPrice:F2} руб.\n" +
                $"Средняя цена - {avgPrice:F2} руб.\n" +
                $"Средний минимальный возраст - {avgAge:F1}+";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt",
                FileName = "Report.txt"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, $"{ReportTextBlock.Text}\n\n" +
                    $"Сформировано: {DateTextBlock.Text}");
                MessageBox.Show("Отчет сохранен!");
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
