using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using teh_support.Models;

namespace teh_support
{
    public partial class FormLogin : Form
    {
        public User CurentUser;

        public bool IsGoest = false;
        public FormLogin()
        {
            InitializeComponent();
        }
        private static string HashToSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
        private void BtLogin_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(tbLogin.Text) || String.IsNullOrEmpty(tbPassvord.Text))
            {
                MessageBox.Show("Заполните поля логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var db = new TehSupportDbContext())

            {
                string hashedPassword = HashToSHA256(tbPassvord.Text);
                var User = db.Users.Include(i=>i.Role).
                    Where(w => (w.Email == tbLogin.Text || w.Username == tbLogin.Text)  && w.PasswordHash == hashedPassword).FirstOrDefault();
                if (User == null)
                {
                    MessageBox.Show("Пользователь ненайден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    CurentUser = User;
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
            }
        }

        private void BtGoast_Click(object sender, EventArgs e)
        {
            CurentUser = null;
            IsGoest = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
