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
    public partial class CAdminWindow : Form
    {
        public CAdminWindow()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Настройка DataGridView
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvUsers.Columns.Count == 0)
            {
                dgvUsers.Columns.Add("Login", "Логин");
                dgvUsers.Columns.Add("Gender", "Пол");
                dgvUsers.Columns.Add("City", "Город");
                dgvUsers.Columns.Add("MBTI", "MBTI");
                dgvUsers.Columns.Add("Age", "Возраст");
            }

            // Статистика — только для чтения
            txtTotalUsers.ReadOnly = true;
            txtMaleUsers.ReadOnly = true;
            txtFemaleUsers.ReadOnly = true;
            txtTotalUsers.TabStop = false;
            txtMaleUsers.TabStop = false;
            txtFemaleUsers.TabStop = false;

            // Кнопки по умолчанию заблокированы
            btnViewProfile.Enabled = false;
            btnDeleteUser.Enabled = false;

            // Подписки на события
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            btnViewProfile.Click += BtnViewProfile_Click;
            btnDeleteUser.Click += BtnDeleteUser_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnLogout.Click += BtnLogout_Click;

            // Загружаем пользователей
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgvUsers.Rows.Clear();
            var users = UserStore.GetAllUsers();

            foreach (var u in users)
            {
                int age = DateTime.Now.Year - u.BirthDate.Year;
                if (DateTime.Now.DayOfYear < u.BirthDate.DayOfYear) age--;

                dgvUsers.Rows.Add(u.Login, u.Gender, u.City, u.MBTI, age);
            }

            // Обновляем статистику
            txtTotalUsers.Text = users.Count.ToString();
            txtMaleUsers.Text = users.Count(x => x.Gender == "Мужской").ToString();
            txtFemaleUsers.Text = users.Count(x => x.Gender == "Женский").ToString();
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvUsers.SelectedRows.Count > 0;
            btnViewProfile.Enabled = hasSelection;
            btnDeleteUser.Enabled = hasSelection;
        }

        private void BtnViewProfile_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            string login = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();
            var user = UserStore.GetUserByLogin(login);

            if (user != null)
            {
                using (CUserProfileView profileView = new CUserProfileView(user))
                {
                    // Скрываем кнопку "Написать" только если она есть
                    var btnSendMessage = profileView.Controls.OfType<Button>()
                        .FirstOrDefault(b => b.Name == "btnSendMessage");

                    if (btnSendMessage != null)
                        btnSendMessage.Visible = true;

                    profileView.ShowDialog();
                }
            }
        }

        private void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            string login = dgvUsers.SelectedRows[0].Cells[0].Value.ToString();
            var userToDelete = UserStore.GetUserByLogin(login);

            if (userToDelete == null) return;

            // Сначала спрашиваем подтверждение, потом удаляем
            var result = MessageBox.Show(
                $"Удалить пользователя {login}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                UserStore.DeleteUser(userToDelete);
                LoadUsers(); // обновляем таблицу после удаления
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрываем админку

            // Проверяем, есть ли открытое окно авторизации
            var authForm = Application.OpenForms.OfType<CAuthorizeDialog>().FirstOrDefault();
            if (authForm == null)
            {
                authForm = new CAuthorizeDialog();
                authForm.Show();
            }
            else
            {
                authForm.Show();
                authForm.BringToFront();
            }
        }
    }
}