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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KanalievArstan_Practice16_BoardGameStore
{
    /// <summary>
    /// Логика взаимодействия для StatCard.xaml
    /// </summary>
    public partial class StatCard : UserControl
    {
        public StatCard()
        {
            InitializeComponent();
        }

        public void UpdateData(int count, decimal totalSum)
        {
            CountText.Text = count.ToString();
            TotalSumText.Text = $"{totalSum:F2} рублей";
        }
    }
}
