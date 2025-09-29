using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MaintenanceHub
{
    public partial class SparePartsForm : Form
    {
        private SQLiteConnection connection;

        public SparePartsForm(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection;
            InitializeComboBoxes();
            InitializeTextBoxHints();
            LoadDataGrid();
        }

        #region Инициализация

        private void InitializeComboBoxes()
        {
            // Комбобокс для вида бланка
            comboBox4.Items.AddRange(new string[] { "Регистрационный", "Корректировочный" });
            comboBox4.SelectedIndex = 0;

            // Комбобокс для местоположения на складе
            comboBox1.Items.AddRange(new string[] { "Склад 1", "Склад 2", "Склад 3" });
            comboBox1.SelectedIndex = 0;

            // Комбобокс для состояния запчасти
            comboBox3.Items.AddRange(new string[] { "Новое", "Б/у", "Неисправное" });
            comboBox3.SelectedIndex = 0;

            // Комбобокс для выбора поставщика
            comboBox2.Items.AddRange(new string[] { "Поставщик 1", "Поставщик 2", "Поставщик 3" });
            comboBox2.SelectedIndex = 0;
        }

        private void InitializeTextBoxHints()
        {
            // Задаем подсказки для текстовых полей
            SetTextBoxHint(textBox1, "Пример: 12345");    // PartID (ввод вручную)
            SetTextBoxHint(textBox2, "Пример: Модель ABC"); // Номер модели
            SetTextBoxHint(textBox3, "Пример: Насос");      // Наименование запчасти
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
            TextBox tb = sender as TextBox;
            if (tb != null && tb.Tag != null && tb.Text == tb.Tag.ToString())
            {
                tb.Text = "";
                tb.ForeColor = SystemColors.WindowText;
            }
        }

        private void textBox_Leave(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = tb.Tag.ToString();
                tb.ForeColor = SystemColors.GrayText;
            }
        }
        #endregion

        #region Загрузка данных

        private void LoadDataGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM SpareParts";

            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            dataGridView1.DataSource = dt;
            dataGridView1.Refresh();
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Устанавливаем русские заголовки
            if (dt.Columns.Contains("PartID"))
                dataGridView1.Columns["PartID"].HeaderText = "ID Запчасти";
            if (dt.Columns.Contains("PartName"))
                dataGridView1.Columns["PartName"].HeaderText = "Название запчасти";
            if (dt.Columns.Contains("ModelNumber"))
                dataGridView1.Columns["ModelNumber"].HeaderText = "Номер модели";
            if (dt.Columns.Contains("Quantity"))
                dataGridView1.Columns["Quantity"].HeaderText = "Количество";
            if (dt.Columns.Contains("Location"))
                dataGridView1.Columns["Location"].HeaderText = "Расположение";
            if (dt.Columns.Contains("EntryDate"))
                dataGridView1.Columns["EntryDate"].HeaderText = "Дата ввода";
            if (dt.Columns.Contains("Supplier"))
                dataGridView1.Columns["Supplier"].HeaderText = "Поставщик";
            if (dt.Columns.Contains("Condition"))
                dataGridView1.Columns["Condition"].HeaderText = "Состояние";
        }
        #endregion

        #region Поиск и удаление

        // Обработчик изменения текста в поле поиска
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
                return;
            }

            // Формирование фильтра для поиска по различным полям
            string filter = string.Format("CONVERT(PartID, 'System.String') LIKE '%{0}%' OR " +
                                          "ModelNumber LIKE '%{0}%' OR " +
                                          "PartName LIKE '%{0}%' OR " +
                                          "Location LIKE '%{0}%' OR " +
                                          "Supplier LIKE '%{0}%' OR " +
                                          "Condition LIKE '%{0}%'",
                                          searchText.Replace("'", "''"));

            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        // Обработчик кнопки удаления записи
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Удаление возможно только в режиме "Корректировочный"
            if (comboBox4.SelectedItem == null || comboBox4.SelectedItem.ToString() != "Корректировочный")
            {
                MessageBox.Show("Удаление возможно только при выбранном типе бланка 'Корректировочный'.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка: должно быть введено значение PartID (в textBox1)
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Пожалуйста, введите ID запчасти для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox1.Text, out int partIDToDelete))
            {
                MessageBox.Show("Введен некорректный ID запчасти.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Проверяем наличие записи с указанным PartID
                string selectQuery = "SELECT COUNT(*) FROM SpareParts WHERE PartID = @PartID";
                using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@PartID", partIDToDelete);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count == 0)
                    {
                        MessageBox.Show("Запчасть с указанным ID не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Удаляем запись
                string deleteQuery = "DELETE FROM SpareParts WHERE PartID = @PartID";
                using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@PartID", partIDToDelete);
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        MessageBox.Show("Запчасть успешно удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Ошибка при удалении записи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Обновляем DataGridView и очищаем поля
                LoadDataGrid();
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 0;
                comboBox3.SelectedIndex = 0;
                comboBox4.SelectedIndex = 0;
                numericUpDown1.Value = 1;
                dateTimePicker1.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Сохранение запчастей

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверка заполненности полей
            if (IsFieldEmpty(textBox1, "Пример: 12345") ||
                IsFieldEmpty(textBox2, "Пример: Модель ABC") ||
                IsFieldEmpty(textBox3, "Пример: Насос") ||
                comboBox1.SelectedItem == null ||
                comboBox2.SelectedItem == null ||
                comboBox3.SelectedItem == null ||
                comboBox4.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            try
            {
                string blankType = comboBox4.SelectedItem.ToString();
                int partID;
                if (!int.TryParse(textBox1.Text, out partID))
                {
                    MessageBox.Show("Пожалуйста, введите корректный ID запчасти.");
                    return;
                }

                string modelNumber = textBox2.Text;
                string partName = textBox3.Text;
                string location = comboBox1.SelectedItem.ToString();
                int quantity = (int)numericUpDown1.Value;
                DateTime entryDate = dateTimePicker1.Value;
                string supplier = comboBox2.SelectedItem.ToString();
                string condition = comboBox3.SelectedItem.ToString();

                if (blankType == "Регистрационный")
                {
                    // Проверяем наличие запчасти с теми же данными
                    string selectQuery = @"
                        SELECT PartID, Quantity FROM SpareParts 
                        WHERE PartName = @PartName AND ModelNumber = @ModelNumber AND EntryDate = @EntryDate";

                    using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@PartName", partName);
                        command.Parameters.AddWithValue("@ModelNumber", modelNumber);
                        command.Parameters.AddWithValue("@EntryDate", entryDate.ToString("yyyy-MM-dd"));

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Запчасть уже существует
                                int existingPartID = reader.GetInt32(0);
                                int existingQuantity = reader.GetInt32(1);

                                DialogResult dialogResult = MessageBox.Show("Запчасть уже существует. Хотите изменить количество?", "Запчасть существует", MessageBoxButtons.YesNo);
                                if (dialogResult == DialogResult.Yes)
                                {
                                    // Изменяем количество
                                    string updateQuery = @"
                                        UPDATE SpareParts
                                        SET Quantity = @Quantity
                                        WHERE PartID = @PartID";

                                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                                    {
                                        updateCommand.Parameters.AddWithValue("@Quantity", existingQuantity + quantity);
                                        updateCommand.Parameters.AddWithValue("@PartID", existingPartID);
                                        updateCommand.ExecuteNonQuery();
                                    }
                                    MessageBox.Show("Количество успешно обновлено.");
                                    LoadDataGrid();
                                    return;
                                }
                                else
                                {
                                    // Находим следующий доступный PartID
                                    partID = GetNextAvailablePartID(existingPartID + 1);
                                }
                            }
                            else
                            {
                                // Если запись отсутствует, получаем первый свободный PartID
                                partID = GetNextAvailablePartID(partID);
                            }
                        }
                    }

                    // Вставка новой записи
                    string insertQuery = @"
                        INSERT INTO SpareParts (PartID, PartName, ModelNumber, Quantity, Location, EntryDate, Supplier, Condition)
                        VALUES (@PartID, @PartName, @ModelNumber, @Quantity, @Location, @EntryDate, @Supplier, @Condition)";

                    using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@PartID", partID);
                        command.Parameters.AddWithValue("@PartName", partName);
                        command.Parameters.AddWithValue("@ModelNumber", modelNumber);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@Location", location);
                        command.Parameters.AddWithValue("@EntryDate", entryDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Supplier", supplier);
                        command.Parameters.AddWithValue("@Condition", condition);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Новая запчасть успешно добавлена.");
                }
                else if (blankType == "Корректировочный")
                {
                    // Режим корректировки – обновляем запись по PartID
                    string selectQuery = "SELECT Quantity FROM SpareParts WHERE PartID = @PartID";
                    int currentQuantity;
                    using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@PartID", partID);
                        object result = command.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Запчасть с указанным ID не найдена.");
                            return;
                        }
                        currentQuantity = Convert.ToInt32(result);
                    }

                    string updateQuery = @"
                        UPDATE SpareParts
                        SET PartName = @PartName, ModelNumber = @ModelNumber, Quantity = @Quantity, 
                            Location = @Location, EntryDate = @EntryDate, Supplier = @Supplier, Condition = @Condition
                        WHERE PartID = @PartID";

                    using (SQLiteCommand command = new SQLiteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@PartID", partID);
                        command.Parameters.AddWithValue("@PartName", partName);
                        command.Parameters.AddWithValue("@ModelNumber", modelNumber);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@Location", location);
                        command.Parameters.AddWithValue("@EntryDate", entryDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Supplier", supplier);
                        command.Parameters.AddWithValue("@Condition", condition);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Запчасть успешно обновлена.");
                }

                LoadDataGrid();

                // Очистка полей
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 0;
                comboBox3.SelectedIndex = 0;
                comboBox4.SelectedIndex = 0;
                numericUpDown1.Value = 1;
                dateTimePicker1.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetNextAvailablePartID(int startID)
        {
            int nextID = startID;
            while (true)
            {
                string query = "SELECT COUNT(*) FROM SpareParts WHERE PartID = @PartID";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartID", nextID);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count == 0)
                        break;
                    nextID++;
                }
            }
            return nextID;
        }
        #endregion

        #region Вспомогательные методы
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что индекс строки валиден (не заголовок)
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Получаем выбранную строку
                    DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                    // Подгружаем данные из строки в поля формы
                    // PartID
                    textBox1.Text = selectedRow.Cells["PartID"].Value?.ToString() ?? "";
                    textBox1.ForeColor = SystemColors.WindowText;

                    // ModelNumber (номер модели)
                    textBox2.Text = selectedRow.Cells["ModelNumber"].Value?.ToString() ?? "";
                    textBox2.ForeColor = SystemColors.WindowText;

                    // PartName (название запчасти)
                    textBox3.Text = selectedRow.Cells["PartName"].Value?.ToString() ?? "";
                    textBox3.ForeColor = SystemColors.WindowText;

                    // Местоположение (Location) – если значение не null
                    if (selectedRow.Cells["Location"].Value != null)
                        comboBox1.SelectedItem = selectedRow.Cells["Location"].Value.ToString();

                    // Поставщик (Supplier)
                    if (selectedRow.Cells["Supplier"].Value != null)
                        comboBox2.SelectedItem = selectedRow.Cells["Supplier"].Value.ToString();

                    // Состояние (Condition)
                    if (selectedRow.Cells["Condition"].Value != null)
                        comboBox3.SelectedItem = selectedRow.Cells["Condition"].Value.ToString();

                    // Количество
                    if (selectedRow.Cells["Quantity"].Value != null &&
                        int.TryParse(selectedRow.Cells["Quantity"].Value.ToString(), out int qty))
                    {
                        numericUpDown1.Value = qty;
                    }
                    else
                    {
                        numericUpDown1.Value = 1;
                    }

                    // Дата ввода
                    if (selectedRow.Cells["EntryDate"].Value != null &&
                        DateTime.TryParse(selectedRow.Cells["EntryDate"].Value.ToString(), out DateTime entryDate))
                    {
                        dateTimePicker1.Value = entryDate;
                    }
                    else
                    {
                        dateTimePicker1.Value = DateTime.Now;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при подгрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool IsFieldEmpty(Control control, string hint)
        {
            return control.Text == hint || string.IsNullOrWhiteSpace(control.Text);
        }
        #endregion
    }
}
