using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;
using ClosedXML.Excel;
namespace MaintenanceHub
{
    public partial class InventoryForm : Form
    {
        private SQLiteConnection connection;

        public InventoryForm(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            InitializeTextBoxHints();
            connection = existingConnection;
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Настройка comboBox2 для выбора типа бланка
            comboBox2.Items.AddRange(new string[] { "Регистрационный", "Корректировочный" });
            comboBox2.SelectedIndex = 0;

            // Настройка comboBox1 для выбора подразделения
            comboBox1.Items.AddRange(new string[] { "Отдел продаж", "Отдел разработки", "Отдел производства", "Отдел кадров" });
            comboBox1.SelectedIndex = 0;

            // Загрузка данных в dataGridView1
            LoadDataGrid();
        }

        private void InitializeTextBoxHints()
        {
            // Установка примеров корректных записей и подключение событий Enter и Leave
            SetTextBoxHint(textBox1, "Пример: 12345");
            SetTextBoxHint(textBox2, "Пример: Насос");
            SetTextBoxHint(textBox3, "Пример: Модель ABC");
        }

        private void SetTextBoxHint(TextBox textBox, string hint)
        {
            textBox.Tag = hint;
            textBox.Text = hint;
            textBox.ForeColor = SystemColors.GrayText;

            textBox.Enter += new EventHandler(textBox_Enter);
            textBox.Leave += new EventHandler(textBox_Leave);
        }

        private void textBox_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && textBox.Tag != null && textBox.Text == textBox.Tag.ToString())
            {
                textBox.Text = "";
                textBox.ForeColor = SystemColors.WindowText;
            }
        }
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim(); // Получаем введенный текст

            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Если текст поиска пустой, показываем все строки
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                return;
            }

            // Создаем фильтр: ищем подстроку в каждом столбце
            string filter = string.Format("CONVERT(InventoryID, 'System.String') LIKE '%{0}%' OR " +
                                          "EquipmentName LIKE '%{0}%' OR " +
                                          "ModelNumber LIKE '%{0}%' OR " +
                                          "Location LIKE '%{0}%' OR " +
                                          "CONVERT(Quantity, 'System.String') LIKE '%{0}%' OR " +
                                          "Status LIKE '%{0}%' OR " +
                                          "CONVERT(LastMaintenanceDate, 'System.String') LIKE '%{0}%'",
                                          searchText.Replace("'", "''")); // Учитываем экранирование одинарной кавычки

            // Устанавливаем фильтр для DefaultView
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = filter;
        }



        private void textBox_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = textBox.Tag.ToString();
                textBox.ForeColor = SystemColors.GrayText;
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что выбран тип бланка "Корректировочный"
            if (comboBox2.SelectedItem == null || comboBox2.SelectedItem.ToString() != "Корректировочный")
            {
                MessageBox.Show("Подгрузка данных возможна только при выбранном типе бланка 'Корректировочный'.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, что выбрана валидная строка
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Получаем текущую строку
                    DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                    // Заполняем поля данными из строки и сбрасываем цвет текста на черный
                    textBox1.Text = selectedRow.Cells["InventoryID"].Value?.ToString() ?? string.Empty;
                    textBox1.ForeColor = SystemColors.WindowText;

                    textBox2.Text = selectedRow.Cells["EquipmentName"].Value?.ToString() ?? string.Empty;
                    textBox2.ForeColor = SystemColors.WindowText;

                    textBox3.Text = selectedRow.Cells["ModelNumber"].Value?.ToString() ?? string.Empty;
                    textBox3.ForeColor = SystemColors.WindowText;

                    // Устанавливаем выбранное значение в ComboBox для расположения
                    string location = selectedRow.Cells["Location"].Value?.ToString();
                    if (comboBox1.Items.Contains(location))
                    {
                        comboBox1.SelectedItem = location;
                    }
                    else
                    {
                        comboBox1.SelectedIndex = 0; // Установим первый элемент по умолчанию, если значение не найдено
                    }

                    // Устанавливаем количество
                    if (decimal.TryParse(selectedRow.Cells["Quantity"].Value?.ToString(), out decimal quantity))
                    {
                        numericUpDown1.Value = quantity > numericUpDown1.Maximum ? numericUpDown1.Maximum : quantity; // Убедимся, что значение в пределах допустимого диапазона
                    }
                    else
                    {
                        numericUpDown1.Value = 1; // Установим значение по умолчанию, если данные некорректны
                    }

                    // Устанавливаем дату последнего обслуживания
                    if (DateTime.TryParse(selectedRow.Cells["LastMaintenanceDate"].Value?.ToString(), out DateTime date))
                    {
                        dateTimePicker1.Value = date;
                    }
                    else
                    {
                        dateTimePicker1.Value = DateTime.Now; // Устанавливаем текущую дату, если данные некорректны
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при подгрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void LoadDataGrid()
        {
            DataTable dataTable = new DataTable();
            string query = "SELECT * FROM EquipmentInventory";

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
            dataGridView1.Columns["InventoryID"].HeaderText = "Инвентарный номер";
            dataGridView1.Columns["EquipmentName"].HeaderText = "Название оборудования";
            dataGridView1.Columns["ModelNumber"].HeaderText = "Номер модели";
            dataGridView1.Columns["Location"].HeaderText = "Расположение";
            dataGridView1.Columns["Quantity"].HeaderText = "Количество";
            dataGridView1.Columns["Status"].HeaderText = "Статус";
            dataGridView1.Columns["LastMaintenanceDate"].HeaderText = "Дата последнего обслуживания";
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверка пустых полей
            if (IsFieldEmpty(textBox1, "Пример: 12345") ||
                IsFieldEmpty(textBox2, "Пример: Насос") ||
                IsFieldEmpty(textBox3, "Пример: Модель ABC") ||
                comboBox1.SelectedItem == null ||
                comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            try
            {
                // Преобразование InventoryID в числовое значение
                int inventoryNumber;
                if (!int.TryParse(textBox1.Text, out inventoryNumber))
                {
                    MessageBox.Show("Пожалуйста, введите корректный инвентарный номер.");
                    return;
                }

                string partName = textBox2.Text;
                string model = textBox3.Text;
                DateTime manufactureDate = dateTimePicker1.Value;
                string department = comboBox1.SelectedItem.ToString();
                string blankType = comboBox2.SelectedItem.ToString();
                int quantity = (int)numericUpDown1.Value; // Выбранное количество

                if (blankType == "Регистрационный")
                {
                    // Проверка существования детали с такими же данными
                    string selectQuery = @"
                SELECT InventoryID, Quantity FROM EquipmentInventory 
                WHERE EquipmentName = @EquipmentName AND ModelNumber = @ModelNumber AND LastMaintenanceDate = @LastMaintenanceDate";

                    using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@EquipmentName", partName);
                        command.Parameters.AddWithValue("@ModelNumber", model);
                        command.Parameters.AddWithValue("@LastMaintenanceDate", manufactureDate.ToString("yyyy-MM-dd"));

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Деталь уже существует
                                int existingInventoryID = reader.GetInt32(0);
                                int existingQuantity = reader.GetInt32(1);

                                DialogResult dialogResult = MessageBox.Show("Деталь уже существует. Хотите изменить количество зарегистрированных деталей?", "Деталь существует", MessageBoxButtons.YesNo);
                                if (dialogResult == DialogResult.Yes)
                                {
                                    // Изменение количества
                                    string updateQuery = @"
                                UPDATE EquipmentInventory
                                SET Quantity = @Quantity
                                WHERE InventoryID = @InventoryID";

                                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                                    {
                                        updateCommand.Parameters.AddWithValue("@Quantity", existingQuantity + quantity);
                                        updateCommand.Parameters.AddWithValue("@InventoryID", existingInventoryID);
                                        updateCommand.ExecuteNonQuery();
                                    }

                                    MessageBox.Show("Количество деталей успешно обновлено.");
                                    return;
                                }
                                else
                                {
                                    // Получение следующего доступного InventoryID
                                    inventoryNumber = GetNextAvailableInventoryID(existingInventoryID + 1);
                                }
                            }
                            else
                            {
                                // Получение следующего доступного InventoryID
                                inventoryNumber = GetNextAvailableInventoryID(inventoryNumber);
                            }
                        }
                    }

                    // Вставка данных в таблицу EquipmentInventory
                    string insertQuery = @"
                INSERT INTO EquipmentInventory (InventoryID, EquipmentName, ModelNumber, Location, Quantity, Status, LastMaintenanceDate)
                VALUES (@InventoryID, @EquipmentName, @ModelNumber, @Location, @Quantity, @Status, @LastMaintenanceDate)";

                    using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@InventoryID", inventoryNumber);
                        command.Parameters.AddWithValue("@EquipmentName", partName);
                        command.Parameters.AddWithValue("@ModelNumber", model);
                        command.Parameters.AddWithValue("@Location", department);
                        command.Parameters.AddWithValue("@Quantity", quantity); // Количество вводится через numericUpDown1
                        command.Parameters.AddWithValue("@Status", blankType);
                        command.Parameters.AddWithValue("@LastMaintenanceDate", manufactureDate.ToString("yyyy-MM-dd"));

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Новая деталь успешно добавлена.");
                }
                else if (blankType == "Корректировочный")
                {
                    // Проверка наличия текущего количества деталей
                    string selectQuery = "SELECT Quantity FROM EquipmentInventory WHERE InventoryID = @InventoryID";
                    int currentQuantity;

                    using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@InventoryID", inventoryNumber);
                        object result = command.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Деталь с указанным инвентарным номером не найдена.");
                            return;
                        }
                        currentQuantity = Convert.ToInt32(result);
                    }

                    // Обновление текущих данных с изменением количества
                    string updateQuery = @"
                UPDATE EquipmentInventory
                SET EquipmentName = @EquipmentName, ModelNumber = @ModelNumber, Location = @Location, Quantity = @Quantity, Status = @Status, LastMaintenanceDate = @LastMaintenanceDate
                WHERE InventoryID = @InventoryID";

                    using (SQLiteCommand command = new SQLiteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@InventoryID", inventoryNumber);
                        command.Parameters.AddWithValue("@EquipmentName", partName);
                        command.Parameters.AddWithValue("@ModelNumber", model);
                        command.Parameters.AddWithValue("@Location", department);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@Status", blankType);
                        command.Parameters.AddWithValue("@LastMaintenanceDate", manufactureDate.ToString("yyyy-MM-dd"));

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Деталь успешно обновлена.");
                        }
                        else
                        {
                            DialogResult dialogResult = MessageBox.Show("Некоторые данные введены неверно. Хотите ли вы внести изменения и добавить новое поле?", "Ошибка", MessageBoxButtons.YesNo);
                            if (dialogResult == DialogResult.Yes)
                            {
                                int newInventoryNumber = GetNextAvailableInventoryID(inventoryNumber + 1);

                                // Вставка новых данных с новым InventoryID
                                string insertQuery = @"
                            INSERT INTO EquipmentInventory (InventoryID, EquipmentName, ModelNumber, Location, Quantity, Status, LastMaintenanceDate)
                            VALUES (@NewInventoryID, @EquipmentName, @ModelNumber, @Location, @Quantity, @Status, @LastMaintenanceDate)";

                                using (SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@NewInventoryID", newInventoryNumber);
                                    insertCommand.Parameters.AddWithValue("@EquipmentName", partName);
                                    insertCommand.Parameters.AddWithValue("@ModelNumber", model);
                                    insertCommand.Parameters.AddWithValue("@Location", department);
                                    insertCommand.Parameters.AddWithValue("@Quantity", quantity);
                                    insertCommand.Parameters.AddWithValue("@Status", blankType);
                                    insertCommand.Parameters.AddWithValue("@LastMaintenanceDate", manufactureDate.ToString("yyyy-MM-dd"));
                                    insertCommand.ExecuteNonQuery();
                                }

                                MessageBox.Show("Новая деталь успешно добавлена.");
                            }
                        }
                    }
                }

                // Обновление dataGridView1 после сохранения
                LoadDataGrid();

                // Очистка полей
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 0;
                dateTimePicker1.Value = DateTime.Now;
                numericUpDown1.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            try
            {
                // Укажите пути для сохранения файлов
                string excelFilePath = "InventoryData.xlsx";
                string wordFilePath = "InventoryData.docx";

                // Экспорт в Excel
                ExportDataGridViewToExcel(dataGridView1, excelFilePath);

                // Экспорт в Word
                ExportDataGridViewToWord(dataGridView1, wordFilePath);

                MessageBox.Show("Данные успешно экспортированы.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта данных: {ex.Message}");
            }
        }

        private void ExportDataGridViewToExcel(DataGridView dataGridView, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Inventory Data");

                // Добавление шапки с датой экспорта
                worksheet.Cell(1, 1).Value = $"MaintenanceHub(Мастерская) - {DateTime.Now:dd.MM.yyyy}";
                // Объединяем ячейки в первой строке на всю ширину таблицы
                worksheet.Range(1, 1, 1, dataGridView.Columns.Count).Merge();
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(1, 1).Style.Font.Bold = true;

                // Заголовки столбцов (начинаются со второй строки)
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    worksheet.Cell(2, i + 1).Value = dataGridView.Columns[i].HeaderText;
                    worksheet.Cell(2, i + 1).Style.Font.Bold = true;
                }

                // Данные (начинаются с третьей строки)
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView.Columns.Count; j++)
                    {
                        worksheet.Cell(i + 3, j + 1).Value = dataGridView.Rows[i].Cells[j].Value?.ToString() ?? "";
                    }
                }

                // Автоматическая настройка ширины столбцов по содержимому
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }
            MessageBox.Show("Данные успешно экспортированы в Excel.");
        }

        private void ExportDataGridViewToWord(DataGridView dataGridView, string filePath)
        {
            // Создание экземпляра Word
            var wordApp = new Word.Application();
            var document = wordApp.Documents.Add();

            // Добавление шапки с датой экспорта
            var headerRange = document.Range(0, 0);
            headerRange.Text = $"MaintenanceHub(Мастерская) - {DateTime.Now:dd.MM.yyyy}";
            headerRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
            headerRange.Font.Bold = 1;
            headerRange.InsertParagraphAfter();

            // Создание таблицы: строк = количество данных + 1 строка для заголовков
            int rows = dataGridView.Rows.Count + 1;
            int cols = dataGridView.Columns.Count;
            var table = document.Tables.Add(document.Range(headerRange.End, headerRange.End), rows, cols);
            table.Borders.Enable = 1;

            // Заголовки столбцов таблицы
            for (int i = 0; i < cols; i++)
            {
                table.Cell(1, i + 1).Range.Text = dataGridView.Columns[i].HeaderText;
                table.Cell(1, i + 1).Range.Bold = 1;
            }

            // Заполнение данных таблицы
            for (int i = 0; i < dataGridView.Rows.Count; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    table.Cell(i + 2, j + 1).Range.Text = dataGridView.Rows[i].Cells[j].Value?.ToString() ?? "";
                }
            }

            // Автоматическая настройка ширины столбцов таблицы в Word
            table.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitContent);

            document.SaveAs2(filePath);
            document.Close();
            wordApp.Quit();

            MessageBox.Show("Данные успешно экспортированы в Word.");
        }


        private bool IsFieldEmpty(TextBox textBox, string hint)
        {
            return textBox.Text == hint || string.IsNullOrWhiteSpace(textBox.Text);
        }

        private int GetNextAvailableInventoryID(int startID)
        {
            int nextID = startID;
            while (true)
            {
                string query = "SELECT COUNT(*) FROM EquipmentInventory WHERE InventoryID = @InventoryID";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@InventoryID", nextID);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count == 0)
                    {
                        break;
                    }
                    nextID++;
                }
            }
            return nextID;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Проверяем, выбран ли тип бланка
            if (comboBox2.SelectedItem == null || comboBox2.SelectedItem.ToString() != "Корректировочный")
            {
                MessageBox.Show("Удаление возможно только при выборе типа бланка 'Корректировочный'.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, введен ли InventoryID
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Пожалуйста, введите инвентарный номер для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Преобразование InventoryID в числовое значение
            if (!int.TryParse(textBox1.Text, out int inventoryNumber))
            {
                MessageBox.Show("Пожалуйста, введите корректный инвентарный номер.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Проверка существования записи с указанным InventoryID
                string selectQuery = "SELECT COUNT(*) FROM EquipmentInventory WHERE InventoryID = @InventoryID";

                using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@InventoryID", inventoryNumber);
                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show("Деталь с указанным инвентарным номером не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Удаление записи из таблицы
                string deleteQuery = "DELETE FROM EquipmentInventory WHERE InventoryID = @InventoryID";

                using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@InventoryID", inventoryNumber);
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Деталь успешно удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Произошла ошибка при удалении детали.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Обновление dataGridView1 после удаления
                LoadDataGrid();

                // Очистка поля
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





    }
}
