using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MozaikaApp.Styles;

namespace MozaikaApp
{
    public partial class LoginForm : Form
    {
        private string connectionString;

        // Словарь с ролями и паролями 
        private Dictionary<string, string> validUsers = new Dictionary<string, string>
        {
            { "Админ", "111" },
            { "Менеджер", "222" },
            { "Технолог", "333" }
        };

        public LoginForm()
        {
            InitializeComponent();
            ApplyStyleToControls();
            connectionString = @"Data Source=ADCLG1;Initial Catalog=УП_Антонова;Integrated Security=True";
        }

        private void ApplyStyleToControls()
        {
            // Применить стиль к форме
            ApplyStyle.ApplyToForm(this, new Size(450, 400));
            this.Text = "Авторизация - Система учёта материалов";

            // Применить стиль к заголовку
            ApplyStyle.ApplyTitleStyle(label1);
            label1.Text = "Вход в систему";
            label1.Location = new Point(50, 30);
            label1.Size = new Size(350, 40);
            label1.TextAlign = ContentAlignment.MiddleCenter;

            // Применить стиль к меткам
            ApplyStyle.ApplyLabelStyle(label2); // Роль
            ApplyStyle.ApplyLabelStyle(label3); // Пароль

            // Применить стиль к текстовым полям
            ApplyStyle.ApplyTextBoxStyle(txtUsername);
            ApplyStyle.ApplyTextBoxStyle(txtPassword);

            // Применить стиль к кнопкам
            ApplyStyle.ApplyMainButtonStyle(btnLogin);
            ApplyStyle.ApplyExitButtonStyle(btnExit);

            // Настроить позиционирование элементов
            RepositionControls();
        }

        private void RepositionControls()
        {
            // Центрируем элементы
            int centerX = (this.ClientSize.Width - 300) / 2;

            label1.Location = new Point(centerX, 40);

            label2.Location = new Point(centerX, 100);
            txtUsername.Location = new Point(centerX, 125);
            txtUsername.Size = new Size(300, 25);

            label3.Location = new Point(centerX, 165);
            txtPassword.Location = new Point(centerX, 190);
            txtPassword.Size = new Size(300, 25);

            btnLogin.Location = new Point(centerX, 240);
            btnLogin.Size = new Size(300, 40);

            btnExit.Location = new Point(centerX, 300);
            btnExit.Size = new Size(300, 40);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string role = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, введите роль и пароль.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем логин и пароль 
            if (validUsers.ContainsKey(role) && validUsers[role] == password)
            {
                this.Hide();

                Form mainForm = null;
                switch (role)
                {
                    case "Админ":
                        // Администратор имеет доступ ко всем функциям
                        mainForm = new MainForm(connectionString, role);
                        break;
                    case "Менеджер":
                        // Менеджер: материалы, поставщики, заказы
                        mainForm = new MainForm(connectionString, role);
                        break;
                    case "Технолог":
                        // Технолог: материалы + расчет продукции
                        mainForm = new MainForm(connectionString, role);
                        break;
                    default:
                        MessageBox.Show("Неизвестная роль пользователя.", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
                        return;
                }

                if (mainForm != null)
                {
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Неверная роль или пароль.\n\nДоступные роли:\n" +
                    "• Администратор (111) - полный доступ\n" +
                    "• Менеджер (222) - управление материалами и заказами\n" +
                    "• Технолог (333) - расчет продукции и производство\n",
                    "Ошибка авторизации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Добавляем обработчик нажатия Enter в текстовых полях
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из приложения?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Обработчик изменения размера формы
        private void LoginForm_Resize(object sender, EventArgs e)
        {
            RepositionControls();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Устанавливаем фокус на поле ввода роли
            txtUsername.Focus();
        }
    }
}