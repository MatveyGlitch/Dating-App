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
    public partial class CRegisterDialog : Form
    {
        public CRegisterDialog()
        {
            InitializeComponent();

            // Настраиваем ComboBox для выбора пола
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Мужской");
            cmbGender.Items.Add("Женский");
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            // Проверка всех полей
            if (string.IsNullOrWhiteSpace(txtNewLogin.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtCity.Text) ||
                cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка длины логина и пароля
            if (txtNewLogin.Text.Length > 20)
            {
                MessageBox.Show("Логин не должен быть длиннее 20 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNewPassword.Text.Length < 5)
            {
                MessageBox.Show("Пароль должен содержать не менее 5 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка совпадения паролей
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка уникальности логина
            if (UserStore.GetAllUsers().Any(u => u.Login == txtNewLogin.Text.Trim()))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаём нового пользователя
            User newUser = new User
            {
                Login = txtNewLogin.Text.Trim(),
                Password = txtNewPassword.Text,
                Email = txtEmail.Text.Trim(),
                City = txtCity.Text.Trim(),
                Gender = cmbGender.SelectedItem.ToString(),
                BirthDate = dtpBirthDate.Value,
                MBTI = "",
                Hobbies = new string[] { },
                AboutMe = ""
            };

            // Сохраняем пользователя в списке
            UserStore.AddUser(newUser);

            MessageBox.Show($"Пользователь {newUser.Login} успешно зарегистрирован!\n" +
                            $"Ваш знак зодиака: {newUser.ZodiacSign}",
                            "Регистрация завершена",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            // Закрываем форму регистрации
            this.Close();
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close(); // возвращаемся к авторизации
        }

        private void lblNewLogin_Click(object sender, EventArgs e)
        {
            // удалить
        }

        private void lblNewPassword_Click(object sender, EventArgs e)
        {
            // удалить
        }
    }
}