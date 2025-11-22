namespace DatingApp
{
    partial class CMainUserWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblAbout = new System.Windows.Forms.Label();
            this.lblHobbies = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAboutMe = new System.Windows.Forms.RichTextBox();
            this.cmbHobbies = new System.Windows.Forms.CheckedListBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btnEditProfile = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            this.btnUploadPhoto = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtOldPassword = new System.Windows.Forms.TextBox();
            this.lblOldPassword = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.cmbMBTI = new System.Windows.Forms.ComboBox();
            this.lblZodiac = new System.Windows.Forms.Label();
            this.txtZodiac = new System.Windows.Forms.TextBox();
            this.lblMBTI = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.picProfile = new System.Windows.Forms.PictureBox();
            this.tabSearch = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.btnOpenProfile = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.cmbSearchGender = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbSearchMBTI = new System.Windows.Forms.ComboBox();
            this.lblSearchName = new System.Windows.Forms.Label();
            this.cmbSearchHobby = new System.Windows.Forms.ComboBox();
            this.lblSearchHobby = new System.Windows.Forms.Label();
            this.lblSearchMBTI = new System.Windows.Forms.Label();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.dgvSearchResults = new System.Windows.Forms.DataGridView();
            this.Login = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMBTI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHobbies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMessages = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.btnViewProfileMessages = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOpenConversation = new System.Windows.Forms.Button();
            this.dgvConversations = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMain.SuspendLayout();
            this.tabProfile.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).BeginInit();
            this.tabSearch.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearchResults)).BeginInit();
            this.tabMessages.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConversations)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabProfile);
            this.tabMain.Controls.Add(this.tabSearch);
            this.tabMain.Controls.Add(this.tabMessages);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(814, 791);
            this.tabMain.TabIndex = 0;
            // 
            // tabProfile
            // 
            this.tabProfile.Controls.Add(this.tableLayoutPanel3);
            this.tabProfile.Location = new System.Drawing.Point(4, 28);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Padding = new System.Windows.Forms.Padding(3);
            this.tabProfile.Size = new System.Drawing.Size(806, 759);
            this.tabProfile.TabIndex = 0;
            this.tabProfile.Text = "Профиль";
            this.tabProfile.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.84461F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.69674F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel3.Controls.Add(this.lblProfileTitle, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel2, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.btnUploadPhoto, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel1, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.picProfile, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.693989F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 41.10512F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.16442F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.73771F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.02186F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(800, 753);
            this.tableLayoutPanel3.TabIndex = 41;
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Location = new System.Drawing.Point(97, 15);
            this.lblProfileTitle.Name = "lblProfileTitle";
            this.lblProfileTitle.Size = new System.Drawing.Size(109, 19);
            this.lblProfileTitle.TabIndex = 2;
            this.lblProfileTitle.Text = "Мой профиль";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel3.SetColumnSpan(this.tableLayoutPanel2, 3);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.87967F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 47.71784F));
            this.tableLayoutPanel2.Controls.Add(this.lblAbout, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblHobbies, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.txtAboutMe, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.cmbHobbies, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 432);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.797297F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.94521F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42.46575F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(794, 226);
            this.tableLayoutPanel2.TabIndex = 40;
            // 
            // lblAbout
            // 
            this.lblAbout.AutoSize = true;
            this.lblAbout.Location = new System.Drawing.Point(3, 0);
            this.lblAbout.Name = "lblAbout";
            this.lblAbout.Size = new System.Drawing.Size(61, 19);
            this.lblAbout.TabIndex = 26;
            this.lblAbout.Text = "О себе:";
            // 
            // lblHobbies
            // 
            this.lblHobbies.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblHobbies.AutoSize = true;
            this.lblHobbies.Location = new System.Drawing.Point(83, 66);
            this.lblHobbies.Name = "lblHobbies";
            this.lblHobbies.Size = new System.Drawing.Size(58, 19);
            this.lblHobbies.TabIndex = 31;
            this.lblHobbies.Text = "Хобби:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 168);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 19);
            this.label2.TabIndex = 33;
            this.label2.Text = "Информация о себе:";
            // 
            // txtAboutMe
            // 
            this.txtAboutMe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAboutMe.Location = new System.Drawing.Point(228, 133);
            this.txtAboutMe.Name = "txtAboutMe";
            this.txtAboutMe.Size = new System.Drawing.Size(563, 90);
            this.txtAboutMe.TabIndex = 34;
            this.txtAboutMe.Text = "";
            // 
            // cmbHobbies
            // 
            this.cmbHobbies.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbHobbies.FormattingEnabled = true;
            this.cmbHobbies.Location = new System.Drawing.Point(228, 25);
            this.cmbHobbies.Name = "cmbHobbies";
            this.cmbHobbies.Size = new System.Drawing.Size(245, 88);
            this.cmbHobbies.TabIndex = 32;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel3.SetColumnSpan(this.tableLayoutPanel4, 3);
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.Controls.Add(this.btnEditProfile, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnSaveChanges, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnLogout, 3, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnCancelEdit, 2, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 664);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(794, 86);
            this.tableLayoutPanel4.TabIndex = 42;
            // 
            // btnEditProfile
            // 
            this.btnEditProfile.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEditProfile.Location = new System.Drawing.Point(30, 16);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.Size = new System.Drawing.Size(137, 53);
            this.btnEditProfile.TabIndex = 35;
            this.btnEditProfile.Text = "Редактировать";
            this.btnEditProfile.UseVisualStyleBackColor = true;
            this.btnEditProfile.Click += new System.EventHandler(this.btnEditProfile_Click);
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSaveChanges.Location = new System.Drawing.Point(235, 14);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(124, 57);
            this.btnSaveChanges.TabIndex = 24;
            this.btnSaveChanges.Text = "Сохранить изменения";
            this.btnSaveChanges.UseVisualStyleBackColor = true;
            this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogout.Location = new System.Drawing.Point(630, 23);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(127, 39);
            this.btnLogout.TabIndex = 36;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCancelEdit.Location = new System.Drawing.Point(442, 22);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(106, 42);
            this.btnCancelEdit.TabIndex = 25;
            this.btnCancelEdit.Text = "Отмена";
            this.btnCancelEdit.UseVisualStyleBackColor = true;
            this.btnCancelEdit.Click += new System.EventHandler(this.btnCancelEdit_Click);
            // 
            // btnUploadPhoto
            // 
            this.btnUploadPhoto.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnUploadPhoto.Location = new System.Drawing.Point(76, 363);
            this.btnUploadPhoto.Name = "btnUploadPhoto";
            this.btnUploadPhoto.Size = new System.Drawing.Size(150, 36);
            this.btnUploadPhoto.TabIndex = 1;
            this.btnUploadPhoto.Text = "Изменить фото";
            this.btnUploadPhoto.UseVisualStyleBackColor = true;
            this.btnUploadPhoto.Click += new System.EventHandler(this.btnUploadPhoto_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel3.SetColumnSpan(this.tableLayoutPanel1, 2);
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43.87755F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56.12245F));
            this.tableLayoutPanel1.Controls.Add(this.txtNewPassword, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.lblNewPassword, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.txtOldPassword, 1, 7);
            this.tableLayoutPanel1.Controls.Add(this.lblOldPassword, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.txtCity, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.lblCity, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.cmbMBTI, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblZodiac, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtZodiac, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblMBTI, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblLogin, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtLogin, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblEmail, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtEmail, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblGender, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.cmbGender, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblDOB, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.dtpBirthDate, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(306, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel3.SetRowSpan(this.tableLayoutPanel1, 3);
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(491, 423);
            this.tableLayoutPanel1.TabIndex = 39;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtNewPassword.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtNewPassword.Location = new System.Drawing.Point(218, 386);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(173, 26);
            this.txtNewPassword.TabIndex = 38;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblNewPassword.Location = new System.Drawing.Point(48, 390);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(119, 19);
            this.lblNewPassword.TabIndex = 37;
            this.lblNewPassword.Text = "Новый пароль:";
            // 
            // txtOldPassword
            // 
            this.txtOldPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtOldPassword.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtOldPassword.Location = new System.Drawing.Point(218, 339);
            this.txtOldPassword.Name = "txtOldPassword";
            this.txtOldPassword.Size = new System.Drawing.Size(173, 26);
            this.txtOldPassword.TabIndex = 23;
            // 
            // lblOldPassword
            // 
            this.lblOldPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOldPassword.AutoSize = true;
            this.lblOldPassword.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOldPassword.Location = new System.Drawing.Point(45, 343);
            this.lblOldPassword.Name = "lblOldPassword";
            this.lblOldPassword.Size = new System.Drawing.Size(125, 19);
            this.lblOldPassword.TabIndex = 22;
            this.lblOldPassword.Text = "Старый пароль:";
            // 
            // txtCity
            // 
            this.txtCity.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCity.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtCity.Location = new System.Drawing.Point(218, 292);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(173, 26);
            this.txtCity.TabIndex = 21;
            // 
            // lblCity
            // 
            this.lblCity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCity.Location = new System.Drawing.Point(80, 296);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(55, 19);
            this.lblCity.TabIndex = 20;
            this.lblCity.Text = "Город:";
            // 
            // cmbMBTI
            // 
            this.cmbMBTI.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmbMBTI.FormattingEnabled = true;
            this.cmbMBTI.Location = new System.Drawing.Point(218, 245);
            this.cmbMBTI.Name = "cmbMBTI";
            this.cmbMBTI.Size = new System.Drawing.Size(173, 27);
            this.cmbMBTI.TabIndex = 27;
            // 
            // lblZodiac
            // 
            this.lblZodiac.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblZodiac.AutoSize = true;
            this.lblZodiac.Location = new System.Drawing.Point(53, 202);
            this.lblZodiac.Name = "lblZodiac";
            this.lblZodiac.Size = new System.Drawing.Size(108, 19);
            this.lblZodiac.TabIndex = 29;
            this.lblZodiac.Text = "Знак зодиака:";
            // 
            // txtZodiac
            // 
            this.txtZodiac.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtZodiac.Location = new System.Drawing.Point(218, 198);
            this.txtZodiac.Name = "txtZodiac";
            this.txtZodiac.Size = new System.Drawing.Size(173, 26);
            this.txtZodiac.TabIndex = 30;
            // 
            // lblMBTI
            // 
            this.lblMBTI.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMBTI.AutoSize = true;
            this.lblMBTI.Location = new System.Drawing.Point(81, 249);
            this.lblMBTI.Name = "lblMBTI";
            this.lblMBTI.Size = new System.Drawing.Size(52, 19);
            this.lblMBTI.TabIndex = 28;
            this.lblMBTI.Text = "MBTI";
            // 
            // lblLogin
            // 
            this.lblLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLogin.Location = new System.Drawing.Point(78, 14);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(59, 19);
            this.lblLogin.TabIndex = 3;
            this.lblLogin.Text = "Логин:";
            // 
            // txtLogin
            // 
            this.txtLogin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtLogin.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtLogin.Location = new System.Drawing.Point(218, 10);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(173, 26);
            this.txtLogin.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEmail.Location = new System.Drawing.Point(81, 61);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(52, 19);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtEmail.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtEmail.Location = new System.Drawing.Point(218, 57);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(173, 26);
            this.txtEmail.TabIndex = 10;
            // 
            // lblGender
            // 
            this.lblGender.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblGender.Location = new System.Drawing.Point(86, 108);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(43, 19);
            this.lblGender.TabIndex = 11;
            this.lblGender.Text = "Пол:";
            // 
            // cmbGender
            // 
            this.cmbGender.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmbGender.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Location = new System.Drawing.Point(218, 104);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(173, 27);
            this.cmbGender.TabIndex = 12;
            // 
            // lblDOB
            // 
            this.lblDOB.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDOB.Location = new System.Drawing.Point(45, 155);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(124, 19);
            this.lblDOB.TabIndex = 13;
            this.lblDOB.Text = "Дата рождения:";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dtpBirthDate.Location = new System.Drawing.Point(218, 151);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(173, 26);
            this.dtpBirthDate.TabIndex = 19;
            // 
            // picProfile
            // 
            this.picProfile.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picProfile.Location = new System.Drawing.Point(26, 80);
            this.picProfile.MaximumSize = new System.Drawing.Size(250, 250);
            this.picProfile.MinimumSize = new System.Drawing.Size(250, 250);
            this.picProfile.Name = "picProfile";
            this.picProfile.Size = new System.Drawing.Size(250, 250);
            this.picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfile.TabIndex = 0;
            this.picProfile.TabStop = false;
            // 
            // tabSearch
            // 
            this.tabSearch.Controls.Add(this.tableLayoutPanel5);
            this.tabSearch.Location = new System.Drawing.Point(4, 28);
            this.tabSearch.Name = "tabSearch";
            this.tabSearch.Padding = new System.Windows.Forms.Padding(3);
            this.tabSearch.Size = new System.Drawing.Size(806, 759);
            this.tabSearch.TabIndex = 1;
            this.tabSearch.Text = "Поиск";
            this.tabSearch.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel7, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.lblSearchTitle, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.dgvSearchResults, 0, 1);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 3;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.444887F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.08898F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(800, 753);
            this.tableLayoutPanel5.TabIndex = 13;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 4;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.Controls.Add(this.tableLayoutPanel6, 0, 2);
            this.tableLayoutPanel7.Controls.Add(this.txtSearchName, 0, 1);
            this.tableLayoutPanel7.Controls.Add(this.cmbSearchGender, 1, 1);
            this.tableLayoutPanel7.Controls.Add(this.label1, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.cmbSearchMBTI, 2, 1);
            this.tableLayoutPanel7.Controls.Add(this.lblSearchName, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.cmbSearchHobby, 3, 1);
            this.tableLayoutPanel7.Controls.Add(this.lblSearchHobby, 3, 0);
            this.tableLayoutPanel7.Controls.Add(this.lblSearchMBTI, 2, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(3, 504);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 3;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.01604F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34.75936F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(794, 246);
            this.tableLayoutPanel7.TabIndex = 15;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 3;
            this.tableLayoutPanel7.SetColumnSpan(this.tableLayoutPanel6, 4);
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel6.Controls.Add(this.btnOpenProfile, 2, 0);
            this.tableLayoutPanel6.Controls.Add(this.btnClearSearch, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.btnSearch, 0, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 165);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(788, 78);
            this.tableLayoutPanel6.TabIndex = 14;
            // 
            // btnOpenProfile
            // 
            this.btnOpenProfile.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOpenProfile.Location = new System.Drawing.Point(589, 9);
            this.btnOpenProfile.Name = "btnOpenProfile";
            this.btnOpenProfile.Size = new System.Drawing.Size(133, 59);
            this.btnOpenProfile.TabIndex = 10;
            this.btnOpenProfile.Text = "Открыть профиль";
            this.btnOpenProfile.UseVisualStyleBackColor = true;
            this.btnOpenProfile.Click += new System.EventHandler(this.btnOpenProfile_Click);
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClearSearch.Location = new System.Drawing.Point(326, 10);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(133, 58);
            this.btnClearSearch.TabIndex = 9;
            this.btnClearSearch.Text = "Очистить фильтры";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSearch.Location = new System.Drawing.Point(64, 10);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(133, 58);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Поиск";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearchName
            // 
            this.txtSearchName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSearchName.Location = new System.Drawing.Point(38, 106);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(121, 26);
            this.txtSearchName.TabIndex = 4;
            // 
            // cmbSearchGender
            // 
            this.cmbSearchGender.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbSearchGender.FormattingEnabled = true;
            this.cmbSearchGender.Location = new System.Drawing.Point(236, 105);
            this.cmbSearchGender.Name = "cmbSearchGender";
            this.cmbSearchGender.Size = new System.Drawing.Size(121, 27);
            this.cmbSearchGender.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(275, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 19);
            this.label1.TabIndex = 12;
            this.label1.Text = "Пол:";
            // 
            // cmbSearchMBTI
            // 
            this.cmbSearchMBTI.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbSearchMBTI.FormattingEnabled = true;
            this.cmbSearchMBTI.Location = new System.Drawing.Point(434, 105);
            this.cmbSearchMBTI.Name = "cmbSearchMBTI";
            this.cmbSearchMBTI.Size = new System.Drawing.Size(121, 27);
            this.cmbSearchMBTI.TabIndex = 5;
            // 
            // lblSearchName
            // 
            this.lblSearchName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSearchName.AutoSize = true;
            this.lblSearchName.Location = new System.Drawing.Point(48, 28);
            this.lblSearchName.Name = "lblSearchName";
            this.lblSearchName.Size = new System.Drawing.Size(102, 19);
            this.lblSearchName.TabIndex = 1;
            this.lblSearchName.Text = "Имя (логин):";
            // 
            // cmbSearchHobby
            // 
            this.cmbSearchHobby.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbSearchHobby.FormattingEnabled = true;
            this.cmbSearchHobby.Location = new System.Drawing.Point(633, 105);
            this.cmbSearchHobby.Name = "cmbSearchHobby";
            this.cmbSearchHobby.Size = new System.Drawing.Size(121, 27);
            this.cmbSearchHobby.TabIndex = 6;
            // 
            // lblSearchHobby
            // 
            this.lblSearchHobby.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSearchHobby.AutoSize = true;
            this.lblSearchHobby.Location = new System.Drawing.Point(665, 28);
            this.lblSearchHobby.Name = "lblSearchHobby";
            this.lblSearchHobby.Size = new System.Drawing.Size(58, 19);
            this.lblSearchHobby.TabIndex = 3;
            this.lblSearchHobby.Text = "Хобби:";
            // 
            // lblSearchMBTI
            // 
            this.lblSearchMBTI.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSearchMBTI.AutoSize = true;
            this.lblSearchMBTI.Location = new System.Drawing.Point(409, 28);
            this.lblSearchMBTI.Name = "lblSearchMBTI";
            this.lblSearchMBTI.Size = new System.Drawing.Size(171, 19);
            this.lblSearchMBTI.TabIndex = 2;
            this.lblSearchMBTI.Text = "Тип личности (MBTI):";
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.Location = new System.Drawing.Point(3, 11);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(165, 19);
            this.lblSearchTitle.TabIndex = 0;
            this.lblSearchTitle.Text = "Поиск пользователей";
            // 
            // dgvSearchResults
            // 
            this.dgvSearchResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSearchResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Login,
            this.colGender,
            this.colCity,
            this.colAge,
            this.colMBTI,
            this.colHobbies});
            this.dgvSearchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSearchResults.Location = new System.Drawing.Point(3, 44);
            this.dgvSearchResults.Name = "dgvSearchResults";
            this.dgvSearchResults.Size = new System.Drawing.Size(794, 454);
            this.dgvSearchResults.TabIndex = 7;
            this.dgvSearchResults.Click += new System.EventHandler(this.dgvSearchResults_SelectionChanged);
            // 
            // Login
            // 
            this.Login.HeaderText = "Логин";
            this.Login.Name = "Login";
            // 
            // colGender
            // 
            this.colGender.HeaderText = "Пол";
            this.colGender.Name = "colGender";
            // 
            // colCity
            // 
            this.colCity.HeaderText = "Город";
            this.colCity.Name = "colCity";
            // 
            // colAge
            // 
            this.colAge.HeaderText = "Возраст";
            this.colAge.Name = "colAge";
            // 
            // colMBTI
            // 
            this.colMBTI.HeaderText = "MBTI";
            this.colMBTI.Name = "colMBTI";
            // 
            // colHobbies
            // 
            this.colHobbies.HeaderText = "Хобби";
            this.colHobbies.Name = "colHobbies";
            // 
            // tabMessages
            // 
            this.tabMessages.Controls.Add(this.tableLayoutPanel8);
            this.tabMessages.Location = new System.Drawing.Point(4, 28);
            this.tabMessages.Name = "tabMessages";
            this.tabMessages.Padding = new System.Windows.Forms.Padding(3);
            this.tabMessages.Size = new System.Drawing.Size(806, 759);
            this.tabMessages.TabIndex = 2;
            this.tabMessages.Text = "Сообщения";
            this.tabMessages.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 2;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.Controls.Add(this.btnViewProfileMessages, 1, 2);
            this.tableLayoutPanel8.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.btnOpenConversation, 0, 2);
            this.tableLayoutPanel8.Controls.Add(this.dgvConversations, 0, 1);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 3;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.577689F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 77.29084F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.13147F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(800, 753);
            this.tableLayoutPanel8.TabIndex = 13;
            // 
            // btnViewProfileMessages
            // 
            this.btnViewProfileMessages.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnViewProfileMessages.Location = new System.Drawing.Point(525, 663);
            this.btnViewProfileMessages.Name = "btnViewProfileMessages";
            this.btnViewProfileMessages.Size = new System.Drawing.Size(150, 51);
            this.btnViewProfileMessages.TabIndex = 11;
            this.btnViewProfileMessages.Text = "Открыть профиль";
            this.btnViewProfileMessages.UseVisualStyleBackColor = true;
            this.btnViewProfileMessages.Click += new System.EventHandler(this.btnViewProfileMessages_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 19);
            this.label3.TabIndex = 12;
            this.label3.Text = "Ваши чаты";
            // 
            // btnOpenConversation
            // 
            this.btnOpenConversation.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOpenConversation.Location = new System.Drawing.Point(128, 663);
            this.btnOpenConversation.Name = "btnOpenConversation";
            this.btnOpenConversation.Size = new System.Drawing.Size(143, 51);
            this.btnOpenConversation.TabIndex = 1;
            this.btnOpenConversation.Text = "Сообщение";
            this.btnOpenConversation.UseVisualStyleBackColor = true;
            this.btnOpenConversation.Click += new System.EventHandler(this.btnOpenConversation_Click);
            // 
            // dgvConversations
            // 
            this.dgvConversations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConversations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.tableLayoutPanel8.SetColumnSpan(this.dgvConversations, 2);
            this.dgvConversations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConversations.Location = new System.Drawing.Point(3, 45);
            this.dgvConversations.Name = "dgvConversations";
            this.dgvConversations.Size = new System.Drawing.Size(794, 576);
            this.dgvConversations.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Логин";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Последнее сообщение";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Дата последнего сообщения";
            this.Column3.Name = "Column3";
            // 
            // CMainUserWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(814, 791);
            this.Controls.Add(this.tabMain);
            this.MaximumSize = new System.Drawing.Size(830, 830);
            this.MinimumSize = new System.Drawing.Size(830, 830);
            this.Name = "CMainUserWindow";
            this.Text = "Главное окно";
            this.tabMain.ResumeLayout(false);
            this.tabProfile.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).EndInit();
            this.tabSearch.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearchResults)).EndInit();
            this.tabMessages.ResumeLayout(false);
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConversations)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.TabPage tabSearch;
        private System.Windows.Forms.TabPage tabMessages;
        private System.Windows.Forms.Button btnUploadPhoto;
        private System.Windows.Forms.PictureBox picProfile;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblOldPassword;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.TextBox txtOldPassword;
        private System.Windows.Forms.Label lblZodiac;
        private System.Windows.Forms.Label lblMBTI;
        private System.Windows.Forms.ComboBox cmbMBTI;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.RichTextBox txtAboutMe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox cmbHobbies;
        private System.Windows.Forms.Label lblHobbies;
        private System.Windows.Forms.TextBox txtZodiac;
        private System.Windows.Forms.Button btnEditProfile;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.ComboBox cmbSearchHobby;
        private System.Windows.Forms.ComboBox cmbSearchMBTI;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label lblSearchHobby;
        private System.Windows.Forms.Label lblSearchMBTI;
        private System.Windows.Forms.Label lblSearchName;
        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.DataGridView dgvSearchResults;
        private System.Windows.Forms.Button btnOpenProfile;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbSearchGender;
        private System.Windows.Forms.DataGridViewTextBoxColumn Login;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGender;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMBTI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHobbies;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.DataGridView dgvConversations;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Button btnOpenConversation;
        private System.Windows.Forms.Button btnViewProfileMessages;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
    }
}