using System;
using System.Drawing;
using System.Windows.Forms;
using ResourceManagerGame.Data;

namespace ResourceManagerGame.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnRegister;
        private Label lblMessage;

        public LoginForm()
        {
            this.Text = "Вход в Шахтёрский клуб";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblUser = new Label { Text = "Имя:", Location = new Point(30, 30), Size = new Size(80, 25) };
            txtUsername = new TextBox { Location = new Point(120, 30), Size = new Size(180, 23) };
            Label lblPass = new Label { Text = "Пароль:", Location = new Point(30, 70), Size = new Size(80, 25) };
            txtPassword = new TextBox { Location = new Point(120, 70), Size = new Size(180, 23), UseSystemPasswordChar = true };
            btnLogin = new Button { Text = "Вход", Location = new Point(120, 110), Size = new Size(80, 30) };
            btnRegister = new Button { Text = "Регистрация", Location = new Point(210, 110), Size = new Size(90, 30) };
            lblMessage = new Label { Text = "", Location = new Point(30, 160), Size = new Size(280, 40) };

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;

            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);
            Controls.Add(lblMessage);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Введите имя и пароль.";
                return;
            }
            if (UserRepository.VerifyPassword(username, password))
            {
                var user = UserRepository.GetUserByUsername(username);
                GameForm game = new GameForm(user.Id);
                game.Show();
                this.Hide();
            }
            else
            {
                lblMessage.Text = "Неверное имя или пароль.";
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.ShowDialog();
        }
    }
}