using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MaintenanceHub
{
    public partial class Form1 : Form
    {
        private SQLiteConnection connection;

        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle; 
            this.MaximizeBox = false; 
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeDatabase();
            ShowLoginWindow();
            LoadDetailsDataGrid();
        }
        private void LoadDetailsDataGrid()
        {
            DataTable dataTable = new DataTable();
            string query = @"
        SELECT 
            ei.EquipmentName AS НазваниеДетали,
            ei.ModelNumber AS НомерМодели,
            ei.Location AS Подразделение,
            ei.Quantity AS Количество,
            ei.Status AS Статус,
            ei.LastMaintenanceDate AS ДатаПоследнегоОбслуживания
        FROM EquipmentInventory ei";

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
            dataGridView1.Columns["НазваниеДетали"].HeaderText = "Название детали";
            dataGridView1.Columns["НомерМодели"].HeaderText = "Номер модели";
            dataGridView1.Columns["Подразделение"].HeaderText = "Подразделение";
            dataGridView1.Columns["Количество"].HeaderText = "Количество";
            dataGridView1.Columns["Статус"].HeaderText = "Статус";
            dataGridView1.Columns["ДатаПоследнегоОбслуживания"].HeaderText = "Дата последнего обслуживания";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            CloseDatabaseConnection();
        }

        private void InitializeDatabase()
        {
            try
            {
                string dataFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                string databasePath = Path.Combine(dataFolderPath, "database.sqlite");

                if (!Directory.Exists(dataFolderPath))
                {
                    Directory.CreateDirectory(dataFolderPath);
                    MessageBox.Show("Папка Data создана: " + dataFolderPath);
                }

                connection = new SQLiteConnection($"Data Source={databasePath};Version=3;");
                connection.Open();
                MessageBox.Show("Соединение с базой данных установлено.");

                string createUsersTable = @"
CREATE TABLE IF NOT EXISTS Users (
    UserID INTEGER PRIMARY KEY,
    Username TEXT UNIQUE,
    Password TEXT,
    AccessLevel TEXT
);";

                string createEquipmentInventoryTable = @"
CREATE TABLE IF NOT EXISTS EquipmentInventory (
    InventoryID INTEGER PRIMARY KEY,
    EquipmentName TEXT,
    ModelNumber TEXT,
    Location TEXT,
    Quantity INTEGER,
    Status TEXT,
    LastMaintenanceDate DATE
);";

                string createSparePartsTable = @"
CREATE TABLE IF NOT EXISTS SpareParts (
    PartID INTEGER PRIMARY KEY,
    PartName TEXT,
    ModelNumber TEXT,
    Quantity INTEGER,
    Location TEXT,
    EntryDate DATE,
    Supplier TEXT,
    Condition TEXT
);";

                string createInvoicesTable = @"
CREATE TABLE IF NOT EXISTS Invoices (
    InvoiceNumber INTEGER PRIMARY KEY,
    InvoiceDate DATE,
    Supplier TEXT,
    Recipient TEXT,
    TotalAmount REAL,
    Comments TEXT
);";

                string createInvoiceItemsTable = @"
CREATE TABLE IF NOT EXISTS InvoiceItems (
    InvoiceItemID INTEGER PRIMARY KEY,
    InvoiceNumber INTEGER,
    PartID INTEGER,
    PartName TEXT,
    ModelNumber TEXT,
    Quantity INTEGER,
    Price REAL,
    Location TEXT,
    Supplier TEXT,
    Condition TEXT,
    FOREIGN KEY (InvoiceNumber) REFERENCES Invoices(InvoiceNumber),
    FOREIGN KEY (PartID) REFERENCES SpareParts(PartID)
);";

                string createWorkersTable = @"
CREATE TABLE IF NOT EXISTS Workers (
    WorkerID INTEGER PRIMARY KEY,
    FullName TEXT,
    Position TEXT,
    Department TEXT,
    HireDate DATE,
    BirthDate DATE,
    Status TEXT,
    ContactInfo TEXT
);";

                string createEmployeeTransfersTable = @"
CREATE TABLE IF NOT EXISTS EmployeeTransfers (
    TransferID INTEGER PRIMARY KEY,
    WorkerID INTEGER,
    TransferDate DATE,
    CurrentDepartment TEXT,
    NewDepartment TEXT,
    Reason TEXT,
    Comments TEXT,
    FOREIGN KEY (WorkerID) REFERENCES Workers(WorkerID)
);";

                // Изменённая строка создания таблицы Repairs с добавлением поля EquipmentModel
                string createRepairsTable = @"
CREATE TABLE IF NOT EXISTS Repairs (
    RepairID INTEGER PRIMARY KEY,
    InventoryID INTEGER,
    EquipmentModel TEXT,
    RepairDate DATE,
    WorkerID INTEGER,
    FaultDescription TEXT,
    WorkDone TEXT,
    PartsUsed TEXT,
    RepairStatus TEXT,
    FOREIGN KEY (InventoryID) REFERENCES EquipmentInventory(InventoryID),
    FOREIGN KEY (WorkerID) REFERENCES Workers(WorkerID)
);";

                string createEquipmentTransfersTable = @"
CREATE TABLE IF NOT EXISTS EquipmentTransfers (
    TransferID INTEGER PRIMARY KEY,
    InventoryID INTEGER,
    TransferDate DATE,
    NewDepartment TEXT,
    Reason TEXT,
    Quantity INTEGER,
    FOREIGN KEY (InventoryID) REFERENCES EquipmentInventory(InventoryID)
);";

                string createRepairPartsTable = @"
CREATE TABLE IF NOT EXISTS RepairParts (
    RepairPartID INTEGER PRIMARY KEY,
    RepairID INTEGER,
    PartID INTEGER,
    Quantity INTEGER,
    FOREIGN KEY (RepairID) REFERENCES Repairs(RepairID),
    FOREIGN KEY (PartID) REFERENCES SpareParts(PartID)
);";

                string createHistoryTable = @"
CREATE TABLE IF NOT EXISTS History (
    ChangeID INTEGER PRIMARY KEY,
    ChangeDate DATE,
    Query TEXT,
    Description TEXT
);";

                string insertUsers = @"
INSERT INTO Users (Username, Password, AccessLevel) VALUES ('admin', 'admin123', 'Admin');
INSERT INTO Users (Username, Password, AccessLevel) VALUES ('worker1', 'worker123', 'Worker');
INSERT INTO Users (Username, Password, AccessLevel) VALUES ('accountant1', 'acc123', 'Accountant');
";

                using (SQLiteCommand command = new SQLiteCommand(connection))
                {
                    command.CommandText = createUsersTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createEquipmentInventoryTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createSparePartsTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createInvoicesTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createInvoiceItemsTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createWorkersTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createEmployeeTransfersTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createRepairsTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createEquipmentTransfersTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createRepairPartsTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createHistoryTable;
                    command.ExecuteNonQuery();

                    // Добавление триггеров для всех таблиц
                    AddTrigger(command, "Users");
                    AddTrigger(command, "EquipmentInventory");
                    AddTrigger(command, "SpareParts");
                    AddTrigger(command, "Invoices");
                    AddTrigger(command, "InvoiceItems");
                    AddTrigger(command, "Workers");
                    AddTrigger(command, "EmployeeTransfers");
                    AddTrigger(command, "Repairs");
                    AddTrigger(command, "EquipmentTransfers");
                    AddTrigger(command, "RepairParts");

                    // Проверка на существование данных в таблице Users
                    command.CommandText = "SELECT COUNT(*) FROM Users";
                    int userCount = Convert.ToInt32(command.ExecuteScalar());
                    if (userCount == 0)
                    {
                        // Вставка данных пользователей только если таблица пуста
                        command.CommandText = insertUsers;
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("База данных успешно инициализирована и таблицы созданы.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при инициализации базы данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddTrigger(SQLiteCommand command, string tableName)
        {
                    command.CommandText = $@"
        CREATE TRIGGER IF NOT EXISTS after_insert_{tableName.ToLower()}
        AFTER INSERT ON {tableName}
        BEGIN
            INSERT INTO History (ChangeDate, Query, Description)
            VALUES (DATETIME('now'), 'INSERT INTO {tableName} (' || NEW.rowid || ')', 'Вставка в {tableName}');
        END;";
                    command.ExecuteNonQuery();

                    command.CommandText = $@"
        CREATE TRIGGER IF NOT EXISTS after_update_{tableName.ToLower()}
        AFTER UPDATE ON {tableName}
        BEGIN
            INSERT INTO History (ChangeDate, Query, Description)
            VALUES (DATETIME('now'), 'UPDATE {tableName} SET (' || NEW.rowid || ')', 'Обновление в {tableName}');
        END;";
                    command.ExecuteNonQuery();
        }

        private string currentUsername = "";
        private string currentAccessLevel = "";
        private bool Login(string username, string password)
        {
            string query = "SELECT AccessLevel FROM Users WHERE Username = @Username AND Password = @Password";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                object result = command.ExecuteScalar();
                if (result != null)
                {
                    currentUsername = username;
                    currentAccessLevel = result.ToString();
                    return true;
                }
            }
            return false;
        }

        private void ConfigureAccess()
        {
            // Ограничение доступа на основе уровня доступа пользователя
            if (currentAccessLevel == "Admin")
            {
                // Администратор - доступ ко всему
                EnableAllMenuItems();
            }
            else if (currentAccessLevel == "Worker")
            {
                // Рабочий - доступ только к оборудованию и учету запчастей (без накладных)
                EnableMenuItems(new ToolStripMenuItem[] { учётОборудованияToolStripMenuItem, учётЗапчастейToolStripMenuItem, главноеМенюToolStripMenuItem });
                DisableMenuItems(new ToolStripMenuItem[] { накладныеToolStripMenuItem, списокРабочихToolStripMenuItem, базаДанныхToolStripMenuItem, историяИзмененияToolStripMenuItem });
            }
            else if (currentAccessLevel == "Accountant")
            {
                // Бухгалтер - доступ к сотрудникам и накладным (без оборудования)
                EnableMenuItems(new ToolStripMenuItem[] { списокРабочихToolStripMenuItem, накладныеToolStripMenuItem, главноеМенюToolStripMenuItem });
                DisableMenuItems(new ToolStripMenuItem[] { учётОборудованияToolStripMenuItem, перемещениеToolStripMenuItem, ремонтToolStripMenuItem, учётЗапчастейToolStripMenuItem, базаДанныхToolStripMenuItem, историяИзмененияToolStripMenuItem });
            }
            else
            {
                // Остальные - ограниченный доступ
                EnableMenuItems(new ToolStripMenuItem[] { });
            }

            // Обновляем заголовок главной формы с текущим пользователем
            this.Text = $"Production Accounting Program (MaintenanceHub) - {currentUsername} ({currentAccessLevel})";
        }

        private void EnableAllMenuItems()
        {
            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                EnableMenuItem(menuItem, true);
            }
        }

        private void EnableMenuItems(ToolStripMenuItem[] enabledItems)
        {
            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                bool enableMenuItem = false;
                foreach (ToolStripMenuItem enabledItem in enabledItems)
                {
                    if (menuItem.DropDownItems.Contains(enabledItem))
                    {
                        enableMenuItem = true;
                        break;
                    }
                }
                EnableMenuItem(menuItem, enableMenuItem || enabledItems.Contains(menuItem));
            }
        }

        private void DisableMenuItems(ToolStripMenuItem[] disabledItems)
        {
            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                if (disabledItems.Contains(menuItem))
                {
                    EnableMenuItem(menuItem, false);
                }
            }
        }

        private void EnableMenuItem(ToolStripMenuItem menuItem, bool isEnabled)
        {
            menuItem.Enabled = isEnabled;
            foreach (ToolStripItem subItem in menuItem.DropDownItems)
            {
                if (subItem is ToolStripMenuItem)
                {
                    EnableMenuItem((ToolStripMenuItem)subItem, isEnabled);
                }
            }
        }

        private void ShowLoginWindow()
        {
            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    if (Login(loginForm.Username, loginForm.Password))
                    {
                        ConfigureAccess();
                    }
                    else
                    {
                        MessageBox.Show("Неверное имя пользователя или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ShowLoginWindow(); // Повторный запрос логина при неверных данных
                    }
                }
                else
                {
                    this.Close(); // Закрытие приложения, если пользователь отменил ввод учетных данных
                }
            }
        }

        private void CloseDatabaseConnection()
        {
            if (connection != null)
            {
                connection.Close();
                connection.Dispose();
                MessageBox.Show("Соединение с базой данных закрыто.");
            }
        }

        private void ExecuteNonQuery(string query, string successMessage)
        {
            try
            {
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                    MessageBox.Show(successMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void главноеМенюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Закрыть все активные формы и вернуться к главному меню
            CloseCurrentForm();
            this.Text = $"Production Accounting Program (MaintenanceHub) - Сессия: {currentUsername} ({currentAccessLevel})";

            // Показываем все элементы главной формы и настраиваем их видимость
            foreach (Control control in this.Controls)
            {
                if (control != menuStrip1)
                {
                    control.Visible = true;
                }
            }

            // Автоматическая настройка размера главного окна
            AdjustMainFormSize();
        }

        private void учётОборудованияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Worker")
            {
                CloseCurrentForm();
                OpenForm(new InventoryForm(connection), "Оборудование", "Учёт Оборудования");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void перемещениеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Worker")
            {
                CloseCurrentForm();
                OpenForm(new MovementForm(connection), "Оборудование", "Перемещение");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ремонтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Worker")
            {
                CloseCurrentForm();
                OpenForm(new RepairForm(connection), "Оборудование", "Ремонт");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void учётЗапчастейToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Worker")
            {
                CloseCurrentForm();
                OpenForm(new SparePartsForm(connection), "Запчасти", "Учёт Запчастей");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void накладныеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Accountant")
            {
                CloseCurrentForm();
                OpenForm(new InvoicesForm(connection), "Запчасти", "Накладные");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void списокРабочихToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Accountant")
            {
                CloseCurrentForm();
                OpenForm(new WorkerList(connection), "Сотрудники", "Список Рабочих");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void перемещениеСотрудниковToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Accountant")
            {
                CloseCurrentForm();
                // Создаём фабрику с нужным подключением к базе данных
                FormFactory factory = new FormFactory(connection);
                // Запрашиваем создание формы типа EmployeeTransfer
                Form form = factory.CreateForm(FormType.EmployeeTransfer);
                OpenForm(form, "Сотрудники", "Перемещение Сотрудников");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.",
                                "Доступ запрещён",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }


        private void статистикаМастерскойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin" || currentAccessLevel == "Accountant" || currentAccessLevel == "Worker")
            {
                CloseCurrentForm();           
                FormFactory factory = new FormFactory(connection);
                Form form = factory.CreateForm(FormType.MasterStat);
                OpenForm(form, "Сотрудники", "Статистика Мастерской");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.",
                                "Доступ запрещён",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }


        private void базаДанныхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin")
            {
                CloseCurrentForm();
                OpenForm(new DataBaseForm(connection), "Администратор", "База Данных");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void историяИзмененияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentAccessLevel == "Admin")
            {
                CloseCurrentForm();
                OpenForm(new ChangeHistory(connection), "Администратор", "История Изменения");
            }
            else
            {
                MessageBox.Show("У вас нет доступа к этому разделу.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BackupDatabase(string backupFilePath)
        {
            try
            {
                using (SQLiteConnection sourceConnection = new SQLiteConnection("Data Source=your_database.db;Version=3;"))
                using (SQLiteConnection backupConnection = new SQLiteConnection($"Data Source={backupFilePath};Version=3;"))
                {
                    sourceConnection.Open();
                    backupConnection.Open();

                    // Создаем резервное копирование базы
                    sourceConnection.BackupDatabase(backupConnection, "main", "main", -1, null, 0);

                    MessageBox.Show("Резервная копия базы данных успешно создана.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания резервной копии: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void экспортToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "SQLite Database (*.db)|*.db|Все файлы (*.*)|*.*",
                FileName = "BackupDatabase.db"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                BackupDatabase(saveFileDialog.FileName);
            }
        }
        private Size baseClientSize;

        private void MainForm_Load(object sender, EventArgs e)
        {
            baseClientSize = this.ClientSize;
        }

        private void OpenForm(Form form, string section, string menuItem)
        {
            // Закрытие текущей формы, если открыта
            CloseCurrentForm();

            // Сброс главного окна до начального размера
            this.ClientSize = baseClientSize;

            // Настройка новой формы
            form.TopLevel = false;
            form.Dock = DockStyle.Top;
            form.FormBorderStyle = FormBorderStyle.None;

            this.Controls.Add(form);
            this.Controls.SetChildIndex(form, 0); // Устанавливаем форму поверх всех элементов
            form.Show();

            // Обновляем заголовок главной формы
            this.Text = $"Production Accounting Program (MaintenanceHub) - {section} ({menuItem}) - Сессия: {currentUsername} ({currentAccessLevel})";

            // Корректируем размер главного окна в зависимости от новой формы
            AdjustFormSize();
        }

        private void AdjustFormSize()
        {
            // Начинаем с базового размера главного окна
            int totalWidth = baseClientSize.Width;
            int totalHeight = baseClientSize.Height;

            // Перебираем все дочерние формы (если их несколько) – обычно у вас открывается только одна
            foreach (Control control in this.Controls)
            {
                if (control is Form childForm && childForm.Visible)
                {
                    // Если дочерняя форма имеет DockStyle.Top, возможно, её размеры устаканены вручную –
                    // но если нужны реальные размеры содержимого, можно перебирать контролы внутри childForm.
                    foreach (Control formControl in childForm.Controls)
                    {
                        totalWidth = Math.Max(totalWidth, formControl.Right);
                        totalHeight = Math.Max(totalHeight, formControl.Bottom + menuStrip1.Height);
                    }
                    // Также можно учитывать саму форму, если она имеет необходимую ширину или высоту
                    totalWidth = Math.Max(totalWidth, childForm.Right);
                    totalHeight = Math.Max(totalHeight, childForm.Bottom);
                }
            }

            // Добавляем небольшой отступ
            totalWidth += 10;
            totalHeight += 10;

            // Устанавливаем новый клиентский размер главной формы
            this.ClientSize = new Size(totalWidth, totalHeight);
        }

        private void AdjustMainFormSize()
        {
            int totalHeight = menuStrip1.Height;
            int totalWidth = this.ClientSize.Width; // Начальная ширина устанавливается как текущая ширина клиента

            foreach (Control control in this.Controls)
            {
                if (control != menuStrip1 && control.Visible)
                {
                    totalHeight = Math.Max(totalHeight, control.Bottom + 10);
                    totalWidth = Math.Max(totalWidth, control.Right + 10);
                }
            }

            // Устанавливаем размер формы
            this.ClientSize = new Size(totalWidth, totalHeight);
        }

        private void CloseCurrentForm()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Form currentForm && currentForm != this)
                {
                    this.Controls.Remove(currentForm);
                    currentForm.Close();
                }
            }
            
        }

        private void оСистемеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string systemInfo = "Информация о системе:\n\n" +
                                "Количество форм: 10\n" +
                                "- InventoryForm\n" +
                                "- MovementForm\n" +
                                "- RepairForm\n" +
                                "- SparePartsForm\n" +
                                "- InvoicesForm\n" +
                                "- WorkerList\n" +
                                "- EmployeeTransfer\n" +
                                "- DataBaseForm\n" +
                                "- ChangeHistory\n" +
                                "- MainForm (Главное меню)\n\n" +
                                "Уровни доступа пользователей:\n" +
                                "- Admin: Полный доступ ко всем разделам\n" +
                                "- Worker: Доступ к оборудованию и учету запчастей\n" +
                                "- Accountant: Доступ к сотрудникам и накладным\n\n" +
                                "Разработчик приложения: CVPC\n" +
                                "Приложение разработано для управления производственным учетом и обслуживания.";

            MessageBox.Show(systemInfo, "О системе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
    }
}
