using System;
using System.Drawing;
using System.Windows.Forms;
using ResourceManagerGame.Data;

namespace ResourceManagerGame.Forms
{
    public partial class RegisterForm : Form
    {
        private TextBox txtUsername, txtPassword, txtConfirm;
        private Button btnRegister;
        private Label lblMessage;

        public RegisterForm()
        {
            this.Text = "Регистрация";
            this.Size = new Size(350, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblUser = new Label { Text = "Имя:", Location = new Point(30, 30), Size = new Size(80, 25) };
            txtUsername = new TextBox { Location = new Point(120, 30), Size = new Size(180, 23) };
            Label lblPass = new Label { Text = "Пароль:", Location = new Point(30, 70), Size = new Size(80, 25) };
            txtPassword = new TextBox { Location = new Point(120, 70), Size = new Size(180, 23), UseSystemPasswordChar = true };
            Label lblConfirm = new Label { Text = "Повторите:", Location = new Point(30, 110), Size = new Size(80, 25) };
            txtConfirm = new TextBox { Location = new Point(120, 110), Size = new Size(180, 23), UseSystemPasswordChar = true };
            btnRegister = new Button { Text = "Зарегистрироваться", Location = new Point(120, 150), Size = new Size(180, 30) };
            lblMessage = new Label { Text = "", Location = new Point(30, 200), Size = new Size(280, 40) };

            btnRegister.Click += BtnRegister_Click;

            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirm);
            Controls.Add(txtConfirm);
            Controls.Add(btnRegister);
            Controls.Add(lblMessage);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Заполните все поля.";
                return;
            }
            if (password != confirm)
            {
                lblMessage.Text = "Пароли не совпадают.";
                return;
            }
            if (UserRepository.CreateUser(username, password))
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех");
                this.Close();
            }
            else
            {
                lblMessage.Text = "Пользователь уже существует.";
            }
        }
    }
}