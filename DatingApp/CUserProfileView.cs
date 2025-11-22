using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DatingApp
{
    public partial class CUserProfileView : Form
    {
        private User viewedUser; // Пользователь, чей профиль отображается

        public CUserProfileView(User user)
        {
            InitializeComponent();
            viewedUser = user;

            // Настраиваем форму
            SetupForm();
        }

        private void SetupForm()
        {
            // Фото
            if (!string.IsNullOrEmpty(viewedUser.PhotoPath) && System.IO.File.Exists(viewedUser.PhotoPath))
            {
                picProfilePhoto.Image = Image.FromFile(viewedUser.PhotoPath);
                picProfilePhoto.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                picProfilePhoto.Image = null;
            }

            // Основные данные
            txtLogin.Text = viewedUser.Login;
            txtGender.Text = viewedUser.Gender;
            txtCity.Text = viewedUser.City;

            int age = DateTime.Now.Year - viewedUser.BirthDate.Year;
            if (DateTime.Now.DayOfYear < viewedUser.BirthDate.DayOfYear)
                age--;
            txtAge.Text = age.ToString();

            txtMBTI.Text = viewedUser.MBTI;
            txtHobbies.Text = viewedUser.Hobbies != null ? string.Join(", ", viewedUser.Hobbies) : "";
            rtbAboutMe.Text = viewedUser.AboutMe;

            // Все поля только для чтения
            txtLogin.ReadOnly = true;
            txtGender.ReadOnly = true;
            txtCity.ReadOnly = true;
            txtAge.ReadOnly = true;
            txtMBTI.ReadOnly = true;
            txtHobbies.ReadOnly = true;
            rtbAboutMe.ReadOnly = true;
        }

        // Кнопка "Назад"
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрываем форму просмотра
        }

        // Кнопка "Написать"
        private void btnWriteMessage_Click(object sender, EventArgs e)
        {
            // Ищем главное окно, где хранятся все разговоры
            var mainForm = Application.OpenForms.OfType<CMainUserWindow>().FirstOrDefault();
            if (mainForm != null)
            {
                // Добавляем разговор
                mainForm.AddConversation(viewedUser);

                // Находим существующий или новый разговор
                var conversation = mainForm
                    .GetConversations()
                    .FirstOrDefault(c => c.WithUser.Login == viewedUser.Login);

                if (conversation != null)
                {
                    // Открываем окно чата
                    CChatWindow chat = new CChatWindow(conversation);
                    chat.ShowDialog();
                }
            }
        }
    }
}