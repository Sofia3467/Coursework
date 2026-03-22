using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Coursework.ADO.NET;

namespace Coursework
{
    public partial class FormAutorization : Form
    {
        public FormAutorization()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormAutorization_Load(object sender, EventArgs e)
        {

        }
        public static Users Enter_User;
        private void buttonEnter_Click(object sender, EventArgs e)
        {
            Enter_User = null;
            Model1 model1 = new Model1();


            //поиск пользователя по логину и паролю
            Enter_User = model1.Users.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == textBoxPassword.Text);
            if (Enter_User != null)
            {
                
                switch (Enter_User.RoleId) //переход по формам в зависимости от роли
                {
                    case 1:
                        FormAdministrator formAdministrator = new FormAdministrator();
                        formAdministrator.ShowDialog();
                        break;
                    case 2:
                        FormDirector formDirector = new FormDirector();
                        formDirector.ShowDialog();
                        break;
                    case 3:
                        FormTeacher formTeacher = new FormTeacher();
                        formTeacher.ShowDialog();
                        break;
                    default: throw new Exception("Роль не найдена!");
                }
            }
        }
    }
}
