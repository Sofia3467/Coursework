namespace Coursework
{
    partial class FormViewingApplications
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonBack = new System.Windows.Forms.Button();
            this.buttonAnswer = new System.Windows.Forms.Button();
            this.dataGridViewApplications = new System.Windows.Forms.DataGridView();
            this.labelAdminName = new System.Windows.Forms.Label();
            this.labelBranch = new System.Windows.Forms.Label();
            this.labelCount = new System.Windows.Forms.Label();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.comboBoxSeverity = new System.Windows.Forms.ComboBox();
            this.textBoxRoomNumber = new System.Windows.Forms.TextBox();
            this.buttonFilterByDate = new System.Windows.Forms.Button();
            this.buttonFilterBySeverity = new System.Windows.Forms.Button();
            this.buttonSearchRoom = new System.Windows.Forms.Button();
            this.buttonResetFilters = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewApplications)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonBack
            // 
            this.buttonBack.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonBack.Location = new System.Drawing.Point(12, 12);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(102, 39);
            this.buttonBack.TabIndex = 0;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // buttonAnswer
            // 
            this.buttonAnswer.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAnswer.Location = new System.Drawing.Point(816, 491);
            this.buttonAnswer.Name = "buttonAnswer";
            this.buttonAnswer.Size = new System.Drawing.Size(121, 41);
            this.buttonAnswer.TabIndex = 1;
            this.buttonAnswer.Text = "Ответить";
            this.buttonAnswer.UseVisualStyleBackColor = true;
            this.buttonAnswer.Click += new System.EventHandler(this.buttonAnswer_Click);
            // 
            // dataGridViewApplications
            // 
            this.dataGridViewApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewApplications.Location = new System.Drawing.Point(38, 301);
            this.dataGridViewApplications.Name = "dataGridViewApplications";
            this.dataGridViewApplications.RowHeadersWidth = 51;
            this.dataGridViewApplications.RowTemplate.Height = 24;
            this.dataGridViewApplications.Size = new System.Drawing.Size(888, 171);
            this.dataGridViewApplications.TabIndex = 2;
            this.dataGridViewApplications.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewApplications_CellContentClick_1);
            this.dataGridViewApplications.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewApplications_CellContentClick);
            // 
            // labelAdminName
            // 
            this.labelAdminName.AutoSize = true;
            this.labelAdminName.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAdminName.Location = new System.Drawing.Point(150, 48);
            this.labelAdminName.Name = "labelAdminName";
            this.labelAdminName.Size = new System.Drawing.Size(130, 22);
            this.labelAdminName.TabIndex = 3;
            this.labelAdminName.Text = "Имя Фамилия";
            // 
            // labelBranch
            // 
            this.labelBranch.AutoSize = true;
            this.labelBranch.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBranch.Location = new System.Drawing.Point(411, 48);
            this.labelBranch.Name = "labelBranch";
            this.labelBranch.Size = new System.Drawing.Size(96, 22);
            this.labelBranch.TabIndex = 4;
            this.labelBranch.Text = "Площадка";
            // 
            // labelCount
            // 
            this.labelCount.AutoSize = true;
            this.labelCount.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCount.Location = new System.Drawing.Point(683, 48);
            this.labelCount.Name = "labelCount";
            this.labelCount.Size = new System.Drawing.Size(169, 22);
            this.labelCount.TabIndex = 5;
            this.labelCount.Text = "Количество заявок";
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateTimePickerFrom.Location = new System.Drawing.Point(307, 223);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(200, 30);
            this.dateTimePickerFrom.TabIndex = 6;
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateTimePickerTo.Location = new System.Drawing.Point(307, 255);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(200, 30);
            this.dateTimePickerTo.TabIndex = 7;
            // 
            // comboBoxSeverity
            // 
            this.comboBoxSeverity.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBoxSeverity.FormattingEnabled = true;
            this.comboBoxSeverity.Location = new System.Drawing.Point(307, 181);
            this.comboBoxSeverity.Name = "comboBoxSeverity";
            this.comboBoxSeverity.Size = new System.Drawing.Size(200, 30);
            this.comboBoxSeverity.TabIndex = 8;
            this.comboBoxSeverity.SelectedIndexChanged += new System.EventHandler(this.comboBoxSeverity_SelectedIndexChanged);
            // 
            // textBoxRoomNumber
            // 
            this.textBoxRoomNumber.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxRoomNumber.Location = new System.Drawing.Point(307, 125);
            this.textBoxRoomNumber.Name = "textBoxRoomNumber";
            this.textBoxRoomNumber.Size = new System.Drawing.Size(200, 30);
            this.textBoxRoomNumber.TabIndex = 9;
            this.textBoxRoomNumber.TextChanged += new System.EventHandler(this.textBoxRoomNumber_TextChanged);
            // 
            // buttonFilterByDate
            // 
            this.buttonFilterByDate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonFilterByDate.Location = new System.Drawing.Point(38, 233);
            this.buttonFilterByDate.Name = "buttonFilterByDate";
            this.buttonFilterByDate.Size = new System.Drawing.Size(256, 43);
            this.buttonFilterByDate.TabIndex = 10;
            this.buttonFilterByDate.Text = "Фильтр по дате";
            this.buttonFilterByDate.UseVisualStyleBackColor = true;
            this.buttonFilterByDate.Click += new System.EventHandler(this.buttonFilterByDate_Click);
            // 
            // buttonFilterBySeverity
            // 
            this.buttonFilterBySeverity.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonFilterBySeverity.Location = new System.Drawing.Point(38, 167);
            this.buttonFilterBySeverity.Name = "buttonFilterBySeverity";
            this.buttonFilterBySeverity.Size = new System.Drawing.Size(256, 44);
            this.buttonFilterBySeverity.TabIndex = 11;
            this.buttonFilterBySeverity.Text = "Фильтр по критичности";
            this.buttonFilterBySeverity.UseVisualStyleBackColor = true;
            this.buttonFilterBySeverity.Click += new System.EventHandler(this.buttonFilterBySeverity_Click);
            // 
            // buttonSearchRoom
            // 
            this.buttonSearchRoom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSearchRoom.Location = new System.Drawing.Point(38, 116);
            this.buttonSearchRoom.Name = "buttonSearchRoom";
            this.buttonSearchRoom.Size = new System.Drawing.Size(256, 39);
            this.buttonSearchRoom.TabIndex = 12;
            this.buttonSearchRoom.Text = "Поиск по кабинету";
            this.buttonSearchRoom.UseVisualStyleBackColor = true;
            this.buttonSearchRoom.Click += new System.EventHandler(this.buttonSearchRoom_Click);
            // 
            // buttonResetFilters
            // 
            this.buttonResetFilters.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonResetFilters.Location = new System.Drawing.Point(748, 181);
            this.buttonResetFilters.Name = "buttonResetFilters";
            this.buttonResetFilters.Size = new System.Drawing.Size(178, 48);
            this.buttonResetFilters.TabIndex = 13;
            this.buttonResetFilters.Text = "Сброс фильтров";
            this.buttonResetFilters.UseVisualStyleBackColor = true;
            this.buttonResetFilters.Click += new System.EventHandler(this.buttonResetFilters_Click);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRefresh.Location = new System.Drawing.Point(748, 245);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(178, 40);
            this.buttonRefresh.TabIndex = 14;
            this.buttonRefresh.Text = "Обновить";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(411, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 23);
            this.label1.TabIndex = 15;
            this.label1.Text = "Просмотр заявок";
            // 
            // FormViewingApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(949, 539);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.buttonResetFilters);
            this.Controls.Add(this.buttonSearchRoom);
            this.Controls.Add(this.buttonFilterBySeverity);
            this.Controls.Add(this.buttonFilterByDate);
            this.Controls.Add(this.textBoxRoomNumber);
            this.Controls.Add(this.comboBoxSeverity);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.labelCount);
            this.Controls.Add(this.labelBranch);
            this.Controls.Add(this.labelAdminName);
            this.Controls.Add(this.dataGridViewApplications);
            this.Controls.Add(this.buttonAnswer);
            this.Controls.Add(this.buttonBack);
            this.Name = "FormViewingApplications";
            this.Text = "FormViewingApplications";
            this.Load += new System.EventHandler(this.FormViewingApplications_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewApplications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Button buttonAnswer;
        private System.Windows.Forms.DataGridView dataGridViewApplications;
        private System.Windows.Forms.Label labelAdminName;
        private System.Windows.Forms.Label labelBranch;
        private System.Windows.Forms.Label labelCount;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.ComboBox comboBoxSeverity;
        private System.Windows.Forms.TextBox textBoxRoomNumber;
        private System.Windows.Forms.Button buttonFilterByDate;
        private System.Windows.Forms.Button buttonFilterBySeverity;
        private System.Windows.Forms.Button buttonSearchRoom;
        private System.Windows.Forms.Button buttonResetFilters;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label label1;
    }
}