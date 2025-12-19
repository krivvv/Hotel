using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace BLL.DTO
{
    public class UserDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string FIO { get; set; }
        public string Login { get; set; }
        public string PhoneNumber { get; set; }
        public string RoleName { get; set; }
        public decimal? MoneySpent { get; set; }
        public string Discount { get; set; }
        public string Password { get; set; }


        // Правильное свойство для отображения потраченных денег
        public string MoneySpentDisplay => MoneySpent?.ToString("N0") + " руб." ?? "0 руб.";

        // Альтернативное свойство для случаев, когда MoneySpent может быть null
        public decimal MoneySpentValue => MoneySpent ?? 0;

        // Дополнительные свойства для отображения
        public string ShortFIO => GetShortFIO();
        public string Initials => GetInitials();

        private string GetShortFIO()
        {
            if (string.IsNullOrEmpty(FIO)) return "";
            var parts = FIO.Split(' ');
            if (parts.Length >= 3)
                return $"{parts[0]} {parts[1][0]}.{parts[2][0]}.";
            return FIO;
        }

        private string GetInitials()
        {
            if (string.IsNullOrEmpty(FIO)) return "";
            var parts = FIO.Split(' ');
            if (parts.Length >= 3)
                return $"{parts[1][0]}{parts[2][0]}".ToUpper();
            return FIO.Substring(0, Math.Min(2, FIO.Length)).ToUpper();
        }



        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
