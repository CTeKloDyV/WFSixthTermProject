using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using ClosedXML.Excel;
namespace MaintenanceHub
{
    public partial class WorkerList : Form
    {
        private SQLiteConnection connection;

        public WorkerList(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection; // Инициализация соединения переданного в конструктор
            InitializeWorkerList();
        }

        private void InitializeWorkerList()
        {
            // Заполнение комбобоксов
            comboBoxPosition.Items.AddRange(new string[] { "Менеджер", "Инженер", "Техник", "Администратор" });
            comboBoxDepartment.Items.AddRange(new string[] { "Отдел продаж", "Отдел разработки", "Отдел производства", "Отдел кадров" });
            comboBoxStatus.Items.AddRange(new string[] { "Работает", "Уволен", "В отпуске", "На больничном" });
            comboBox4.Items.AddRange(new string[] { "Регистрационный", "Корректировочный" });
            comboBox4.SelectedIndex = 0; // По умолчанию выбираем регистрационный режим

            // Загрузка данных в DataGridView при открытии формы
            LoadWorkersDataGrid();
        }

        private void LoadWorkersDataGrid()
        {
            DataTable dataTable = new DataTable();
            string query = "SELECT * FROM Workers";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            dataGridView1.DataSource = dataTable;
            dataGridView1.Refresh();
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Установка заголовков столбцов на русском языке
            if (dataGridView1.Columns.Contains("WorkerID"))
                dataGridView1.Columns["WorkerID"].HeaderText = "ID Сотрудника";
            if (dataGridView1.Columns.Contains("FullName"))
                dataGridView1.Columns["FullName"].HeaderText = "ФИО";
            if (dataGridView1.Columns.Contains("Position"))
                dataGridView1.Columns["Position"].HeaderText = "Должность";
            if (dataGridView1.Columns.Contains("Department"))
                dataGridView1.Columns["Department"].HeaderText = "Отдел";
            if (dataGridView1.Columns.Contains("HireDate"))
                dataGridView1.Columns["HireDate"].HeaderText = "Дата приема на работу";
            if (dataGridView1.Columns.Contains("BirthDate"))
                dataGridView1.Columns["BirthDate"].HeaderText = "Дата рождения";
            if (dataGridView1.Columns.Contains("Status"))
                dataGridView1.Columns["Status"].HeaderText = "Статус";
            if (dataGridView1.Columns.Contains("ContactInfo"))
                dataGridView1.Columns["ContactInfo"].HeaderText = "Контактная информация";
        }

        private void buttonAccept_Click(object sender, EventArgs e)
        {
            string mode = comboBox4.SelectedItem.ToString();
            int workerID = Convert.ToInt32(textBoxID.Text);
            string fullName = textBoxFullName.Text;
            string position = comboBoxPosition.SelectedItem.ToString();
            string department = comboBoxDepartment.SelectedItem.ToString();
            string status = comboBoxStatus.SelectedItem.ToString();
            DateTime hireDate = dateTimePickerHireDate.Value;
            DateTime birthDate = dateTimePicker2.Value;
            string contactInfo = textBoxContactInfo.Text;

            if (mode == "Регистрационный")
            {
                // Регистрация нового сотрудника
                RegisterWorker(workerID, fullName, position, department, status, hireDate, birthDate, contactInfo);
            }
            else if (mode == "Корректировочный")
            {
                // Обновление информации о существующем сотруднике по его ID
                UpdateWorker(workerID, fullName, position, department, status, hireDate, birthDate, contactInfo);
            }

            // Перезагрузка данных в DataGridView
            LoadWorkersDataGrid();
        }

        private void RegisterWorker(int workerID, string fullName, string position, string department, string status, DateTime hireDate, DateTime birthDate, string contactInfo)
        {
            // Вставка новой записи в таблицу Workers
            string insertQuery = @"
                INSERT INTO Workers (WorkerID, FullName, Position, Department, HireDate, BirthDate, Status, ContactInfo)
                VALUES (@WorkerID, @FullName, @Position, @Department, @HireDate, @BirthDate, @Status, @ContactInfo)";

            using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@Position", position);
                command.Parameters.AddWithValue("@Department", department);
                command.Parameters.AddWithValue("@HireDate", hireDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@BirthDate", birthDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@Status", status);
                command.Parameters.AddWithValue("@ContactInfo", contactInfo);
                command.ExecuteNonQuery();
            }
        }

        private void UpdateWorker(int workerID, string fullName, string position, string department, string status, DateTime hireDate, DateTime birthDate, string contactInfo)
        {
            // Обновление записи в таблице Workers
            string updateQuery = @"
                UPDATE Workers
                SET FullName = @FullName, Position = @Position, Department = @Department, Status = @Status,
                    HireDate = @HireDate, BirthDate = @BirthDate, ContactInfo = @ContactInfo
                WHERE WorkerID = @WorkerID";

            using (SQLiteCommand command = new SQLiteCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@WorkerID", workerID);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@Position", position);
                command.Parameters.AddWithValue("@Department", department);
                command.Parameters.AddWithValue("@HireDate", hireDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@BirthDate", birthDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@Status", status);
                command.Parameters.AddWithValue("@ContactInfo", contactInfo);
                command.ExecuteNonQuery();
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что выбран тип бланка "Корректировочный"
            if (comboBox4.SelectedItem == null || comboBox4.SelectedItem.ToString() != "Корректировочный")
            {
                MessageBox.Show("Данные можно подгружать только при выбранном типе бланка 'Корректировочный'.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, что выбрана валидная строка
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Получаем текущую строку
                    DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                    // Подгружаем данные из строки в поля
                    textBoxID.Text = selectedRow.Cells["WorkerID"].Value?.ToString() ?? string.Empty;
                    textBoxID.ForeColor = SystemColors.WindowText;

                    textBoxFullName.Text = selectedRow.Cells["FullName"].Value?.ToString() ?? string.Empty;
                    textBoxFullName.ForeColor = SystemColors.WindowText;

                    comboBoxPosition.SelectedItem = selectedRow.Cells["Position"].Value?.ToString();
                    comboBoxDepartment.SelectedItem = selectedRow.Cells["Department"].Value?.ToString();
                    comboBoxStatus.SelectedItem = selectedRow.Cells["Status"].Value?.ToString();

                    if (DateTime.TryParse(selectedRow.Cells["HireDate"].Value?.ToString(), out DateTime hireDate))
                        dateTimePickerHireDate.Value = hireDate;
                    else
                        dateTimePickerHireDate.Value = DateTime.Now;

                    if (DateTime.TryParse(selectedRow.Cells["BirthDate"].Value?.ToString(), out DateTime birthDate))
                        dateTimePicker2.Value = birthDate;
                    else
                        dateTimePicker2.Value = DateTime.Now;

                    textBoxContactInfo.Text = selectedRow.Cells["ContactInfo"].Value?.ToString() ?? string.Empty;
                    textBoxContactInfo.ForeColor = SystemColors.WindowText;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при подгрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Проверяем, что выбран тип бланка "Корректировочный"
            if (comboBox4.SelectedItem == null || comboBox4.SelectedItem.ToString() != "Корректировочный")
            {
                MessageBox.Show("Удаление возможно только при выбранном типе бланка 'Корректировочный'.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, введен ли ID сотрудника
            if (string.IsNullOrWhiteSpace(textBoxID.Text))
            {
                MessageBox.Show("Пожалуйста, выберите строку или введите ID сотрудника для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Преобразование WorkerID в числовое значение
            if (!int.TryParse(textBoxID.Text, out int workerID))
            {
                MessageBox.Show("Пожалуйста, введите корректный ID сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Проверка существования записи с указанным WorkerID
                string selectQuery = "SELECT COUNT(*) FROM Workers WHERE WorkerID = @WorkerID";

                using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@WorkerID", workerID);
                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show("Сотрудник с указанным ID не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Удаление записи из таблицы
                string deleteQuery = "DELETE FROM Workers WHERE WorkerID = @WorkerID";

                using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@WorkerID", workerID);
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Сотрудник успешно удален.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Произошла ошибка при удалении сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Перезагрузка данных в DataGridView
                LoadWorkersDataGrid();

                // Очистка полей
                textBoxID.Clear();
                textBoxFullName.Clear();
                textBoxContactInfo.Clear();
                comboBoxPosition.SelectedIndex = 0;
                comboBoxDepartment.SelectedIndex = 0;
                comboBoxStatus.SelectedIndex = 0;
                comboBox4.SelectedIndex = 0;
                dateTimePickerHireDate.Value = DateTime.Now;
                dateTimePicker2.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (comboBox4.SelectedItem == null)
            {
                return;
            }

            string searchText = textBoxSearch.Text.Trim(); // Получаем введенный текст

            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Если текст поиска пустой, показываем все строки
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                return;
            }

            // Создаем фильтр: ищем подстроку в каждом столбце
            string filter = string.Format(
                "CONVERT(WorkerID, 'System.String') LIKE '%{0}%' OR " +
                "FullName LIKE '%{0}%' OR " +
                "Position LIKE '%{0}%' OR " +
                "Department LIKE '%{0}%' OR " +
                "CONVERT(HireDate, 'System.String') LIKE '%{0}%' OR " +
                "CONVERT(BirthDate, 'System.String') LIKE '%{0}%' OR " +
                "Status LIKE '%{0}%' OR " +
                "ContactInfo LIKE '%{0}%'",
                searchText.Replace("'", "''")); // Экранирование одинарной кавычки

            // Устанавливаем фильтр для DefaultView
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = filter;
        }
        private void ExportWorkersToExcel()
        {
            // Получаем данные о сотрудниках из базы
            DataTable dtWorkers = new DataTable();
            string query = "SELECT WorkerID, FullName, Position, Department, HireDate, BirthDate, Status, ContactInfo FROM Workers";

            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
            {
                adapter.Fill(dtWorkers);
            }

            if (dtWorkers.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаем книгу Excel и рабочий лист
            using (XLWorkbook workbook = new XLWorkbook())
            {
                // Создаем рабочий лист с названием "Список сотрудников"
                IXLWorksheet ws = workbook.Worksheets.Add("Список сотрудников");

                // Добавляем шапку листа (первая строка) с объединением ячеек по количеству столбцов
                string headerText = $"MaintenanceHub(Мастерская) - {DateTime.Now:dd.MM.yyyy}";
                ws.Cell(1, 1).Value = headerText;
                ws.Range(1, 1, 1, dtWorkers.Columns.Count).Merge();
                ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(1, 1).Style.Font.SetBold();
                ws.Cell(1, 1).Style.Font.FontSize = 14;

                // Вставляем данные DataTable начиная со строки 2. Вызов InsertTable создаёт таблицу с заголовками (строка 2) и данными (начиная со строки 3)
                var table = ws.Cell(2, 1).InsertTable(dtWorkers, "Workers", true);
                table.Theme = XLTableTheme.TableStyleMedium2;

                // Словарь для замены английских имён столбцов на русские
                var headerMapping = new Dictionary<string, string>()
        {
            { "WorkerID", "ID сотрудника" },
            { "FullName", "ФИО" },
            { "Position", "Должность" },
            { "Department", "Отдел" },
            { "HireDate", "Дата приема" },
            { "BirthDate", "Дата рождения" },
            { "Status", "Статус" },
            { "ContactInfo", "Контактная информация" }
        };

                // Обновляем заголовки в строке 2 согласно маппингу
                for (int i = 0; i < dtWorkers.Columns.Count; i++)
                {
                    string originalName = dtWorkers.Columns[i].ColumnName;
                    if (headerMapping.ContainsKey(originalName))
                    {
                        ws.Cell(2, i + 1).Value = headerMapping[originalName];
                    }
                }

                // Автоподбор ширины столбцов
                ws.Columns().AdjustToContents();

                // Открываем диалог для сохранения Excel-файла
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
                    sfd.FileName = $"Workers_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Экспорт сотрудников успешно завершен!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ExportWorkersToExcel();
        }

    }
}
