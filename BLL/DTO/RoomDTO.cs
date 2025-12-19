using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTO
{
    public class RoomDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public string TypeName { get; set; }
        public string ComfortLevel { get; set; }
        public string Capacity { get; set; }
        public decimal Cost { get; set; }
        public string Description { get; set; }
        public int IdTypeRoom { get; set; } // Добавлено для связи с типом номера


        // Добавьте эти свойства
        public DateTime? DeleteDate { get; set; }
        public DateTime? CreateDate { get; set; }

        // Свойства для UI
        public bool IsDeleted => DeleteDate != null;
        public string StatusText => IsDeleted ? "Удален" : "Активен";
        public string StatusColor => IsDeleted ? "#E74C3C" : "#27AE60";
        public string ActionButtonText => IsDeleted ? "↩️" : "🗑️";
        public string ActionButtonToolTip => IsDeleted ? "Восстановить" : "Удалить";
    }
}