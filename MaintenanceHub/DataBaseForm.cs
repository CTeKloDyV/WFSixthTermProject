using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;


namespace MaintenanceHub
{
    public partial class DataBaseForm : Form
    {
        private SQLiteConnection connection;
        private int currentIndex = 0;
        private readonly string[] tableNames = {
            "EquipmentInventory",
            "SpareParts",
            "Invoices",
            "InvoiceItems",
            "Workers",
            "EmployeeTransfers",
            "Repairs"
        };

        private readonly string[] tableTitles = {
            "Оборудование",
            "Запчасти",
            "Накладные",
            "Товары по накладной",
            "Рабочие",
            "Перемещение сотрудников",
            "Ремонт"
        };

        private readonly Dictionary<string, Dictionary<string, string>> columnHeaders = new Dictionary<string, Dictionary<string, string>>()
        {
            { "EquipmentInventory", new Dictionary<string, string>
                {
                    { "InventoryID", "ID Оборудования" },
                    { "EquipmentName", "Название Оборудования" },
                    { "ModelNumber", "Номер Модели" },
                    { "Location", "Расположение" },
                    { "Quantity", "Количество" },
                    { "Status", "Статус" },
                    { "LastMaintenanceDate", "Дата Последнего Техобслуживания" }
                }
            },
            { "SpareParts", new Dictionary<string, string>
                {
                    { "PartID", "ID Запчасти" },
                    { "PartName", "Название Запчасти" },
                    { "ModelNumber", "Номер Модели" },
                    { "Quantity", "Количество" },
                    { "Location", "Расположение" },
                    { "EntryDate", "Дата Поступления" },
                    { "Supplier", "Поставщик" },
                    { "Condition", "Состояние" }
                }
            },
            { "Invoices", new Dictionary<string, string>
                {
                    { "InvoiceNumber", "Номер Накладной" },
                    { "InvoiceDate", "Дата Накладной" },
                    { "Supplier", "Поставщик" },
                    { "Recipient", "Получатель" },
                    { "TotalAmount", "Общая Сумма" },
                    { "Comments", "Комментарии" }
                }
            },
            { "InvoiceItems", new Dictionary<string, string>
                {
                    { "InvoiceItemID", "ID Товара по Накладной" },
                    { "InvoiceNumber", "Номер Накладной" },
                    { "PartID", "ID Запчасти" },
                    { "PartName", "Название Запчасти" },
                    { "ModelNumber", "Номер Модели" },
                    { "Quantity", "Количество" },
                    { "Price", "Цена" },
                    { "Location", "Расположение" },
                    { "Supplier", "Поставщик" },
                    { "Condition", "Состояние" }
                }
            },
            { "Workers", new Dictionary<string, string>
                {
                    { "WorkerID", "ID Сотрудника" },
                    { "FullName", "ФИО" },
                    { "Position", "Должность" },
                    { "Department", "Отдел" },
                    { "Status", "Статус" },
                    { "HireDate", "Дата Приема" },
                    { "ContactInfo", "Контактная Информация" }
                }
            },
            { "EmployeeTransfers", new Dictionary<string, string>
                {
                    { "TransferID", "ID Перемещения" },
                    { "WorkerID", "ID Сотрудника" },
                    { "TransferDate", "Дата Перемещения" },
                    { "CurrentDepartment", "Текущий Отдел" },
                    { "NewDepartment", "Новый Отдел" },
                    { "Reason", "Причина" },
                    { "Comments", "Комментарии" }
                }
            },
            { "Repairs", new Dictionary<string, string>
                {
                    { "RepairID", "ID Ремонта" },
                    { "InventoryID", "ID Оборудования" },
                    { "RepairDate", "Дата Ремонта" },
                    { "WorkerID", "ID Ответственного" },
                    { "FaultDescription", "Описание Неисправности" },
                    { "WorkDone", "Выполненные Работы" },
                    { "PartsUsed", "Использованные Запчасти" },
                    { "RepairStatus", "Статус Ремонта" }
                }
            }
        };

        public DataBaseForm(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection;
            LoadTableData();
        }

        private void LoadTableData()
        {
            string tableName = tableNames[currentIndex];
            string tableTitle = tableTitles[currentIndex];

            DataTable tableData = GetTableData(tableName);
            dataGridView1.DataSource = tableData;
            dataGridView1.Refresh();
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            SetColumnHeaders(tableName);

            label1.Text = tableTitle; // Обновление заголовка
        }

        private DataTable GetTableData(string tableName)
        {
            DataTable dataTable = new DataTable();
            string query = $"SELECT * FROM {tableName}";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        private void SetColumnHeaders(string tableName)
        {
            if (columnHeaders.ContainsKey(tableName))
            {
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    if (columnHeaders[tableName].ContainsKey(column.Name))
                    {
                        column.HeaderText = columnHeaders[tableName][column.Name];
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentIndex = (currentIndex + 1) % tableNames.Length;
            LoadTableData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentIndex = (currentIndex - 1 + tableNames.Length) % tableNames.Length;
            LoadTableData();
        }

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            // Формируем имя файла на основе текущей таблицы (удаляем пробелы, чтобы избежать проблем с именем файла)
            string suggestedFileName = tableTitles[currentIndex].Replace(" ", "") + ".xlsx";

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*",
                FileName = suggestedFileName
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportCurrentTableToExcel(saveFileDialog.FileName);
                MessageBox.Show("Текущая таблица успешно экспортирована в Excel.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void ExportCurrentTableToExcel(string filePath)
        {
            // Получаем имя и заголовок текущей таблицы
            string tableName = tableNames[currentIndex];
            string tableTitle = tableTitles[currentIndex];
            DataTable tableData = GetTableData(tableName);

            // Создаем экземпляр Excel приложения
            Excel.Application excelApp = new Excel.Application();
            excelApp.Visible = false;  // Скрываем Excel у пользователя
            Excel.Workbook workbook = excelApp.Workbooks.Add();
            Excel.Worksheet worksheet = workbook.Sheets[1];

            // Устанавливаем имя листа (максимум 31 символ)
            worksheet.Name = tableTitle.Length > 31 ? tableTitle.Substring(0, 31) : tableTitle;

            int totalColumns = tableData.Columns.Count;
            int totalRows = tableData.Rows.Count;

            // Настройка шрифта и выравнивания для листа
            worksheet.Cells.Font.Name = "Calibri";
            worksheet.Cells.Font.Size = 11;

            // Добавляем объединенную ячейку с заголовком отчета в первой строке
            string headerText = $"MaintenanceHub - {tableTitle} - {DateTime.Now:dd.MM.yyyy}";
            Excel.Range headerRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, totalColumns]];
            headerRange.Merge();
            headerRange.Value = headerText;
            headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            headerRange.Font.Bold = true;
            headerRange.Font.Size = 14;
            headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightSteelBlue);

            // Записываем заголовки столбцов на второй строке с русскими именами
            Dictionary<string, string> headers = columnHeaders.ContainsKey(tableName)
                ? columnHeaders[tableName]
                : null;

            Excel.Range headerRowRange = worksheet.Range[worksheet.Cells[2, 1], worksheet.Cells[2, totalColumns]];

            for (int col = 0; col < totalColumns; col++)
            {
                string originalName = tableData.Columns[col].ColumnName;
                string headerName = headers != null && headers.ContainsKey(originalName) ? headers[originalName] : originalName;
                worksheet.Cells[2, col + 1] = headerName;
            }

            // Стилизация заголовков: жирный шрифт, белый текст на синим фоне, выравнивание
            headerRowRange.Font.Bold = true;
            headerRowRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
            headerRowRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(31, 78, 121)); // Dark blue
            headerRowRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            headerRowRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

            // Записываем данные, начиная с третьей строки
            for (int row = 0; row < totalRows; row++)
            {
                for (int col = 0; col < totalColumns; col++)
                {
                    object cellValue = tableData.Rows[row][col];
                    worksheet.Cells[row + 3, col + 1] = cellValue?.ToString() ?? string.Empty;
                }
            }

            // Добавляем границы к таблице: от 2 до (totalRows+2) строки и всех столбцов
            Excel.Range dataRange = worksheet.Range[
                worksheet.Cells[2, 1],
                worksheet.Cells[totalRows + 2, totalColumns]
            ];
            dataRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            dataRange.Borders.Weight = Excel.XlBorderWeight.xlThin;
            dataRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

            // Автоподгонка ширины столбцов по содержимому
            worksheet.Columns.AutoFit();

            try
            {
                workbook.SaveAs(filePath, Excel.XlFileFormat.xlWorkbookDefault);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                workbook.Close(false);
                excelApp.Quit();
            }
        }


    }
}
