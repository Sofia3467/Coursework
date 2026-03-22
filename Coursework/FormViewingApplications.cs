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
    public partial class FormViewingApplications : Form
    {
        private Users _currentUser; // Текущий администратор

        public FormViewingApplications()
        {
            InitializeComponent();
        }
        public FormViewingApplications(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadSeverities();  // Загружаем критичность в ComboBox
           
        }



        private void FormViewingApplications_Load(object sender, EventArgs e)
        {

            // Отображаем информацию об администраторе
            labelAdminName.Text = _currentUser.LastName + " " + _currentUser.FirstName;
            labelBranch.Text = _currentUser.Branches?.BranchName ?? "Не указана";

            // Устанавливаем даты для фильтра (последние 30 дней)
            dateTimePickerFrom.Value = DateTime.Now.AddDays(-30);
            dateTimePickerTo.Value = DateTime.Now;

            // Загружаем заявки
            LoadApplications();
        }


        // ========== ОСНОВНАЯ ЗАГРУЗКА ЗАЯВОК ==========
        private void LoadApplications()
        {
            try
            {
                using (Model1 model = new Model1())
                {
                    // Загружаем заявки только своей площадки
                    var applications = model.Applications
                        .Where(a => a.BranchId == _currentUser.BranchId)
                        .OrderByDescending(a => a.Id)
                        .ToList();

                    if (applications.Count == 0)
                    {
                        labelCount.Text = "Заявок не найдено";
                        dataGridViewApplications.DataSource = null;
                        return;
                    }

                    // Создаем список для отображения с русскими названиями
                    var result = applications.Select(a => new
                    {
                        Номер = a.Id,
                        Кабинет = a.RoomNumber,
                        Категория = GetCategoryName(model, a.CategoryId),
                        Критичность = GetSeverityName(model, a.SeverityId),
                        ЖелаемаяДата = a.DesiredResolutionDate.HasValue ?
                                       a.DesiredResolutionDate.Value.ToString("dd.MM.yyyy") :
                                       "Не указана",
                        Описание = a.Description
                    }).ToList();

                    // Привязываем данные
                    dataGridViewApplications.DataSource = result;

                    // Настройка таблицы
                    SetupDataGridView();

                    labelCount.Text = $"Найдено заявок: {applications.Count}";
                }
            }



            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        // ========== НАСТРОЙКА ВНЕШНЕГО ВИДА ТАБЛИЦЫ ==========
        private void SetupDataGridView()
        {
            if (dataGridViewApplications.Columns.Count == 0) return;

            // Настройка заголовков
            if (dataGridViewApplications.Columns["Номер"] != null)
                dataGridViewApplications.Columns["Номер"].HeaderText = "№";

            if (dataGridViewApplications.Columns["Кабинет"] != null)
                dataGridViewApplications.Columns["Кабинет"].HeaderText = "Кабинет";

            if (dataGridViewApplications.Columns["Категория"] != null)
                dataGridViewApplications.Columns["Категория"].HeaderText = "Категория";

            if (dataGridViewApplications.Columns["Критичность"] != null)
                dataGridViewApplications.Columns["Критичность"].HeaderText = "Критичность";

            if (dataGridViewApplications.Columns["ЖелаемаяДата"] != null)
                dataGridViewApplications.Columns["ЖелаемаяДата"].HeaderText = "Желаемая дата";

            if (dataGridViewApplications.Columns["Описание"] != null)
                dataGridViewApplications.Columns["Описание"].HeaderText = "Описание";

            // Авторазмер столбцов
            dataGridViewApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Настройка ширины
            if (dataGridViewApplications.Columns["Номер"] != null)
                dataGridViewApplications.Columns["Номер"].Width = 50;

            if (dataGridViewApplications.Columns["Кабинет"] != null)
                dataGridViewApplications.Columns["Кабинет"].Width = 80;

            if (dataGridViewApplications.Columns["Категория"] != null)
                dataGridViewApplications.Columns["Категория"].Width = 150;

            if (dataGridViewApplications.Columns["Критичность"] != null)
                dataGridViewApplications.Columns["Критичность"].Width = 120;

            if (dataGridViewApplications.Columns["ЖелаемаяДата"] != null)
                dataGridViewApplications.Columns["ЖелаемаяДата"].Width = 100;
        }
        // ========== ПОЛУЧЕНИЕ НАЗВАНИЯ КАТЕГОРИИ ==========
        private string GetCategoryName(Model1 model, int categoryId)
        {
            var category = model.ProblemCategories.FirstOrDefault(c => c.Id == categoryId);
            return category?.CategoryName ?? "Не указана";
        }

        // ========== ПОЛУЧЕНИЕ НАЗВАНИЯ КРИТИЧНОСТИ ==========
        private string GetSeverityName(Model1 model, int severityId)
        {
            var severity = model.ProblemSeverities.FirstOrDefault(s => s.Id == severityId);
            return severity?.SeverityName ?? "Не указана";
        }
        private void LoadSeverities()
        {
            try
            {
                using (Model1 model = new Model1())
                {
                    comboBoxSeverity.DataSource = model.ProblemSeverities.ToList();
                    comboBoxSeverity.DisplayMember = "SeverityName";
                    comboBoxSeverity.ValueMember = "Id";
                    comboBoxSeverity.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки критичности: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //Поиск по кабинету
        private void buttonSearchRoom_Click(object sender, EventArgs e)
        {
            string roomNumber = textBoxRoomNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                LoadApplications();
                return;
            }

            try
            {
                using (Model1 model = new Model1())
                {
                    var applications = model.Applications
                        .Where(a => a.BranchId == _currentUser.BranchId)
                        .Where(a => a.RoomNumber.Contains(roomNumber))
                        .OrderByDescending(a => a.Id)
                        .ToList();

                    if (applications.Count == 0)
                    {
                        labelCount.Text = "Заявок не найдено";
                        dataGridViewApplications.DataSource = null;
                        return;
                    }

                    var result = applications.Select(a => new
                    {
                        Номер = a.Id,
                        Кабинет = a.RoomNumber,
                        Категория = GetCategoryName(model, a.CategoryId),
                        Критичность = GetSeverityName(model, a.SeverityId),
                        ЖелаемаяДата = a.DesiredResolutionDate.HasValue ?
                                       a.DesiredResolutionDate.Value.ToString("dd.MM.yyyy") :
                                       "Не указана",
                        Описание = a.Description
                    }).ToList();

                    dataGridViewApplications.DataSource = result;
                    SetupDataGridView();
                    labelCount.Text = $"Найдено заявок: {applications.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Фильтрация по дате
        private void buttonFilterByDate_Click(object sender, EventArgs e)
        {
            try
            {
                using (Model1 model = new Model1())
                {
                    var applications = model.Applications
                        .Where(a => a.BranchId == _currentUser.BranchId)
                        .Where(a => a.DesiredResolutionDate.HasValue &&
                                   a.DesiredResolutionDate.Value >= dateTimePickerFrom.Value.Date &&
                                   a.DesiredResolutionDate.Value <= dateTimePickerTo.Value.Date)
                        .OrderByDescending(a => a.Id)
                        .ToList();

                    if (applications.Count == 0)
                    {
                        labelCount.Text = "Заявок не найдено";
                        dataGridViewApplications.DataSource = null;
                        return;
                    }

                    var result = applications.Select(a => new
                    {
                        Номер = a.Id,
                        Кабинет = a.RoomNumber,
                        Категория = GetCategoryName(model, a.CategoryId),
                        Критичность = GetSeverityName(model, a.SeverityId),
                        ЖелаемаяДата = a.DesiredResolutionDate.HasValue ?
                                       a.DesiredResolutionDate.Value.ToString("dd.MM.yyyy") :
                                       "Не указана",
                        Описание = a.Description
                    }).ToList();

                    dataGridViewApplications.DataSource = result;
                    SetupDataGridView();
                    labelCount.Text = $"Найдено заявок: {applications.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка фильтрации: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }



        // Фильтрация по критичности
        private void buttonFilterBySeverity_Click(object sender, EventArgs e)
        {
            if (comboBoxSeverity.SelectedIndex == -1)
            {
                LoadApplications();
                return;
            }

            try
            {
                int severityId = (int)comboBoxSeverity.SelectedValue;

                using (Model1 model = new Model1())
                {
                    var applications = model.Applications
                        .Where(a => a.BranchId == _currentUser.BranchId)
                        .Where(a => a.SeverityId == severityId)
                        .OrderByDescending(a => a.Id)
                        .ToList();

                    if (applications.Count == 0)
                    {
                        labelCount.Text = "Заявок не найдено";
                        dataGridViewApplications.DataSource = null;
                        return;
                    }

                    var result = applications.Select(a => new
                    {
                        Номер = a.Id,
                        Кабинет = a.RoomNumber,
                        Категория = GetCategoryName(model, a.CategoryId),
                        Критичность = GetSeverityName(model, a.SeverityId),
                        ЖелаемаяДата = a.DesiredResolutionDate.HasValue ?
                                       a.DesiredResolutionDate.Value.ToString("dd.MM.yyyy") :
                                       "Не указана",
                        Описание = a.Description
                    }).ToList();

                    dataGridViewApplications.DataSource = result;
                    SetupDataGridView();
                    labelCount.Text = $"Найдено заявок: {applications.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка фильтрации: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }


        //Сброс фильтров
        private void buttonResetFilters_Click(object sender, EventArgs e)
        {
            dateTimePickerFrom.Value = DateTime.Now.AddDays(-30);
            dateTimePickerTo.Value = DateTime.Now;
            comboBoxSeverity.SelectedIndex = -1;
            textBoxRoomNumber.Clear();
            LoadApplications();
        }

        private void textBoxRoomNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSeverity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void buttonAnswer_Click(object sender, EventArgs e)
        {
           // dataGridViewApplications_CellContentClick_1(sender, e);

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridViewApplications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewApplications_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewApplications.CurrentRow == null)
            {
                MessageBox.Show("Выберите заявку!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Получаем номер заявки из столбца "Номер"
            int applicationId = (int)dataGridViewApplications.CurrentRow.Cells["Номер"].Value;

            // 3. Находим полную заявку в базе данных
            using (Model1 model = new Model1())
            {
                var application = model.Applications.Find(applicationId);

                if (application != null)
                {
                    // 4. Открываем форму ответа
                    FormReplyToApplication replyForm = new FormReplyToApplication(application, _currentUser);
                    replyForm.ShowDialog();

                    // 5. Обновляем список заявок после закрытия формы
                    LoadApplications();
                }
                else
                {
                    MessageBox.Show("Заявка не найдена!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    
    }
}
