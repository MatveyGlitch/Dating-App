using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp
{
    internal static class UserStore
    {
        // Приватный глобальный список пользователей
        private static List<User> users = new List<User>()
        {            
    new User // 1
    {
        Login = "Анна", Gender = "Женский", City = "Москва", MBTI = "INFJ",
        BirthDate = new DateTime(1999, 3, 12),
        Hobbies = new string[] { "Чтение", "Путешествия" },
        PhotoPath = "Photos/anna.jpg",
        AboutMe = "Люблю читать и путешествовать."
    },
    new User // 2
    {
        Login = "Иван", Gender = "Мужской", City = "Санкт-Петербург", MBTI = "ENTP",
        BirthDate = new DateTime(1995, 11, 4),
        Hobbies = new string[] { "Фильмы", "Музыка" },
        PhotoPath = "Photos/ivan.jpg",
        AboutMe = "Смотрю фильмы и очень люблю музыку."
    },
    new User // 3
    {
        Login = "Мария", Gender = "Женский", City = "Казань", MBTI = "ISFP",
        BirthDate = new DateTime(2001, 6, 21),
        Hobbies = new string[] { "Рисование", "Игры" },
        PhotoPath = "Photos/maria.jpg",
        AboutMe = "Люблю игры и рисую."
    },
    new User // 4
    {
        Login = "Алексей", Gender = "Мужской", City = "Новосибирск", MBTI = "INTJ",
        BirthDate = new DateTime(1998, 1, 8),
        Hobbies = new string[] { "Спорт", "Путешествия" },
        PhotoPath = "Photos/aleksey.jpg",
        AboutMe = "Занимаюсь спортом и люблю путешествовать."
    },
    new User // 5
    {
        Login = "София", Gender = "Женский", City = "Екатеринбург", MBTI = "ENFP",
        BirthDate = new DateTime(2000, 9, 17),
        Hobbies = new string[] { "Кулинария", "Музыка" },
        PhotoPath = "Photos/sofia.jpg",
        AboutMe = "Обожаю готовить и слушать музыку."
    },
    new User // 6
    {
        Login = "Hiroshi", Gender = "Мужской", City = "Токио", MBTI = "ISTJ",
        BirthDate = new DateTime(1994, 5, 3),
        Hobbies = new string[] { "Игры", "Музыка" },
        PhotoPath = "Photos/hiroshi.jpg",
        AboutMe = "Люблю видеоигры и рок-музыку."
    },
    new User // 7
    {
        Login = "Sakura", Gender = "Женский", City = "Киото", MBTI = "INFP",
        BirthDate = new DateTime(2002, 8, 12),
        Hobbies = new string[] { "Чтение", "Рисование" },
        PhotoPath = "Photos/sakura.jpg",
        AboutMe = "Обожаю рисовать и читать романы."
    },
    new User // 8
    {
        Login = "Jean", Gender = "Мужской", City = "Париж", MBTI = "ENTJ",
        BirthDate = new DateTime(1996, 2, 19),
        Hobbies = new string[] { "Путешествия", "Кулинария" },
        PhotoPath = "Photos/jean.jpg",
        AboutMe = "Люблю путешествовать и готовить."
    },
    new User // 9
    {
        Login = "Camille", Gender = "Женский", City = "Лион", MBTI = "ENFJ",
        BirthDate = new DateTime(2000, 12, 5),
        Hobbies = new string[] { "Музыка", "Фильмы" },
        PhotoPath = "Photos/camille.jpg",
        AboutMe = "Музыка — моя страсть, люблю кино."
    },
    new User // 10
    {
        Login = "Min-Ji", Gender = "Женский", City = "Сеул", MBTI = "ISFJ",
        BirthDate = new DateTime(1999, 4, 25),
        Hobbies = new string[] { "Чтение", "Кулинария" },
        PhotoPath = "Photos/minji.jpg",
        AboutMe = "Обожаю готовить и читать книги."
    },
    new User // 11
    {
        Login = "Lucas", Gender = "Мужской", City = "Ницца", MBTI = "ISTP",
        BirthDate = new DateTime(1997, 7, 14),
        Hobbies = new string[] { "Спорт", "Игры" },
        PhotoPath = "Photos/lucas.jpg",
        AboutMe = "Активный и люблю видеоигры."
    },
    new User // 12
    {
        Login = "Yuna", Gender = "Женский", City = "Пусан", MBTI = "INFJ",
        BirthDate = new DateTime(2001, 10, 30),
        Hobbies = new string[] { "Рисование", "Музыка" },
        PhotoPath = "Photos/yuna.jpg",
        AboutMe = "Музыка и рисование — моя страсть."
    },
    new User // 13
    {
        Login = "Elise", Gender = "Женский", City = "Марсель", MBTI = "INFP",
        BirthDate = new DateTime(1998, 6, 18),
        Hobbies = new string[] { "Кулинария", "Чтение" },
        PhotoPath = "Photos/elise.jpg",
        AboutMe = "Люблю готовить и читать книги."
    },
    new User // 14
    {
        Login = "Takeshi", Gender = "Мужской", City = "Осака", MBTI = "ENTP",
        BirthDate = new DateTime(1995, 9, 9),
        Hobbies = new string[] { "Спорт", "Музыка" },
        PhotoPath = "Photos/takeshi.jpg",
        AboutMe = "Люблю спорт и слушать музыку."
    },
    new User // 15
    {
        Login = "Mei", Gender = "Женский", City = "Шанхай", MBTI = "ESFP",
        BirthDate = new DateTime(2000, 11, 22),
        Hobbies = new string[] { "Фильмы", "Путешествия" },
        PhotoPath = "Photos/mei.jpg",
        AboutMe = "Люблю путешествовать и смотреть фильмы."
    },
    new User // 16
    {
        Login = "Olivia", Gender = "Женский", City = "Лондон", MBTI = "ENFP",
        BirthDate = new DateTime(1999, 1, 7),
        Hobbies = new string[] { "Музыка", "Чтение" },
        PhotoPath = "Photos/olivia.jpg",
        AboutMe = "Музыка и книги — моё вдохновение."
    },
    new User // 17
    {
        Login = "Hana", Gender = "Женский", City = "Токио", MBTI = "ISFP",
        BirthDate = new DateTime(2002, 3, 16),
        Hobbies = new string[] { "Рисование", "Игры" },
        PhotoPath = "Photos/hana.jpg",
        AboutMe = "Люблю рисовать и играть."
    },
    new User // 18
    {
        Login = "Жерар Жибер", Gender = "Мужской", City = "Марсель", MBTI = "ESTJ",
        BirthDate = new DateTime(1970, 3, 3),
        Hobbies = new string[] { "Погони", "Решение преступлений" },
        PhotoPath = "Photos/gerard.jpg",
        AboutMe = "«Скорость — это моя жизнь!» Люблю порядок и погони на улицах Марселя."
    },
    new User // 19
    {
        Login = "Chloe", Gender = "Женский", City = "Париж", MBTI = "ENFJ",
        BirthDate = new DateTime(2001, 8, 2),
        Hobbies = new string[] { "Чтение", "Музыка" },
        PhotoPath = "Photos/chloe.jpg",
        AboutMe = "Люблю читать и слушать музыку."
    },
    new User //20
    { Login = "Рю", Gender = "Мужской", City = "Осака", MBTI = "ISTP",
        BirthDate = new DateTime(1997, 7, 17), Hobbies = new string[] { "Игры", "Спорт" },
        PhotoPath = "Photos/ryu.jpg",
        AboutMe = "Японец, игры и спорт."
    },
        };

        // Возвращает копию списка всех пользователей
        public static List<User> GetAllUsers()
        {
            return users.ToList();
        }

        // Поиск пользователя по логину
        public static User GetUserByLogin(string login)
        {
            return users.FirstOrDefault(u => u.Login == login);
        }

        // Добавляет пользователя, проверяя на дубликаты
        public static bool AddUser(User user)
        {
            if (user == null || users.Any(u => u.Login == user.Login))
                return false;

            users.Add(user);
            return true;
        }

        // Удаляет пользователя
        public static bool DeleteUser(User user)
        {
            if (user == null) return false;
            return users.Remove(user);
        }

        // Обновление данных пользователя
        public static bool UpdateUser(User updatedUser)
        {
            if (updatedUser == null) return false;

            var existing = users.FirstOrDefault(u => u.Login == updatedUser.Login);
            if (existing == null) return false;

            existing.Password = updatedUser.Password;
            existing.Email = updatedUser.Email;
            existing.City = updatedUser.City;
            existing.Gender = updatedUser.Gender;
            existing.BirthDate = updatedUser.BirthDate;
            existing.MBTI = updatedUser.MBTI;
            existing.Hobbies = updatedUser.Hobbies;
            existing.AboutMe = updatedUser.AboutMe;
            existing.PhotoPath = updatedUser.PhotoPath;

            return true;
        }
    }
}