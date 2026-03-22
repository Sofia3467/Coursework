using Coursework.ADO.NET;
using Coursework.Classes;  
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
    public partial class FormReplyToApplication : Form
    {
        
        public FormReplyToApplication()
        {
            InitializeComponent();
        }

        private Applications _application;   // Заявка, на которую отвечаем
        private Users _currentAdmin;        // Текущий администратор

        private string _smtpServer = "latsofiaa@mail.ru";      // SMTP сервер (для mail.ru)
        private string _fromPassword = "t0SSzkiBCGcr5Lu3ObDk";       // Пароль от почты

        // ========== КОНСТРУКТОР (СЮДА ПРИХОДИТ ЗАЯВКА) ==========
        public FormReplyToApplication(Applications application, Users currentAdmin)
        {
            InitializeComponent();           // Создает элементы формы

            // СОХРАНЯЕМ переданные данные в поля класса
            _application = application;      // ← ЗАЯВКА СОХРАНЕНА!
            _currentAdmin = currentAdmin;    // ← АДМИНИСТРАТОР СОХРАНЕН!

            // Загружаем информацию на форму
            LoadApplicationInfo();
        }

        // ========== ЗАГРУЗКА ИНФОРМАЦИИ НА ФОРМУ ==========
        private void LoadApplicationInfo()
        {
            using (Model1 model = new Model1())
            {
                // Находим пользователя, создавшего заявку
                var user = model.Users.Find(_application.UserId);

                // Получаем названия категории и критичности
                string categoryName = GetCategoryName(model, _application.CategoryId);
                string severityName = GetSeverityName(model, _application.SeverityId);
                string roleName = GetRoleName(model, user?.RoleId ?? 0);
                string branchName = GetBranchName(model, user?.BranchId ?? 0);
                string adminRoleName = GetRoleName(model, _currentAdmin.RoleId);
                string adminBranchName = GetBranchName(model, _currentAdmin.BranchId);

                // Формируем текст с информацией
                labelInfo.Text =
                    "═══════════════════════════════════════════════════\n" +
                    $"ЗАЯВКА №{_application.Id}\n" +
                    "═══════════════════════════════════════════════════\n" +
                    $"Кабинет: {_application.RoomNumber}\n" +
                    $"Категория: {categoryName}\n" +
                    $"Критичность: {severityName}\n" +
                    $"Описание: {_application.Description}\n" +
                    "\n" +
                    "═══════════════════════════════════════════════════\n" +
                    "ПОЛЬЗОВАТЕЛЬ (ПОЛУЧАТЕЛЬ)\n" +
                    "═══════════════════════════════════════════════════\n" +
                    $"ФИО: {user?.LastName} {user?.FirstName}\n" +
                    $"Email: {user?.Email}\n" +
                    $"Роль: {roleName}\n" +
                    $"Филиал: {branchName}\n" +
                    "\n" +
                    "═══════════════════════════════════════════════════\n" +
                    "АДМИНИСТРАТОР (ОТПРАВИТЕЛЬ)\n" +
                    "═══════════════════════════════════════════════════\n" +
                    $"ФИО: {_currentAdmin.LastName} {_currentAdmin.FirstName}\n" +
                    $"Email: {_currentAdmin.Email}\n" +
                    $"Роль: {adminRoleName}\n" +
                    $"Филиал: {adminBranchName}";
            }

            // Автоматически заполняем тему письма
            textBoxSubject.Text = $"Ответ на заявку №{_application.Id} от {DateTime.Now:dd.MM.yyyy}";
        }


        private void FormReplyToApplication_Load(object sender, EventArgs e)
        {

        }

        private void buttonSend_Click(object sender, EventArgs e)
        {

            // Проверяем, что текст ответа не пустой
            if (string.IsNullOrWhiteSpace(textBoxResponse.Text))
            {
                MessageBox.Show("Введите текст ответа!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxResponse.Focus();
                return;
            }

            try
            {
                using (Model1 model = new Model1())
                {
                    // Находим пользователя (получателя)
                    var user = model.Users.Find(_application.UserId);

                    // Проверяем, что у пользователя есть email
                    if (user == null || string.IsNullOrEmpty(user.Email))
                    {
                        MessageBox.Show("У пользователя не указан email!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Формируем HTML-письмо
                    string body = $@"
                        <html>
                        <head>
                            <style>
                                body {{ font-family: 'Segoe UI', Arial, sans-serif; }}
                                .header {{ background: #3498db; color: white; padding: 15px; }}
                                .details {{ background: #f5f5f5; padding: 15px; margin: 15px 0; }}
                                .response {{ background: #e8f4fd; padding: 15px; border-left: 4px solid #3498db; }}
                            </style>
                        </head>
                        <body>
                            <div class='header'>
                                <h2>Техническая поддержка</h2>
                            </div>
                            
                            <p>Здравствуйте, <strong>{user.LastName} {user.FirstName}</strong>!</p>
                            
                            <p>Ваша заявка №{_application.Id} была рассмотрена.</p>
                            
                            <div class='details'>
                                <h3>Детали заявки:</h3>
                                <p>
                                    <b>Кабинет:</b> {_application.RoomNumber}<br/>
                                    <b>Категория:</b> {GetCategoryName(model, _application.CategoryId)}<br/>
                                    <b>Критичность:</b> {GetSeverityName(model, _application.SeverityId)}<br/>
                                    <b>Описание:</b> {_application.Description}
                                </p>
                            </div>
                            
                            <div class='response'>
                                <h3>Ответ:</h3>
                                <p>{textBoxResponse.Text}</p>
                            </div>
                            
                            <p>
                                <b>Ответил:</b> {_currentAdmin.LastName} {_currentAdmin.FirstName}<br/>
                                <b>Email:</b> {_currentAdmin.Email}
                            </p>
                            
                            <hr/>
                            <small>© Служба технической поддержки</small>
                        </body>
                        </html>";

                    // ОТПРАВЛЯЕМ ПИСЬМО
                    EmailSender.Send(
                        _smtpServer,                              // SMTP сервер
                        _currentAdmin.Email,                      // От кого (администратор)
                        _currentAdmin.LastName + " " + _currentAdmin.FirstName, // Имя отправителя
                        _fromPassword,                            // Пароль
                        user.Email,                               // Кому (пользователь)
                        user.LastName + " " + user.FirstName,     // Имя получателя
                        textBoxSubject.Text,                      // Тема
                        body                                      // Тело письма
                    );

                    // Обновляем статус заявки
                    _application.Status = "Resolved";
                   // _application.UpdatedAt = DateTime.Now;
                    model.SaveChanges();

                    // Сообщаем об успехе
                    MessageBox.Show($"Письмо отправлено успешно!\n\nКому: {user.Email}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Закрываем форму
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при отправке: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        /// <summary>Получает название категории по ID</summary>
        private string GetCategoryName(Model1 model, int categoryId)
        {
            var category = model.ProblemCategories.Find(categoryId);
            return category?.CategoryName ?? "Не указана";
        }

        /// <summary>Получает название критичности по ID</summary>
        private string GetSeverityName(Model1 model, int severityId)
        {
            var severity = model.ProblemSeverities.Find(severityId);
            return severity?.SeverityName ?? "Не указана";
        }

        /// <summary>Получает название роли по ID</summary>
        private string GetRoleName(Model1 model, int roleId)
        {
            var role = model.Roles.Find(roleId);
            return role?.RoleName ?? "Не указана";
        }

        /// <summary>Получает название филиала по ID</summary>
        private string GetBranchName(Model1 model, int branchId)
        {
            var branch = model.Branches.Find(branchId);
            return branch?.BranchName ?? "Не указана";
        }
    }
}



    
    

