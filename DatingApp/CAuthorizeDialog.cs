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
    public partial class CAuthorizeDialog : Form
    {
        public CAuthorizeDialog()
        {
            InitializeComponent();

            // Настраиваем ComboBox выбора типа пользователя
            cmbUserType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserType.Items.Clear();
            cmbUserType.Items.Add("Пользователь");
            cmbUserType.Items.Add("Администратор");
            cmbUserType.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            string userType = cmbUserType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(userType))
            {
                lblError.Text = "Введите логин, пароль и выберите тип пользователя!";
                return;
            }

            if (userType == "Администратор")
            {
                if (login == "admin" && password == "admin")
                {
                    lblError.Text = "";
                    MessageBox.Show("Вход выполнен как администратор.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Открываем окно администратора
                    CAdminWindow adminWindow = new CAdminWindow();
                    adminWindow.Show();
                    this.Hide();
                }
                else
                {
                    lblError.Text = "Неверный логин или пароль администратора!";
                }
            }
            else
            {
                var foundUser = UserStore.GetAllUsers().FirstOrDefault(u => u.Login == login && u.Password == password);
                if (foundUser != null)
                {
                    lblError.Text = "";
                    MessageBox.Show($"Добро пожаловать, {login}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Открываем главное окно пользователя
                    CMainUserWindow mainWindow = new CMainUserWindow(foundUser);
                    mainWindow.Show();
                    this.Hide();
                }
                else
                {
                    lblError.Text = "Такой пользователь не найден. Зарегистрируйтесь!";
                }
            }
        }

        private void btnRegisterMode_Click(object sender, EventArgs e)
        {
            // Переход к форме регистрации только для пользователей
            if (cmbUserType.SelectedItem?.ToString() == "Пользователь")
            {
                CRegisterDialog registerForm = new CRegisterDialog();
                registerForm.ShowDialog();
            }
            else
            {
                lblError.Text = "Администратор не нуждается в регистрации!";
            }
        }
    }
}