using Coursework.ADO.NET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coursework
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();

        private void FormDirector_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            labelName.Text = FormAutorization.Enter_User.FirstName + " " + FormAutorization.Enter_User.LastName;
            labelRole.Text = model.Roles.First(x => x.Id == FormAutorization.Enter_User.RoleId).RoleName;
            pictureBox1.Image = Image.FromFile(@"Photo\" + FormAutorization.Enter_User.Photo);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonViewingUser_Click(object sender, EventArgs e)
        {
            FormViewingUsers form = new FormViewingUsers();
            form.ShowDialog();
        }

        private void buttonNewApplications_Click(object sender, EventArgs e)
        {
            Users currentUser = FormAutorization.Enter_User;
            //Передаем пользователя в форму создания заявки
            FormAddApplication form = new FormAddApplication(currentUser);
            form.ShowDialog();
        }
    }
}
