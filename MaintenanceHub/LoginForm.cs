using System;
using System.Drawing;
using System.Windows.Forms;

namespace MaintenanceHub
{
    public partial class LoginForm : Form
    {
        public string Username { get; private set; }
        public string Password { get; private set; }

        bool test = true;

        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Форма будет отображаться по центру экрана
            this.FormBorderStyle = FormBorderStyle.FixedDialog; // Отключаем возможность изменять размер окна
            this.MaximizeBox = false; // Отключаем кнопку максимизации окна
            this.MinimizeBox = false; // Отключаем кнопку минимизации окна
            this.ControlBox = false; // Отключаем системные кнопки окна
            InitializeTextBoxHints();
        }

        private void InitializeTextBoxHints()
        {
            SetTextBoxHint(textBoxUsername, "Введите имя пользователя");
            SetTextBoxHint(textBoxPassword, "Введите пароль");
        }

        private void SetTextBoxHint(TextBox textBox, string hint)
        {
            textBox.Tag = hint;
            textBox.Text = hint;
            textBox.ForeColor = SystemColors.GrayText;

            textBox.Enter += (s, e) => {
                if (textBox.Text == (string)textBox.Tag)
                {
                    textBox.Text = "";
                    textBox.ForeColor = SystemColors.WindowText;
                    if (textBox == textBoxPassword)
                    {
                        textBox.UseSystemPasswordChar = true; // Скрываем символы пароля
                    }
                }
            };

            textBox.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = (string)textBox.Tag;
                    textBox.ForeColor = SystemColors.GrayText;
                    if (textBox == textBoxPassword)
                    {
                        textBox.UseSystemPasswordChar = false; // Показываем текст подсказки
                    }
                }
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (test){
                Username = "admin";
                Password = "admin123";
            }
            else {
                if (textBoxUsername.Text == (string)textBoxUsername.Tag || textBoxPassword.Text == (string)textBoxPassword.Tag)
                {
                    MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Username = textBoxUsername.Text;
                Password = textBoxPassword.Text;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
