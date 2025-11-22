using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string City { get; set; }
        public string MBTI { get; set; }
        public string[] Hobbies { get; set; }
        public string AboutMe { get; set; }

        // Новое свойство для фото профиля
        public string PhotoPath { get; set; }

        public string ZodiacSign
        {
            get { return GetZodiacSign(BirthDate); }
        }

        private string GetZodiacSign(DateTime date)
        {
            int day = date.Day;
            int month = date.Month;
            string sign = "Неизвестно";

            switch (month)
            {
                case 1:
                    sign = (day < 20) ? "Козерог" : "Водолей";
                    break;
                case 2:
                    sign = (day < 19) ? "Водолей" : "Рыбы";
                    break;
                case 3:
                    sign = (day < 21) ? "Рыбы" : "Овен";
                    break;
                case 4:
                    sign = (day < 20) ? "Овен" : "Телец";
                    break;
                case 5:
                    sign = (day < 21) ? "Телец" : "Близнецы";
                    break;
                case 6:
                    sign = (day < 22) ? "Близнецы" : "Рак";
                    break;
                case 7:
                    sign = (day < 23) ? "Рак" : "Лев";
                    break;
                case 8:
                    sign = (day < 23) ? "Лев" : "Дева";
                    break;
                case 9:
                    sign = (day < 23) ? "Дева" : "Весы";
                    break;
                case 10:
                    sign = (day < 23) ? "Весы" : "Скорпион";
                    break;
                case 11:
                    sign = (day < 22) ? "Скорпион" : "Стрелец";
                    break;
                case 12:
                    sign = (day < 22) ? "Стрелец" : "Козерог";
                    break;
            }

            return sign;
        }
    }
}