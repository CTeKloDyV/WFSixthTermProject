using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace MaintenanceHub
{
    public partial class MovementForm : Form
    {
        private SQLiteConnection connection;

        public MovementForm(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection;
            InitializeTextBoxHints();
            InitializeComboBox();
            LoadModelNumbers(); 
            LoadDataGrid();
        }


        private void InitializeTextBoxHints()
        {
            // Установка примеров корректных записей и подключение событий Enter и Leave
            SetTextBoxHint(comboBoxModel, "Пример: ABC123");
            SetTextBoxHint(richTextBox1, "Введите причину перемещения");
        }

        private void InitializeComboBox()
        {
            // Добавление подразделений по умолчанию
            comboBox1.Items.AddRange(new string[] { "Отдел продаж", "Отдел разработки", "Отдел производства", "Отдел кадров" });
            comboBox1.SelectedIndex = 0; // Выбираем первый отдел по умолчанию
        }

        private void SetTextBoxHint(Control control, string hint)
        {
            control.Tag = hint;
            control.Text = hint;
            control.ForeColor = SystemColors.GrayText;

            control.Enter += new EventHandler(control_Enter);
            control.Leave += new EventHandler(control_Leave);
        }

        private void control_Enter(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control != null && control.Tag != null && control.Text == control.Tag.ToString())
            {
                control.Text = "";
                control.ForeColor = SystemColors.WindowText;
            }
        }

        private void control_Leave(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control != null && string.IsNullOrWhiteSpace(control.Text))
            {
                control.Text = control.Tag.ToString();
                control.ForeColor = SystemColors.GrayText;
            }
        }

        private void LoadDataGrid()
        {
            DataTable dataTable = new DataTable();
            string query = @"
        SELECT et.TransferID, et.InventoryID, ei.EquipmentName, ei.ModelNumber, et.NewDepartment, et.Reason, et.Quantity, et.TransferDate
        FROM EquipmentTransfers et
        JOIN EquipmentInventory ei ON et.InventoryID = ei.InventoryID";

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
            dataGridView1.Columns["TransferID"].HeaderText = "ID перемещения";
            dataGridView1.Columns["InventoryID"].HeaderText = "Инвентарный номер";
            dataGridView1.Columns["EquipmentName"].HeaderText = "Название оборудования";
            dataGridView1.Columns["ModelNumber"].HeaderText = "Номер модели";
            dataGridView1.Columns["NewDepartment"].HeaderText = "Новое подразделение";
            dataGridView1.Columns["Reason"].HeaderText = "Причина";
            dataGridView1.Columns["Quantity"].HeaderText = "Количество";
            dataGridView1.Columns["TransferDate"].HeaderText = "Дата перемещения";
        }


        private void btnTransfer_Click(object sender, EventArgs e)
        {
            // Проверка заполненности полей.
            if (comboBoxModel.SelectedItem == null ||
                string.IsNullOrWhiteSpace(richTextBox1.Text) ||
                comboBox1.SelectedItem == null || comboBox1.Text == "Выберите подразделение")
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            try
            {
                // Получаем выбранную модель оборудования (как строку, без попытки преобразования в число)
                string selectedModel = comboBoxModel.SelectedItem.ToString();

                // Получение количества для перемещения.
                int transferQuantity = (int)numericUpDown1.Value;
                if (transferQuantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите положительное количество для перемещения.");
                    return;
                }

                string newDepartment = comboBox1.SelectedItem.ToString();
                string transferReason = richTextBox1.Text;

                // По выбранной модели ищем запись в EquipmentInventory.
                // Извлекается InventoryID, текущий отдел, наименование и количество.
                string selectQuery = @"
            SELECT InventoryID, Location, EquipmentName, Quantity, ModelNumber 
            FROM EquipmentInventory 
            WHERE ModelNumber = @ModelNumber";
                int inventoryID;
                string currentDepartment;
                string equipmentName;
                int currentQuantity;
                string currentModel; // исходное значение модели (без отдела)

                using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@ModelNumber", selectedModel);
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Оборудование с указанной моделью не найдено.");
                            return;
                        }
                        inventoryID = reader.GetInt32(0);
                        currentDepartment = reader.GetString(1);
                        equipmentName = reader.GetString(2);
                        currentQuantity = reader.GetInt32(3);
                        currentModel = reader.GetString(4);
                    }
                }

                // Если целевой отдел совпадает с текущим — перемещение не выполняется.
                if (currentDepartment == newDepartment)
                {
                    MessageBox.Show("Вы выбрали то же подразделение.");
                    return;
                }

                // Формируем новое (обновленное) значение модели с добавлением сокращённого названия нового отдела.
                string updatedModel = AppendDepartmentToModel(selectedModel, newDepartment);

                // Проверка наличия записи с той же моделью в целевом подразделении.
                string checkQuery = @"
            SELECT InventoryID, Quantity, ModelNumber 
            FROM EquipmentInventory 
            WHERE ModelNumber = @ModelNumber AND Location = @NewDepartment";
                int targetInventoryID = -1;
                int targetQuantity = 0;
                using (SQLiteCommand command = new SQLiteCommand(checkQuery, connection))
                {
                    command.Parameters.AddWithValue("@ModelNumber", selectedModel);
                    command.Parameters.AddWithValue("@NewDepartment", newDepartment);
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            targetInventoryID = reader.GetInt32(0);
                            targetQuantity = reader.GetInt32(1);
                        }
                    }
                }

                if (targetInventoryID != -1)
                {
                    // Если запись найдена, обновляем количество и (при необходимости) модель.
                    string updateTargetQuery = @"
                UPDATE EquipmentInventory
                SET Quantity = Quantity + @TransferQuantity,
                    ModelNumber = @NewModel
                WHERE InventoryID = @TargetInventoryID";
                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateTargetQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@TransferQuantity", transferQuantity);
                        updateCommand.Parameters.AddWithValue("@NewModel", updatedModel);
                        updateCommand.Parameters.AddWithValue("@TargetInventoryID", targetInventoryID);
                        updateCommand.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Если записи в целевом отделе нет, создаём новую запись с обновлённой моделью.
                    string insertQuery = @"
                INSERT INTO EquipmentInventory (EquipmentName, ModelNumber, Location, Quantity, Status, LastMaintenanceDate)
                VALUES (@EquipmentName, @NewModel, @NewDepartment, @TransferQuantity, 'Новая', @LastMaintenanceDate)";
                    using (SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@EquipmentName", equipmentName);
                        insertCommand.Parameters.AddWithValue("@NewModel", updatedModel);
                        insertCommand.Parameters.AddWithValue("@NewDepartment", newDepartment);
                        insertCommand.Parameters.AddWithValue("@TransferQuantity", transferQuantity);
                        insertCommand.Parameters.AddWithValue("@LastMaintenanceDate", DateTime.Now.ToString("yyyy-MM-dd"));
                        insertCommand.ExecuteNonQuery();
                    }
                }

                // Обновление количества в исходном отделе.
                if (transferQuantity == currentQuantity)
                {
                    // Если перемещается всё оборудование данной модели, удаляем запись из исходного отдела.
                    string deleteQuery = @"
                DELETE FROM EquipmentInventory 
                WHERE ModelNumber = @ModelNumber AND Location = @CurrentDepartment";
                    using (SQLiteCommand deleteCommand = new SQLiteCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ModelNumber", selectedModel);
                        deleteCommand.Parameters.AddWithValue("@CurrentDepartment", currentDepartment);
                        deleteCommand.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Иначе уменьшаем количество в исходном отделе.
                    string updateCurrentQuery = @"
                UPDATE EquipmentInventory
                SET Quantity = Quantity - @TransferQuantity
                WHERE ModelNumber = @ModelNumber AND Location = @CurrentDepartment";
                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateCurrentQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@TransferQuantity", transferQuantity);
                        updateCommand.Parameters.AddWithValue("@ModelNumber", selectedModel);
                        updateCommand.Parameters.AddWithValue("@CurrentDepartment", currentDepartment);
                        updateCommand.ExecuteNonQuery();
                    }
                }

                // Запись информации о перемещении в таблицу EquipmentTransfers (записываем InventoryID).
                string insertTransferQuery = @"
            INSERT INTO EquipmentTransfers (InventoryID, NewDepartment, Reason, Quantity, TransferDate)
            VALUES (@InventoryID, @NewDepartment, @Reason, @TransferQuantity, @TransferDate)";
                using (SQLiteCommand command = new SQLiteCommand(insertTransferQuery, connection))
                {
                    command.Parameters.AddWithValue("@InventoryID", inventoryID);
                    command.Parameters.AddWithValue("@NewDepartment", newDepartment);
                    command.Parameters.AddWithValue("@Reason", transferReason);
                    command.Parameters.AddWithValue("@TransferQuantity", transferQuantity);
                    command.Parameters.AddWithValue("@TransferDate", DateTime.Now.ToString("yyyy-MM-dd"));
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Перемещение успешно выполнено.");
                LoadDataGrid();
                LoadModelNumbers(); // Обновляем список моделей, если записи изменились

                // Очистка полей – сброс подразделения, очистка причины и установка значения по умолчанию.
                comboBox1.SelectedIndex = 0;
                richTextBox1.Clear();
                numericUpDown1.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Возвращает сокращённое название отдела.
        /// </summary>
        private string GetDepartmentAbbreviation(string department)
        {
            // Настройте соответствие по необходимости
            switch (department)
            {
                case "Отдел продаж":
                    return "ОП";
                case "Отдел разработки":
                    return "ОР";
                case "Отдел производства":
                    return "ОПР";
                case "Отдел кадров":
                    return "ОК";
                default:
                    return department;
            }
        }

        /// <summary>
        /// Формирует строку модели с добавлением сокращённого названия отдела в скобках.
        /// Если в исходном значении уже есть скобки – заменяет их.
        /// </summary>
        private string AppendDepartmentToModel(string model, string department)
        {
            string abbreviation = GetDepartmentAbbreviation(department);
            // Если в строке модели уже присутствует скобочная часть – удалим её и прицепим новую.
            int index = model.IndexOf("(");
            if (index != -1)
            {
                model = model.Substring(0, index).Trim();
            }
            return $"{model} ({abbreviation})";
        }

        private void LoadModelNumbers()
        {
            comboBoxModel.Items.Clear();
            string query = "SELECT DISTINCT ModelNumber FROM EquipmentInventory";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    comboBoxModel.Items.Add(reader["ModelNumber"].ToString());
                }
            }

            if (comboBoxModel.Items.Count > 0)
            {
                comboBoxModel.SelectedIndex = 0; // Выбираем первую модель по умолчанию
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

            // Создаем фильтр, включая поиск по модели оборудования
            string filter = string.Format("CONVERT(TransferID, 'System.String') LIKE '%{0}%' OR " +
                                          "EquipmentName LIKE '%{0}%' OR " +
                                          "ModelNumber LIKE '%{0}%' OR " +
                                          "NewDepartment LIKE '%{0}%' OR " +
                                          "Reason LIKE '%{0}%' OR " +
                                          "CONVERT(Quantity, 'System.String') LIKE '%{0}%' OR " +
                                          "CONVERT(TransferDate, 'System.String') LIKE '%{0}%'",
                                          searchText.Replace("'", "''"));

            // Устанавливаем фильтр для DefaultView
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли модель оборудования
            if (comboBoxModel.SelectedItem == null)
            {
                MessageBox.Show("Выберите модель оборудования для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedModel = comboBoxModel.SelectedItem.ToString();

            try
            {
                // Проверка существования записей перемещения по выбранной модели
                string selectQuery = "SELECT COUNT(*) FROM EquipmentTransfers WHERE ModelNumber = @ModelNumber";

                using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@ModelNumber", selectedModel);
                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show("Запись о перемещении с указанной моделью не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Удаление всех записей перемещения с данной моделью
                string deleteQuery = "DELETE FROM EquipmentTransfers WHERE ModelNumber = @ModelNumber";

                using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@ModelNumber", selectedModel);
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Записи о перемещении успешно удалены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении записи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Обновление `dataGridView1` после удаления
                LoadDataGrid();
                LoadModelNumbers(); // Обновляем список моделей после удаления
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool IsFieldEmpty(Control control, string hint)
        {
            return control.Text == hint || string.IsNullOrWhiteSpace(control.Text);
        }
    }
}
