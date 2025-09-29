using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace MaintenanceHub
{
    public partial class RepairForm : Form
    {
        private SQLiteConnection connection;

        public RepairForm(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection;
            InitializeRepairForm();
        }

        private void InitializeRepairForm()
        {
            // Настройка DataGridView для выбора запчастей
            ConfigureRepairPartsGrid();
            LoadRepairParts(); // Заполняем пустой источник данных для dataGridViewParts

            // Настройка DataGridView для отображения ремонтов
            dataGridViewRepairs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            LoadRepairsDataGrid();

            // Заполнение комбобоксов
            LoadWorkersComboBox();
            LoadInventoryComboBox(); // для выбора оборудования (по модели)
            comboBoxStatus.Items.AddRange(new string[] { "В процессе", "Завершено", "Отложено" });
            comboBoxFormType.Items.AddRange(new string[] { "Регистрационный", "Корректировочный" });
            comboBoxFormType.SelectedIndex = 0; // режим по умолчанию

        }

        #region Загрузка данных и инициализация

        // Заполнение ComboBox для оборудования (Equipment)
        // Теперь ValueMember – ModelNumber (тип string), а DisplayMember – "ModelNumber (EquipmentName)"
        private void LoadInventoryComboBox()
        {
            DataTable dt = new DataTable();
            string query = "SELECT InventoryID, EquipmentName, ModelNumber FROM EquipmentInventory";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
            {
                adapter.Fill(dt);
            }
            dt.Columns.Add("Display", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                row["Display"] = $"{row["ModelNumber"]} ({row["EquipmentName"]})";
            }
            comboBoxInventory.DataSource = dt;
            comboBoxInventory.DisplayMember = "Display";
            // Здесь вместо идентификатора оборудование выбирается по модели (строка)
            comboBoxInventory.ValueMember = "ModelNumber";
        }

        // Настройка DataGridView для выбора запчастей (с комбобокс-столбцом)
        private void ConfigureRepairPartsGrid()
        {
            dataGridViewParts.AutoGenerateColumns = false;
            dataGridViewParts.Columns.Clear();

            // Столбец-ComboBox для выбора запчасти
            DataGridViewComboBoxColumn sparePartColumn = new DataGridViewComboBoxColumn();
            sparePartColumn.HeaderText = "Запчасть";
            sparePartColumn.Name = "SparePart";
            sparePartColumn.DisplayMember = "Display"; // Формат: "PartName (ModelNumber)"
            sparePartColumn.ValueMember = "PartID";
            sparePartColumn.DataSource = GetAvailableSpareParts();
            dataGridViewParts.Columns.Add(sparePartColumn);

            // Столбец для количества
            DataGridViewTextBoxColumn qtyColumn = new DataGridViewTextBoxColumn();
            qtyColumn.HeaderText = "Количество";
            qtyColumn.Name = "Quantity";
            dataGridViewParts.Columns.Add(qtyColumn);

            dataGridViewParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        // Получение доступных запчастей из SpareParts, с вычисляемым столбцом Display ("PartName (ModelNumber)")
        private DataTable GetAvailableSpareParts()
        {
            DataTable dt = new DataTable();
            string query = "SELECT PartID, PartName, ModelNumber FROM SpareParts";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
            {
                adapter.Fill(dt);
            }
            dt.Columns.Add("Display", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                row["Display"] = $"{row["PartName"]} ({row["ModelNumber"]})";
            }
            return dt;
        }

        private void LoadRepairsDataGrid()
        {
            DataTable dt = new DataTable();
            // Используем значение из таблицы Repairs напрямую, с заданием псевдонимов для всех столбцов
            string query = @"
        SELECT 
            r.RepairID, 
            r.EquipmentModel, 
            r.RepairDate, 
            r.WorkerID, 
            r.FaultDescription, 
            r.WorkDone, 
            r.RepairStatus,
            group_concat(p.PartName || ' (' || p.ModelNumber || ')', ', ') AS PartsUsed
        FROM Repairs r
        LEFT JOIN RepairParts rp ON r.RepairID = rp.RepairID
        LEFT JOIN SpareParts p ON rp.PartID = p.PartID
        GROUP BY r.RepairID, r.EquipmentModel, r.RepairDate, r.WorkerID, r.FaultDescription, r.WorkDone, r.RepairStatus";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
            {
                adapter.Fill(dt);
            }
            dataGridViewRepairs.DataSource = dt;
            dataGridViewRepairs.Refresh();
            dataGridViewRepairs.AutoResizeColumns();

            // Русские заголовки для столбцов
            if (dt.Columns.Contains("RepairID"))
                dataGridViewRepairs.Columns["RepairID"].HeaderText = "ID Ремонта";
            if (dt.Columns.Contains("EquipmentModel"))
                dataGridViewRepairs.Columns["EquipmentModel"].HeaderText = "Модель оборудования";
            if (dt.Columns.Contains("RepairDate"))
                dataGridViewRepairs.Columns["RepairDate"].HeaderText = "Дата ремонта";
            if (dt.Columns.Contains("WorkerID"))
                dataGridViewRepairs.Columns["WorkerID"].HeaderText = "ID Ответственного";
            if (dt.Columns.Contains("FaultDescription"))
                dataGridViewRepairs.Columns["FaultDescription"].HeaderText = "Описание неисправности";
            if (dt.Columns.Contains("WorkDone"))
                dataGridViewRepairs.Columns["WorkDone"].HeaderText = "Выполненные работы";
            if (dt.Columns.Contains("RepairStatus"))
                dataGridViewRepairs.Columns["RepairStatus"].HeaderText = "Статус ремонта";
            if (dt.Columns.Contains("PartsUsed"))
                dataGridViewRepairs.Columns["PartsUsed"].HeaderText = "Использованные запчасти";
        }


        // Загрузка пустой таблицы для запчастей ремонта
        private void LoadRepairParts()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SparePart", typeof(int)); // будет хранить PartID (из ComboBox)
            dt.Columns.Add("Quantity", typeof(int));
            dataGridViewParts.DataSource = dt;
        }

        // Загрузка сотрудников в ComboBoxWorker
        private void LoadWorkersComboBox()
        {
            string query = "SELECT WorkerID, FullName FROM Workers";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    comboBoxWorker.Items.Add(new { WorkerID = reader.GetInt32(0), FullName = reader.GetString(1) });
                }
            }
            comboBoxWorker.DisplayMember = "FullName";
            comboBoxWorker.ValueMember = "WorkerID";
        }
        #endregion

        #region Обработчики кнопок и событий

        private void buttonAccept_Click(object sender, EventArgs e)
        {
            string mode = comboBoxFormType.SelectedItem.ToString();
            // Получаем выбранную модель оборудования из comboBoxInventory
            string equipmentModel = comboBoxInventory.SelectedValue.ToString();
            int workerID = (int)((dynamic)comboBoxWorker.SelectedItem).WorkerID;
            string status = comboBoxStatus.SelectedItem.ToString();
            DateTime repairDate = dateTimePickerRepairDate.Value;
            string faultDescription = richTextBoxFaultDescription.Text;
            string workDone = richTextBoxWorkDone.Text;

            if (mode == "Регистрационный")
            {
                RegisterRepair(equipmentModel, workerID, repairDate, status, faultDescription, workDone);
                ProcessRepairParts();
            }
            else if (mode == "Корректировочный")
            {
                UpdateRepair(equipmentModel, workerID, repairDate, status, faultDescription, workDone);
                ProcessRepairPartsCorrection();
            }

            LoadRepairParts();
            LoadRepairsDataGrid();
        }

        // Обработчик поиска ремонтов
        private void textBoxRepairSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxRepairSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                (dataGridViewRepairs.DataSource as DataTable).DefaultView.RowFilter = "";
                return;
            }
            string filter = string.Format("CONVERT(RepairID, 'System.String') LIKE '%{0}%' OR " +
                                          "CONVERT(EquipmentModel, 'System.String') LIKE '%{0}%' OR " +
                                          "FaultDescription LIKE '%{0}%' OR " +
                                          "WorkDone LIKE '%{0}%' OR " +
                                          "RepairStatus LIKE '%{0}%'",
                                          searchText.Replace("'", "''"));
            (dataGridViewRepairs.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        // Обработчик удаления ремонта
        private void btnDeleteRepair_Click(object sender, EventArgs e)
        {
            if (dataGridViewRepairs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите ремонт для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int repairID = Convert.ToInt32(dataGridViewRepairs.SelectedRows[0].Cells["RepairID"].Value);

            // Удаляем ремонт
            string deleteRepairQuery = "DELETE FROM Repairs WHERE RepairID = @RepairID";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteRepairQuery, connection))
            {
                cmd.Parameters.AddWithValue("@RepairID", repairID);
                cmd.ExecuteNonQuery();
            }
            // Удаляем связанные записи в RepairParts
            string deleteRepairPartsQuery = "DELETE FROM RepairParts WHERE RepairID = @RepairID";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteRepairPartsQuery, connection))
            {
                cmd.Parameters.AddWithValue("@RepairID", repairID);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Ремонт успешно удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadRepairsDataGrid();
        }
        #endregion

        #region Методы ремонта и обработки запчастей

        // Регистрация нового ремонта с использованием модели оборудования (string)
        private void RegisterRepair(string equipmentModel, int workerID, DateTime repairDate, string status, string faultDescription, string workDone)
        {
            // Если у вас в таблице Repairs хранится InventoryID, вам потребуется из ComboBox получить этот ID.
            // Если же вы хотите сохранить модель напрямую, вам нужно добавить столбец EquipmentModel в таблицу Repairs.
            // Предположим, что схема базы данных изменена, и столбец EquipmentModel существует.
            string insertQuery = @"
                INSERT INTO Repairs (EquipmentModel, RepairDate, WorkerID, FaultDescription, WorkDone, RepairStatus)
                VALUES (@EquipmentModel, @RepairDate, @WorkerID, @FaultDescription, @WorkDone, @RepairStatus)";
            using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, connection))
            {
                cmd.Parameters.AddWithValue("@EquipmentModel", equipmentModel);
                cmd.Parameters.AddWithValue("@RepairDate", repairDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@WorkerID", workerID);
                cmd.Parameters.AddWithValue("@FaultDescription", faultDescription);
                cmd.Parameters.AddWithValue("@WorkDone", workDone);
                cmd.Parameters.AddWithValue("@RepairStatus", status);
                cmd.ExecuteNonQuery();
            }
        }

        // Обновление существующего ремонта по модели оборудования
        private void UpdateRepair(string equipmentModel, int workerID, DateTime repairDate, string status, string faultDescription, string workDone)
        {
            string updateQuery = @"
                UPDATE Repairs
                SET RepairDate = @RepairDate, WorkerID = @WorkerID, FaultDescription = @FaultDescription,
                    WorkDone = @WorkDone, RepairStatus = @RepairStatus
                WHERE EquipmentModel = @EquipmentModel";
            using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, connection))
            {
                cmd.Parameters.AddWithValue("@EquipmentModel", equipmentModel);
                cmd.Parameters.AddWithValue("@RepairDate", repairDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@WorkerID", workerID);
                cmd.Parameters.AddWithValue("@FaultDescription", faultDescription);
                cmd.Parameters.AddWithValue("@WorkDone", workDone);
                cmd.Parameters.AddWithValue("@RepairStatus", status);
                cmd.ExecuteNonQuery();
            }
        }

        // Обработка запчастей для нового ремонта
        private void ProcessRepairParts()
        {
            int repairID = GetLastRepairID();
            foreach (DataGridViewRow row in dataGridViewParts.Rows)
            {
                if (row.IsNewRow)
                    continue;
                if (row.Cells["SparePart"].Value == null)
                {
                    MessageBox.Show("Выберите запчасть из списка.");
                    return;
                }
                int partID = Convert.ToInt32(row.Cells["SparePart"].Value);
                if (!int.TryParse(row.Cells["Quantity"].Value?.ToString(), out int quantity))
                {
                    MessageBox.Show("Введите корректное количество запчастей.");
                    return;
                }
                // Проверяем наличие запчасти в SpareParts
                string query = "SELECT PartName, ModelNumber, Quantity FROM SpareParts WHERE PartID = @PartID";
                using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@PartID", partID);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int availableQuantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
                            if (quantity > availableQuantity)
                            {
                                MessageBox.Show($"Недостаточно запчастей \"{reader["PartName"]}\" (Модель: {reader["ModelNumber"]}). Доступно: {availableQuantity}.");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Выбранная запчасть не найдена.");
                            return;
                        }
                    }
                }
                // Обновляем количество запчастей в SpareParts
                string updateQuery = "UPDATE SpareParts SET Quantity = Quantity - @Quantity WHERE PartID = @PartID";
                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, connection))
                {
                    updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                    updateCmd.Parameters.AddWithValue("@PartID", partID);
                    updateCmd.ExecuteNonQuery();
                }
                // Вставляем запись в RepairParts
                string insertQuery = @"
                    INSERT INTO RepairParts (RepairID, PartID, Quantity)
                    VALUES (@RepairID, @PartID, @Quantity)";
                using (SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, connection))
                {
                    insertCmd.Parameters.AddWithValue("@RepairID", repairID);
                    insertCmd.Parameters.AddWithValue("@PartID", partID);
                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        // При корректировке ремонта: сначала удаляем старые записи, затем обрабатываем новые
        private void ProcessRepairPartsCorrection()
        {
            int repairID = GetLastRepairID();
            string deleteQuery = "DELETE FROM RepairParts WHERE RepairID = @RepairID";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteQuery, connection))
            {
                cmd.Parameters.AddWithValue("@RepairID", repairID);
                cmd.ExecuteNonQuery();
            }
            ProcessRepairParts();
        }

        private int GetLastRepairID()
        {
            string query = "SELECT MAX(RepairID) FROM Repairs";
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }
        #endregion

        #region Вспомогательные методы

        private bool IsFieldEmpty(Control control, string hint)
        {
            return control.Text == hint || string.IsNullOrWhiteSpace(control.Text);
        }
        #endregion
    }
}
