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
using static System.Net.Mime.MediaTypeNames;

namespace Coursework
{
    public partial class FormAddApplication : Form
    {
        public FormAddApplication()
        {
            InitializeComponent();
        }

        private Users _currentUser; // Текущий пользователь

        public FormAddApplication(Users user)
        {
            InitializeComponent();
            _currentUser = user;

        }

        private void FormAddApplication_Load(object sender, EventArgs e)
        {

            // Отображаем ФИО пользователя 
            textBoxUserName.Text = _currentUser.LastName + " " + _currentUser.FirstName;

            // Получаем название роли и филиала из базы данных
            using (Model1 model = new Model1())
            {

                bindingSourceCategory.DataSource = model.ProblemCategories.ToList();

                // Находим пользователя в Entity Framework по ID
                var userFromDb = model.Users
          .FirstOrDefault(u => u.Id == _currentUser.Id);

                if (userFromDb != null)
                {
                    // Находим роль по RoleId
                    var role = model.Roles.FirstOrDefault(r => r.Id == userFromDb.RoleId);
                    var branch = model.Branches.FirstOrDefault(b => b.Id == userFromDb.BranchId);

                    textBoxRole.Text = role?.RoleName ?? "Не указана";
                    textBoxBranch.Text = branch?.BranchName ?? "Не указана";
                }
                else
                {
                    textBoxRole.Text = "Пользователь не найден";
                    textBoxBranch.Text = "Пользователь не найден";
                }
            }
            textBoxUserName.ReadOnly = true;
            textBoxRole.ReadOnly = true;
            textBoxBranch.ReadOnly = true;

            LoadSeverities();

            // Устанавливаем дату по умолчанию
            dateTimePickerDate.Value = DateTime.Now.AddDays(1);
        }

                /* Настройка поля описаня
           
        private void DescriptionTextBox()
        {
            // Включаем многострочный режим
            textBoxDescription.Multiline = true;         
            // Добавляем вертикальную прокрутку
            textBoxDescription.ScrollBars = ScrollBars.Vertical; 
            // Максимальное количество символов
            textBoxDescription.MaxLength = 2000;          
            // Перенос слов
            textBoxDescription.WordWrap = true;       
        }
*/


        private void LoadSeverities()
        {
            using (Model1 model = new Model1())
            {
                var severities = model.ProblemSeverities.OrderBy(s => s.Id).ToList();

                RadioButton[] radioButtons = { radioButton1, radioButton2, radioButton3, radioButton4, radioButton5 };

                for (int i = 0; i < severities.Count && i < radioButtons.Length; i++)
                {
                    radioButtons[i].Text = severities[i].SeverityName;
                    radioButtons[i].Tag = severities[i].Id;
                    radioButtons[i].Visible = true;
                }

                // По умолчанию выбираем среднюю критичность (3)
                if (radioButton3.Visible)
                    radioButton3.Checked = true;
            }
        }
        private int GetSelectedSeverityId()
        {
            RadioButton[] radioButtons = { radioButton1, radioButton2, radioButton3, radioButton4, radioButton5 };

            foreach (var radio in radioButtons)
            {
                if (radio.Checked && radio.Tag != null)
                {
                    return (int)radio.Tag;
                }
            }

            return 3; // Значение по умолчанию
        }





        private void buttonCreate_Click(object sender, EventArgs e)
        {
            // Проверка номера помещения
            if (string.IsNullOrWhiteSpace(textBoxRoomNumber.Text))
            {
                MessageBox.Show("Введите номер помещения!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxRoomNumber.Focus();
                return;
            }

            /* Проверка выбора категории
            if (comboBoxCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите категорию проблемы!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxCategory.Focus();
                return;
            }*/

            try
            {
                using (Model1 model = new Model1())
                {
                    // Находим пользователя в EF
                    var userFromDb = model.Users
                        .FirstOrDefault(u => u.Id == _currentUser.Id);

                    if (userFromDb == null)
                    {
                        MessageBox.Show("Пользователь не найден!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Получаем ID выбранной критичности
                    int severityId = GetSelectedSeverityId();

                    // Создаем заявку
                    
                    Applications applications = new Applications();

                    {
                        applications.UserId = userFromDb.Id;
                        applications.RoleId = userFromDb.RoleId;
                        applications.BranchId = userFromDb.BranchId;
                        applications.RoomNumber = textBoxRoomNumber.Text.Trim();
                        applications.CategoryId = (int)comboBoxCategory.SelectedValue;
                        applications.SeverityId = severityId;
                        applications.DesiredResolutionDate = dateTimePickerDate.Value;
                        applications.Status = "New";
                        applications.Description = textBoxDescription.Text.Trim();  
                        //applications.CreatedAt = DateTime.Now;
                        //applications.UpdatedAt = DateTime.Now;
                    }
                    

                    model.Applications.Add(applications);
                    model.SaveChanges();

                    MessageBox.Show("Заявка успешно создана!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании заявки: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDescription_TextChanged(object sender, EventArgs e)
        {
            // Включаем многострочный режим
            textBoxDescription.Multiline = true;
            // Добавляем вертикальную прокрутку
            textBoxDescription.ScrollBars = ScrollBars.Vertical;
            // Максимальное количество символов
            textBoxDescription.MaxLength = 2000;
            // Перенос слов
            textBoxDescription.WordWrap = true;
        }
    }

}
    

