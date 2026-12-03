using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BikeDrive
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            logoPictureBox.Image = Properties.Resources.Logo;
            titleLabel.ForeColor = AppStyle.Accent;
            AppStyle.StyleAccentButton(loginButton);
            AppStyle.StyleSecondaryButton(guestButton);
            AcceptButton = loginButton;
            loginButton.Click += LoginButton_Click;
            guestButton.Click += GuestButton_Click;
        }
        private void LoginButton_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            if (login.Length == 0)
            {
                ShowWarning("Введите логин.", loginTextBox);
                return;
            }
            if (password.Length == 0)
            {
                ShowWarning("Введите пароль.", passwordTextBox);
                return;
            }
            try
            {
                CurrentUser user = UserRepository.Authenticate(login, password);
                if (user == null)
                {
                    ShowWarning("Неверный логин или пароль.\nПроверьте раскладку клавиатуры и регистр букв, затем повторите ввод.", passwordTextBox);
                    passwordTextBox.Clear();
                    return;
                }
                OpenProductList(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\n" +
                    "Проверьте, что SQL Server запущен и база BikeDriveDB существует.\n\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GuestButton_Click(object sender, EventArgs e)
        {
            OpenProductList(CurrentUser.CreateGuest());
        }
        private void OpenProductList(CurrentUser user)
        {
            Hide();
            using (var listForm = new ProductListForm(user))
            {
                listForm.ShowDialog();
            }
            loginTextBox.Clear();
            passwordTextBox.Clear();
            Show();
            loginTextBox.Focus();
        }
        private static void ShowWarning(string message, Control field)
        {
            MessageBox.Show(message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
