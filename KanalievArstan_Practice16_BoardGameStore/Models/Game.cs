using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace KanalievArstan_Practice16_BoardGameStore.Models
{
    public class Game: INotifyPropertyChanged
    {
        private string _title;
        private GameGenre _genre;
        private int _minAge;
        private decimal _price;
        private bool _isHit;

        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3 || value.Length > 50)
                {
                    throw new ArgumentException("Название игры должно содержать от 3 до 50 символов!");
                }
                _title = value;
                OnPropertyChanged();
            }
        }

        public GameGenre Genre
        {
            get => _genre;
            set
            {
                _genre = value;
                OnPropertyChanged();
            }
        }

        public int MinAge
        {
            get => _minAge;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Минимальный возраст не может быть отрицательным!");
                }
                _minAge = value;
                OnPropertyChanged();
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Цена не может быть отрицательной!");
                }
                _price = value;
                OnPropertyChanged();
            }
        }

        public bool IsHit
        {
            get => _isHit;
            set
            {
                _isHit = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
