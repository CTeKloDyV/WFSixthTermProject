using System;
using System.Data.SQLite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Windows.Forms;
using MaintenanceHub; // Пространство имён, где определены FormFactory, EmployeeTransfer, RepairForm, и FormType

namespace MaintenanceHub.Tests
{
    [TestClass]
    public class FormFactoryTests
    {
        private SQLiteConnection connection;

        [TestInitialize]
        public void Setup()
        {
            // Используем in‑memory базу данных с общим кэшем.
            string connString = "Data Source=:memory:;Version=3;Cache=Shared;";
            connection = new SQLiteConnection(connString);
            connection.Open();
            InitializeTestDatabase();
        }

        /// <summary>
        /// Создает схему тестовой базы, аналогичную той, что используется в основном приложении.
        /// Создаются таблицы: Users, EquipmentInventory, SpareParts, Invoices, InvoiceItems, Workers,
        /// EmployeeTransfers (включая столбец Comments), Repairs, EquipmentTransfers, RepairParts и History.
        /// </summary>
        private void InitializeTestDatabase()
        {
            using (var cmd = new SQLiteCommand(connection))
            {
                // Таблица Users
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        UserID INTEGER PRIMARY KEY,
                        Username TEXT UNIQUE,
                        Password TEXT,
                        AccessLevel TEXT
                    );";
                cmd.ExecuteNonQuery();

                // Таблица EquipmentInventory
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS EquipmentInventory (
                        InventoryID INTEGER PRIMARY KEY,
                        EquipmentName TEXT,
                        ModelNumber TEXT,
                        Location TEXT,
                        Quantity INTEGER,
                        Status TEXT,
                        LastMaintenanceDate DATE
                    );";
                cmd.ExecuteNonQuery();

                // Таблица SpareParts
                cmd.CommandText = @"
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
                cmd.ExecuteNonQuery();

                // Таблица Invoices
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Invoices (
                        InvoiceNumber INTEGER PRIMARY KEY,
                        InvoiceDate DATE,
                        Supplier TEXT,
                        Recipient TEXT,
                        TotalAmount REAL,
                        Comments TEXT
                    );";
                cmd.ExecuteNonQuery();

                // Таблица InvoiceItems
                cmd.CommandText = @"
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
                cmd.ExecuteNonQuery();

                // Таблица Workers
                cmd.CommandText = @"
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
                cmd.ExecuteNonQuery();

                // Таблица EmployeeTransfers (с нужным столбцом Comments)
                cmd.CommandText = @"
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
                cmd.ExecuteNonQuery();

                // Таблица Repairs (с полем EquipmentModel, как в вашем коде)
                cmd.CommandText = @"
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
                cmd.ExecuteNonQuery();

                // Таблица EquipmentTransfers
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS EquipmentTransfers (
                        TransferID INTEGER PRIMARY KEY,
                        InventoryID INTEGER,
                        TransferDate DATE,
                        NewDepartment TEXT,
                        Reason TEXT,
                        Quantity INTEGER,
                        FOREIGN KEY (InventoryID) REFERENCES EquipmentInventory(InventoryID)
                    );";
                cmd.ExecuteNonQuery();

                // Таблица RepairParts
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS RepairParts (
                        RepairPartID INTEGER PRIMARY KEY,
                        RepairID INTEGER,
                        PartID INTEGER,
                        Quantity INTEGER,
                        FOREIGN KEY (RepairID) REFERENCES Repairs(RepairID),
                        FOREIGN KEY (PartID) REFERENCES SpareParts(PartID)
                    );";
                cmd.ExecuteNonQuery();

                // Таблица History
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS History (
                        ChangeID INTEGER PRIMARY KEY,
                        ChangeDate DATE,
                        Query TEXT,
                        Description TEXT
                    );";
                cmd.ExecuteNonQuery();

                // Если нужны триггеры, их можно добавить здесь. Для тестов можно их опустить.
            }
        }

        [TestCleanup]
        public void Cleanup()
        {
            connection.Close();
        }

        [TestMethod]
        public void CreateEmployeeTransferForm_ReturnsEmployeeTransferInstance()
        {
            // Arrange – создаем фабрику с переданным соединением.
            var factory = new FormFactory(connection);

            // Act – запрашиваем создание формы типа EmployeeTransfer.
            Form form = factory.CreateForm(FormType.EmployeeTransfer);

            // Assert – проверяем, что созданная форма не равна null и имеет ожидаемый тип.
            Assert.IsNotNull(form, "Созданная форма не должна быть null.");
            // Если класс называется иначе, замените EmployeeTransfer на корректное имя.
            Assert.IsInstanceOfType(form, typeof(EmployeeTransfer), "Ожидаемый тип EmployeeTransfer.");
        }

        [TestMethod]
        public void CreateRepairForm_ReturnsRepairFormInstance()
        {
            // Arrange
            var factory = new FormFactory(connection);

            // Act – создаем форму типа Repair.
            Form form = factory.CreateForm(FormType.Repair);

            // Assert – проверяем корректное создание формы.
            Assert.IsNotNull(form, "Созданная форма не должна быть null.");
            Assert.IsInstanceOfType(form, typeof(RepairForm), "Ожидаемый тип RepairForm.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateForm_InvalidFormType_ThrowsArgumentException()
        {
            // Arrange
            var factory = new FormFactory(connection);

            // Act – передаем недопустимое значение типа формы.
            Form form = factory.CreateForm((FormType)999);

            // Assert – выполнение проверки происходит через ExpectedException.
        }
    }
}
