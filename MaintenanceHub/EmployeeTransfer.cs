using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace MaintenanceHub
{
    public partial class EmployeeTransfer : Form
    {
        private SQLiteConnection connection;

        public EmployeeTransfer(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection;
            InitializeEmployeeTransfer();
            LoadEmployeeList();  // Заполняем выпадающий список сотрудников
        }

        private void InitializeEmployeeTransfer()
        {
            // Настройка DataGridView с записями перемещений
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            LoadTransferRegister();

            // Заполнение комбобоксов:
            // Выпадающий список для нового подразделения
            comboBoxNewDepartment.Items.AddRange(new string[] { "Отдел продаж", "Отдел разработки", "Отдел производства", "Отдел кадров" });
            comboBoxNewDepartment.SelectedIndex = 0;
            // Режим формы – регистрационный / корректировочный
            comboBoxFormType.Items.AddRange(new string[] { "Регистрационный", "Корректировочный" });
            comboBoxFormType.SelectedIndex = 0;
        }

        /// <summary>
        /// Загружает список сотрудников из таблицы Workers в comboBoxWorker.
        /// Отображаются ФИО, а значение (ValueMember) – WorkerID.
        /// </summary>
        private void LoadEmployeeList()
        {
            DataTable dt = new DataTable();
            string query = "SELECT WorkerID, FullName FROM Workers";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }
            comboBoxWorker.DataSource = dt;
            comboBoxWorker.DisplayMember = "FullName";
            comboBoxWorker.ValueMember = "WorkerID";
        }

        /// <summary>
        /// Загружает список записей о перемещениях сотрудников
        /// из таблицы EmployeeTransfers (с присоединением Workers для ФИО).
        /// </summary>
        private void LoadTransferRegister()
        {
            DataTable dataTable = new DataTable();
            string query = @"
                SELECT et.WorkerID, w.FullName, et.CurrentDepartment, et.NewDepartment, et.TransferDate, et.Reason, et.Comments
                FROM EmployeeTransfers et
                JOIN Workers w ON et.WorkerID = w.WorkerID";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.SelectCommand = command;
                    adapter.Fill(dataTable);
                }
            }

            dataGridView1.DataSource = dataTable;
            dataGridView1.Refresh();
            dataGridView1.AutoResizeColumns();

            // Устанавливаем заголовки столбцов на русском языке
            if (dataGridView1.Columns.Contains("WorkerID"))
                dataGridView1.Columns["WorkerID"].HeaderText = "ID Рабочего";
            if (dataGridView1.Columns.Contains("FullName"))
                dataGridView1.Columns["FullName"].HeaderText = "ФИО";
            if (dataGridView1.Columns.Contains("CurrentDepartment"))
                dataGridView1.Columns["CurrentDepartment"].HeaderText = "Текущий отдел";
            if (dataGridView1.Columns.Contains("NewDepartment"))
                dataGridView1.Columns["NewDepartment"].HeaderText = "Новый отдел";
            if (dataGridView1.Columns.Contains("TransferDate"))
                dataGridView1.Columns["TransferDate"].HeaderText = "Дата перемещения";
            if (dataGridView1.Columns.Contains("Reason"))
                dataGridView1.Columns["Reason"].HeaderText = "Причина";
            if (dataGridView1.Columns.Contains("Comments"))
                dataGridView1.Columns["Comments"].HeaderText = "Комментарии";
        }

        /// <summary>
        /// Фильтрует записи DataGridView по введённой строке. Осуществляет поиск по всеми столбцам.
        /// </summary>
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                return;
            }
            string filter = string.Format("CONVERT(WorkerID, 'System.String') LIKE '%{0}%' OR " +
                                          "FullName LIKE '%{0}%' OR " +
                                          "CurrentDepartment LIKE '%{0}%' OR " +
                                          "NewDepartment LIKE '%{0}%' OR " +
                                          "CONVERT(TransferDate, 'System.String') LIKE '%{0}%' OR " +
                                          "Reason LIKE '%{0}%' OR " +
                                          "Comments LIKE '%{0}%'",
                                          searchText.Replace("'", "''"));
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        /// <summary>
        /// Обработчик кнопки "Принять"/"Сохранить". Выполняется регистрация либо обновление перемещения.
        /// Теперь используется comboBoxWorker для выбора сотрудника.
        /// </summary>
        private void buttonAccept_Click(object sender, EventArgs e)
        {
            if (comboBoxWorker.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника.");
                return;
            }

            string mode = comboBoxFormType.SelectedItem.ToString();
            int workerID = Convert.ToInt32(comboBoxWorker.SelectedValue);
            string newDepartment = comboBoxNewDepartment.SelectedItem.ToString();
            DateTime transferDate = dateTimePickerTransferDate.Value;
            string reason = richTextBoxReason.Text;
            string comments = richTextBoxComments.Text;

            if (mode == "Регистрационный")
                RegisterTransfer(workerID, newDepartment, transferDate, reason, comments);
            else if (mode == "Корректировочный")
                UpdateTransfer(workerID, newDepartment, transferDate, reason, comments);

            LoadTransferRegister();
        }

        /// <summary>
        /// Регистрирует новое перемещение сотрудника.
        /// Перед вставкой записи берется текущий отдел сотрудника из таблицы Workers.
        /// После регистрации обновляется и сам отдел сотрудника.
        /// </summary>
        private void RegisterTransfer(int workerID, string newDepartment, DateTime transferDate, string reason, string comments)
        {
            string insertQuery = @"
                INSERT INTO EmployeeTransfers (WorkerID, CurrentDepartment, NewDepartment, TransferDate, Reason, Comments)
                VALUES (@WorkerID, @CurrentDepartment, @NewDepartment, @TransferDate, @Reason, @Comments)";
            using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                command.Parameters.AddWithValue("@CurrentDepartment", GetCurrentDepartment(workerID));
                command.Parameters.AddWithValue("@NewDepartment", newDepartment);
                command.Parameters.AddWithValue("@TransferDate", transferDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@Reason", reason);
                command.Parameters.AddWithValue("@Comments", comments);
                command.ExecuteNonQuery();
            }
            UpdateWorkerDepartment(workerID, newDepartment);
        }

        /// <summary>
        /// Обновляет существующую запись перемещения сотрудника по его WorkerID.
        /// </summary>
        private void UpdateTransfer(int workerID, string newDepartment, DateTime transferDate, string reason, string comments)
        {
            string updateQuery = @"
                UPDATE EmployeeTransfers
                SET CurrentDepartment = @CurrentDepartment, NewDepartment = @NewDepartment,
                    TransferDate = @TransferDate, Reason = @Reason, Comments = @Comments
                WHERE WorkerID = @WorkerID";
            using (SQLiteCommand command = new SQLiteCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                command.Parameters.AddWithValue("@CurrentDepartment", GetCurrentDepartment(workerID));
                command.Parameters.AddWithValue("@NewDepartment", newDepartment);
                command.Parameters.AddWithValue("@TransferDate", transferDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@Reason", reason);
                command.Parameters.AddWithValue("@Comments", comments);
                command.ExecuteNonQuery();
            }
            UpdateWorkerDepartment(workerID, newDepartment);
        }

        /// <summary>
        /// Обновляет отдел сотрудника в таблице Workers с помощью смены значения поля Department.
        /// </summary>
        private void UpdateWorkerDepartment(int workerID, string newDepartment)
        {
            string updateWorkerQuery = @"
                UPDATE Workers
                SET Department = @NewDepartment
                WHERE WorkerID = @WorkerID";
            using (SQLiteCommand command = new SQLiteCommand(updateWorkerQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                command.Parameters.AddWithValue("@NewDepartment", newDepartment);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Возвращает текущий отдел сотрудника по его WorkerID.
        /// </summary>
        private string GetCurrentDepartment(int workerID)
        {
            string query = "SELECT Department FROM Workers WHERE WorkerID = @WorkerID";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                return command.ExecuteScalar()?.ToString();
            }
        }

        /// <summary>
        /// Обработчик кнопки "Удалить". Удаляет все записи перемещений для выбранного сотрудника (из comboBoxWorker).
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (comboBoxWorker.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для удаления записи о перемещении.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int workerID = Convert.ToInt32(comboBoxWorker.SelectedValue);

            // Проверяем наличие записи в EmployeeTransfers для данного сотрудника
            string selectQuery = "SELECT COUNT(*) FROM EmployeeTransfers WHERE WorkerID = @WorkerID";
            using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                int count = Convert.ToInt32(command.ExecuteScalar());
                if (count == 0)
                {
                    MessageBox.Show("Запись о перемещении для выбранного сотрудника не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Удаляем записи для данного сотрудника
            string deleteQuery = "DELETE FROM EmployeeTransfers WHERE WorkerID = @WorkerID";
            using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                    MessageBox.Show("Запись(и) о перемещении успешно удалены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Ошибка при удалении записи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadTransferRegister();
        }
    }
}
