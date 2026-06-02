using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Form_filler.Models
{
    public class Person
    {
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public char Gender { get; set; }
        public DateTime? DateOfBirth { get; set; } // Знак питання означає, що дата може бути порожньою (NULL)
        public string Position { get; set; }
        public string Organization { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // Додаткова властивість, якої немає в БД, але вона потрібна для зручного відображення у ComboBox
        public string FullName
        {
            get
            {
                // Якщо по батькові немає, просто склеюємо прізвище та ім'я
                return string.IsNullOrWhiteSpace(Patronymic)
                    ? $"{LastName} {FirstName}"
                    : $"{LastName} {FirstName} {Patronymic}";
            }
        }
    }
}
