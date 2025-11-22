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
    public partial class CMainUserWindow : Form
    {
        // Список всех чатов теперь общий для всех пользователей
        private static List<Conversation> allConversations = new List<Conversation>();

        private User currentUser;
        private string selectedPhotoPath = null; // путь к фото

        public CMainUserWindow(User user)
        {
            InitializeComponent();
            currentUser = user;

            // Настраиваем ComboBox для пола
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Мужской");
            cmbGender.Items.Add("Женский");

            // Настраиваем ComboBox для MBTI
            cmbMBTI.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMBTI.Items.Clear();
            cmbMBTI.Items.AddRange(new string[]
            {
                "INTJ","INTP","ENTJ","ENTP",
                "INFJ","INFP","ENFJ","ENFP",
                "ISTJ","ISFJ","ESTJ","ESFJ",
                "ISTP","ISFP","ESTP","ESFP"
            });

            // Инициализация вкладок
            LoadUserProfile();       // Профиль
            InitializeSearchTab();   // Поиск
            InitializeMessagesTab(); // Сообщения
        }

        // ---------------------- Вкладка "Профиль" ----------------------
        private void LoadUserProfile()
        {
            // Заголовок
            lblProfileTitle.Text = "Мой профиль";

            // Основные данные
            txtLogin.Text = currentUser.Login;
            txtEmail.Text = currentUser.Email;
            txtCity.Text = currentUser.City;
            dtpBirthDate.Value = currentUser.BirthDate;

            // Знак зодиака
            txtZodiac.Text = currentUser.ZodiacSign;

            // О себе
            txtAboutMe.Text = currentUser.AboutMe;

            // Пол
            if (string.IsNullOrEmpty(currentUser.Gender))
                cmbGender.SelectedIndex = -1;
            else
                cmbGender.SelectedItem = currentUser.Gender;

            // MBTI
            if (string.IsNullOrEmpty(currentUser.MBTI))
                cmbMBTI.SelectedIndex = -1;
            else
                cmbMBTI.SelectedItem = currentUser.MBTI;

            // Хобби
            cmbHobbies.Items.Clear();
            cmbHobbies.Items.AddRange(new string[]
            {
                "Чтение", "Путешествия", "Музыка", "Спорт", "Фильмы", "Рисование", "Игры", "Кулинария"
            });
            if (currentUser.Hobbies != null && currentUser.Hobbies.Length > 0)
                cmbHobbies.SelectedItem = currentUser.Hobbies[0];

            // Фото профиля
            if (!string.IsNullOrEmpty(currentUser.PhotoPath) && System.IO.File.Exists(currentUser.PhotoPath))
            {
                picProfile.Image = Image.FromFile(currentUser.PhotoPath);
                picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            }

            // Блокировка полей до редактирования
            txtLogin.ReadOnly = true;
            txtEmail.ReadOnly = true;
            txtCity.ReadOnly = true;
            txtAboutMe.ReadOnly = true;
            txtZodiac.ReadOnly = true;
            txtOldPassword.ReadOnly = true;
            txtNewPassword.ReadOnly = true;
            dtpBirthDate.Enabled = false;
            cmbGender.Enabled = false;
            cmbMBTI.Enabled = false;
            cmbHobbies.Enabled = false;
            btnEditProfile.Enabled = true;   // Редактировать всегда доступна
            btnUploadPhoto.Enabled = false;  // Фото заблокировано до редактирования

            // Кнопки сохраняем/отмена заблокированы
            btnSaveChanges.Enabled = false;
            btnCancelEdit.Enabled = false;
        }

        // Обновление знака зодиака при изменении даты рождения
        private void dtpBirthDate_ValueChanged(object sender, EventArgs e)
        {
            txtZodiac.Text = ZodiacSignFromDate(dtpBirthDate.Value);
        }

        // Метод для вычисления знака зодиака
        private string ZodiacSignFromDate(DateTime date)
        {
            int day = date.Day;
            int month = date.Month;

            switch (month)
            {
                case 1: return (day <= 19) ? "Козерог" : "Водолей";
                case 2: return (day <= 18) ? "Водолей" : "Рыбы";
                case 3: return (day <= 20) ? "Рыбы" : "Овен";
                case 4: return (day <= 19) ? "Овен" : "Телец";
                case 5: return (day <= 20) ? "Телец" : "Близнецы";
                case 6: return (day <= 20) ? "Близнецы" : "Рак";
                case 7: return (day <= 22) ? "Рак" : "Лев";
                case 8: return (day <= 22) ? "Лев" : "Дева";
                case 9: return (day <= 22) ? "Дева" : "Весы";
                case 10: return (day <= 22) ? "Весы" : "Скорпион";
                case 11: return (day <= 21) ? "Скорпион" : "Стрелец";
                case 12: return (day <= 21) ? "Стрелец" : "Козерог";
                default: return "";
            }
        }

        // Кнопка "Редактировать профиль"
        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            // Разблокируем поля и кнопки
            txtLogin.ReadOnly = false;
            txtEmail.ReadOnly = false;
            txtCity.ReadOnly = false;
            txtAboutMe.ReadOnly = false;
            txtOldPassword.ReadOnly = false;
            txtNewPassword.ReadOnly = false;
            dtpBirthDate.Enabled = true;
            cmbGender.Enabled = true;
            cmbMBTI.Enabled = true;
            cmbHobbies.Enabled = true;

            // Только после "Редактировать" кнопка "Изменить фото" становится активной
            btnUploadPhoto.Enabled = true;
            btnSaveChanges.Enabled = true;
            btnCancelEdit.Enabled = true;
        }

        // Кнопка "Сохранить изменения"
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            // Проверка старого пароля
            if (!string.IsNullOrEmpty(txtOldPassword.Text) && txtOldPassword.Text != currentUser.Password)
            {
                MessageBox.Show("Старый пароль введён неверно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка нового пароля
            if (!string.IsNullOrEmpty(txtNewPassword.Text))
            {
                if (txtNewPassword.Text.Length < 5)
                {
                    MessageBox.Show("Пароль должен содержать не менее 5 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtNewPassword.Text == currentUser.Password)
                {
                    MessageBox.Show("Новый пароль не должен совпадать со старым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                currentUser.Password = txtNewPassword.Text;
            }

            // Сохраняем данные
            currentUser.Email = txtEmail.Text;
            currentUser.City = txtCity.Text;
            currentUser.AboutMe = txtAboutMe.Text;
            currentUser.Gender = cmbGender.SelectedItem?.ToString();
            currentUser.MBTI = cmbMBTI.SelectedItem?.ToString();
            currentUser.Hobbies = cmbHobbies.SelectedItem != null
                ? new string[] { cmbHobbies.SelectedItem.ToString() }
                : new string[] { };
            currentUser.BirthDate = dtpBirthDate.Value;

            MessageBox.Show("Изменения успешно сохранены!", "Профиль", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Блокируем поля после сохранения
            LoadUserProfile();
        }

        // Кнопка "Отмена"
        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            LoadUserProfile();
        }

        // Кнопка "Загрузить фото"
        private void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedPhotoPath = ofd.FileName;
                picProfile.Image = Image.FromFile(selectedPhotoPath);
                currentUser.PhotoPath = selectedPhotoPath;
            }
        }

        // Кнопка "Выйти"
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            CAuthorizeDialog auth = new CAuthorizeDialog();
            auth.Show();
        }

        // ---------------------- Вкладка "Поиск" ----------------------
        private void InitializeSearchTab()
        {
            // Настройка таблицы
            dgvSearchResults.ReadOnly = true;
            dgvSearchResults.AllowUserToAddRows = false;
            dgvSearchResults.AllowUserToDeleteRows = false;
            dgvSearchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSearchResults.MultiSelect = false;
            dgvSearchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSearchResults.ScrollBars = ScrollBars.Vertical;

            // Столбцы
            dgvSearchResults.Columns.Clear();
            dgvSearchResults.Columns.Add("Login", "Логин");
            dgvSearchResults.Columns.Add("Gender", "Пол");
            dgvSearchResults.Columns.Add("City", "Город");
            dgvSearchResults.Columns.Add("Age", "Возраст");
            dgvSearchResults.Columns.Add("MBTI", "MBTI");
            dgvSearchResults.Columns.Add("Hobbies", "Хобби");

            // Настройка ComboBox фильтров
            cmbSearchGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchGender.Items.Clear();
            cmbSearchGender.Items.AddRange(new string[] { "", "Мужской", "Женский" });

            cmbSearchMBTI.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchMBTI.Items.Clear();
            cmbSearchMBTI.Items.AddRange(new string[]
            {
                "", "INTJ","INTP","ENTJ","ENTP",
                "INFJ","INFP","ENFJ","ENFP",
                "ISTJ","ISFJ","ESTJ","ESFJ",
                "ISTP","ISFP","ESTP","ESFP"
            });

            cmbSearchHobby.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchHobby.Items.Clear();
            cmbSearchHobby.Items.AddRange(new string[]
            {
                "", "Чтение", "Путешествия", "Музыка", "Спорт", "Фильмы",
                "Рисование", "Игры", "Кулинария"
            });

            // Загружаем всех пользователей из UserStore
            LoadSearchResults(UserStore.GetAllUsers());

            // Кнопка "Открыть профиль"
            btnOpenProfile.Enabled = false;

            // События
            dgvSearchResults.SelectionChanged += dgvSearchResults_SelectionChanged;
            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;
            btnClearSearch.Click -= btnClearSearch_Click;
            btnClearSearch.Click += btnClearSearch_Click;
            btnOpenProfile.Click -= btnOpenProfile_Click;
            btnOpenProfile.Click += btnOpenProfile_Click;
        }

        // Загрузка пользователей в таблицу
        private void LoadSearchResults(List<User> users)
        {
            dgvSearchResults.Rows.Clear();
            foreach (var u in users)
            {
                int age = DateTime.Now.Year - u.BirthDate.Year;
                if (DateTime.Now.DayOfYear < u.BirthDate.DayOfYear) age--;

                dgvSearchResults.Rows.Add(
                    u.Login,
                    u.Gender,
                    u.City,
                    age.ToString(),
                    u.MBTI,
                    u.Hobbies != null ? string.Join(", ", u.Hobbies) : ""
                );
            }
        }

        // Поиск
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearchName.Text.Trim().ToLower();
            string gender = cmbSearchGender.SelectedItem?.ToString();
            string mbti = cmbSearchMBTI.SelectedItem?.ToString();
            string hobby = cmbSearchHobby.SelectedItem?.ToString();

            var filtered = UserStore.GetAllUsers().Where(u =>
                (string.IsNullOrEmpty(name) || u.Login.ToLower().Contains(name)) &&
                (string.IsNullOrEmpty(gender) || u.Gender == gender) &&
                (string.IsNullOrEmpty(mbti) || u.MBTI == mbti) &&
                (string.IsNullOrEmpty(hobby) || (u.Hobbies != null && u.Hobbies.Contains(hobby)))
            ).ToList();

            LoadSearchResults(filtered);

            if (filtered.Count == 0)
                MessageBox.Show("Пользователи не найдены.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Очистка фильтров
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchName.Text = "";
            cmbSearchGender.SelectedIndex = 0;
            cmbSearchMBTI.SelectedIndex = 0;
            cmbSearchHobby.SelectedIndex = 0;

            LoadSearchResults(UserStore.GetAllUsers());
        }

        // Разблокировка кнопки "Открыть профиль"
        private void dgvSearchResults_SelectionChanged(object sender, EventArgs e)
        {
            btnOpenProfile.Enabled = dgvSearchResults.SelectedRows.Count > 0;
        }

        // Открытие профиля
        private void btnOpenProfile_Click(object sender, EventArgs e)
        {
            if (dgvSearchResults.SelectedRows.Count == 0) return;

            string selectedLogin = dgvSearchResults.SelectedRows[0].Cells[0].Value.ToString();
            var selectedUser = UserStore.GetUserByLogin(selectedLogin);

            if (selectedUser != null)
            {
                CUserProfileView profileForm = new CUserProfileView(selectedUser);
                profileForm.ShowDialog();
            }
        }

        // ---------------------- Вкладка "Сообщения" ----------------------     
        private void InitializeMessagesTab()
        {
            dgvConversations.ReadOnly = true;
            dgvConversations.AllowUserToAddRows = false;
            dgvConversations.AllowUserToDeleteRows = false;
            dgvConversations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConversations.MultiSelect = false;
            dgvConversations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvConversations.Columns.Count == 0)
            {
                dgvConversations.Columns.Add("Login", "Собеседник");
                dgvConversations.Columns.Add("LastMessage", "Последнее сообщение");
                dgvConversations.Columns.Add("Date", "Дата");
            }

            btnOpenConversation.Enabled = false;
            btnViewProfileMessages.Enabled = false;

            dgvConversations.SelectionChanged += dgvConversations_SelectionChanged;
            btnOpenConversation.Click -= btnOpenConversation_Click;
            btnOpenConversation.Click += btnOpenConversation_Click;

            btnViewProfileMessages.Click -= btnViewProfileMessages_Click;
            btnViewProfileMessages.Click += btnViewProfileMessages_Click;

            LoadConversations();
        }

        private void LoadConversations()
        {
            dgvConversations.Rows.Clear();
            foreach (var c in allConversations)
            {
                string lastMsg = c.Messages.Count > 0 ? c.Messages.Last() : "(нет сообщений)";
                string date = c.LastMessageDate != DateTime.MinValue
                    ? c.LastMessageDate.ToString("dd.MM.yyyy HH:mm")
                    : "-";

                dgvConversations.Rows.Add(c.WithUser.Login, lastMsg, date);
            }
        }

        private void dgvConversations_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvConversations.SelectedRows.Count > 0;
            btnOpenConversation.Enabled = hasSelection;
            btnViewProfileMessages.Enabled = hasSelection;
        }

        private void btnOpenConversation_Click(object sender, EventArgs e)
        {
            if (dgvConversations.SelectedRows.Count == 0)
                return;

            string selectedLogin = dgvConversations.SelectedRows[0].Cells[0].Value.ToString();
            var conversation = allConversations.FirstOrDefault(c => c.WithUser.Login == selectedLogin);

            if (conversation != null)
            {
                CChatWindow chatWindow = new CChatWindow(conversation);
                chatWindow.ShowDialog();
                LoadConversations();
            }
        }

        private void btnViewProfileMessages_Click(object sender, EventArgs e)
        {
            if (dgvConversations.SelectedRows.Count == 0)
                return;

            string selectedLogin = dgvConversations.SelectedRows[0].Cells[0].Value.ToString();
            var conversation = allConversations.FirstOrDefault(c => c.WithUser.Login == selectedLogin);

            if (conversation != null)
            {
                CUserProfileView profileView = new CUserProfileView(conversation.WithUser);
                profileView.ShowDialog();
            }
        }

        public void AddConversation(User user)
        {
            var existing = allConversations.FirstOrDefault(c => c.WithUser.Login == user.Login);
            if (existing == null)
            {
                allConversations.Add(new Conversation
                {
                    WithUser = user,
                    Messages = new List<string> { $"Начат разговор с {user.Login}" },
                    LastMessageDate = DateTime.Now
                });
            }
            LoadConversations();
        }

        public List<Conversation> GetConversations()
        {
            return allConversations;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}