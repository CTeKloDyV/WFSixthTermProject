using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MaintenanceHub
{
    public partial class MasterStat : Form
    {
        private SQLiteConnection connection;

        public MasterStat(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection; // Инициализация соединения переданного в конструктор
            InitializeMasterStat();
        }

        private void InitializeMasterStat()
        {
            // Заполнение комбобоксов
            comboBoxDepartment.Items.AddRange(new string[] { "Отдел продаж", "Отдел разработки", "Отдел производства", "Отдел кадров" });
            LoadPartNames();
            LoadRetiredEmployees();
            LoadBestDepartment();
            UpdateGroupBoxTitle();
        }

        private void LoadPartNames()
        {
            string query = "SELECT DISTINCT EquipmentName FROM EquipmentInventory";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        comboBox1.Items.Add(reader["EquipmentName"].ToString());
                    }
                }
            }
        }

        private void LoadRetiredEmployees()
        {
            DataTable dataTable = new DataTable();
            string query = @"
                SELECT WorkerID, FullName, Position, Department, BirthDate, HireDate, ContactInfo,
                date(BirthDate, '+60 years') AS RetirementDate
                FROM Workers
                WHERE date(BirthDate, '+60 years') <= date('now')";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            dataGridViewRetiredEmployees.DataSource = dataTable;
            dataGridViewRetiredEmployees.Refresh();
            dataGridViewRetiredEmployees.AutoResizeColumns();
            dataGridViewRetiredEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Установка заголовков столбцов на русском языке
            if (dataGridViewRetiredEmployees.Columns.Contains("WorkerID"))
                dataGridViewRetiredEmployees.Columns["WorkerID"].HeaderText = "ID Сотрудника";
            if (dataGridViewRetiredEmployees.Columns.Contains("FullName"))
                dataGridViewRetiredEmployees.Columns["FullName"].HeaderText = "ФИО";
            if (dataGridViewRetiredEmployees.Columns.Contains("Position"))
                dataGridViewRetiredEmployees.Columns["Position"].HeaderText = "Должность";
            if (dataGridViewRetiredEmployees.Columns.Contains("Department"))
                dataGridViewRetiredEmployees.Columns["Department"].HeaderText = "Отдел";
            if (dataGridViewRetiredEmployees.Columns.Contains("BirthDate"))
                dataGridViewRetiredEmployees.Columns["BirthDate"].HeaderText = "Дата рождения";
            if (dataGridViewRetiredEmployees.Columns.Contains("HireDate"))
                dataGridViewRetiredEmployees.Columns["HireDate"].HeaderText = "Дата приема на работу";
            if (dataGridViewRetiredEmployees.Columns.Contains("ContactInfo"))
                dataGridViewRetiredEmployees.Columns["ContactInfo"].HeaderText = "Контактная информация";
            if (dataGridViewRetiredEmployees.Columns.Contains("RetirementDate"))
                dataGridViewRetiredEmployees.Columns["RetirementDate"].HeaderText = "Дата выхода на пенсию";
        }

        private void LoadBestDepartment()
        {
            DataTable dataTable = new DataTable();
            string query = @"
                SELECT w.Department, COUNT(*) AS RepairCount
                FROM Repairs r
                JOIN Workers w ON r.WorkerID = w.WorkerID
                GROUP BY w.Department
                ORDER BY RepairCount DESC
                LIMIT 1";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            dataGridViewBestDepartment.DataSource = dataTable;
            dataGridViewBestDepartment.Refresh();
            dataGridViewBestDepartment.AutoResizeColumns();
            dataGridViewBestDepartment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Установка заголовков столбцов на русском языке
            if (dataGridViewBestDepartment.Columns.Contains("Department"))
                dataGridViewBestDepartment.Columns["Department"].HeaderText = "Отдел";
            if (dataGridViewBestDepartment.Columns.Contains("RepairCount"))
                dataGridViewBestDepartment.Columns["RepairCount"].HeaderText = "Количество ремонтов";

            if (dataTable.Rows.Count > 0)
            {
                string bestDepartment = dataTable.Rows[0]["Department"].ToString();
                int repairCount = Convert.ToInt32(dataTable.Rows[0]["RepairCount"]);
                groupBox3.Text = $"Лучшее подразделение: {bestDepartment} ({repairCount} ремонтов)";
            }
            else
            {
                groupBox3.Text = "Лучшее подразделение: данные отсутствуют";
            }
        }

        private void UpdateGroupBoxTitle()
        {
            groupBox2.Text = $"Текущий год: {DateTime.Now.ToShortDateString()}";
        }

        private void buttonGenerateChart_Click(object sender, EventArgs e)
        {
            string partName = comboBox1.SelectedItem?.ToString();
            string department = comboBoxDepartment.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(partName) && !string.IsNullOrEmpty(department))
            {
                GenerateChartForPartAndDepartment(partName, department);
            }
            else if (!string.IsNullOrEmpty(partName))
            {
                GenerateChartForPart(partName);
            }
            else if (!string.IsNullOrEmpty(department))
            {
                GenerateChartForDepartment(department);
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите название детали или выберите подразделение.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateChartForPartAndDepartment(string partName, string department)
        {
            // Получение данных и построение графика для детали и подразделения
            DataTable dataTable = GetPartData(partName, department);
            if (dataTable.Rows.Count > 0)
            {
                DrawChart(dataTable, partName, department);
            }
            else
            {
                MessageBox.Show("Нет данных для указанной детали и подразделения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GenerateChartForPart(string partName)
        {
            // Получение данных и построение графика для детали по всем подразделениям
            DataTable dataTable = GetPartData(partName);
            if (dataTable.Rows.Count > 0)
            {
                DrawChart(dataTable, partName, null);
            }
            else
            {
                MessageBox.Show("Нет данных для указанной детали.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GenerateChartForDepartment(string department)
        {
            // Получение данных и построение графика для всех деталей в подразделении
            DataTable dataTable = GetLocationData(department);
            if (dataTable.Rows.Count > 0)
            {
                DrawChart(dataTable, null, department);
            }
            else
            {
                MessageBox.Show("Нет данных для указанного подразделения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private DataTable GetPartData(string partName, string location = null)
        {
            DataTable dataTable = new DataTable();
            string query = @"
                SELECT strftime('%Y', LastMaintenanceDate) AS Year, SUM(Quantity) AS TotalQuantity
                FROM EquipmentInventory
                WHERE EquipmentName = @PartName
                AND LastMaintenanceDate BETWEEN date('now', '-3 years') AND date('now')";

            if (location != null)
            {
                query += " AND Location = @Location";
            }
            query += " GROUP BY Year";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PartName", partName);
                if (location != null)
                {
                    command.Parameters.AddWithValue("@Location", location);
                }
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        private DataTable GetLocationData(string location)
        {
            DataTable dataTable = new DataTable();
            string query = @"
                SELECT EquipmentName, strftime('%Y', LastMaintenanceDate) AS Year, SUM(Quantity) AS TotalQuantity
                FROM EquipmentInventory
                WHERE Location = @Location
                AND LastMaintenanceDate BETWEEN date('now', '-3 years') AND date('now')
                GROUP BY EquipmentName, Year";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Location", location);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        private void DrawChart(DataTable dataTable, string partName, string department)
        {
            // Очистка предыдущих элементов графика
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();
            chart1.Legends.Clear();

            // Формирование заголовка графика
            string chartTitle = "Общая статистика";
            if (!string.IsNullOrEmpty(partName) && !string.IsNullOrEmpty(department))
                chartTitle = $"Статистика для {partName} в подразделении {department}";
            else if (!string.IsNullOrEmpty(partName))
                chartTitle = $"Статистика для {partName}";
            else if (!string.IsNullOrEmpty(department))
                chartTitle = $"Статистика по подразделению {department}";

            // Добавление заголовка к графику с настройкой шрифта и цвета
            chart1.Titles.Add(chartTitle);
            chart1.Titles[0].Font = new Font("Segoe UI", 16, FontStyle.Bold);
            chart1.Titles[0].ForeColor = Color.Navy;

            // Создание и настройка области графика
            ChartArea chartArea = new ChartArea();
            chartArea.BackColor = Color.WhiteSmoke;
            chartArea.BackGradientStyle = GradientStyle.TopBottom;
            chartArea.BackSecondaryColor = Color.White;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            // Если подписи по оси X накладываются, задаём угол вращения
            chartArea.AxisX.LabelStyle.Angle = 45;
            chartArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            chartArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            chart1.ChartAreas.Add(chartArea);

            // Создание серии и настройка визуального оформления столбцов
            Series series = new Series
            {
                Name = partName ?? "Общая статистика",
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Int32,
                BorderWidth = 2,
                Color = Color.SteelBlue,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.Black
            };
            chart1.Series.Add(series);

            // Определяем, какой столбец использовать для подписей оси X.
            // Если график строится для всех деталей в выбранном подразделении (partName пустой),
            // пробуем использовать столбец "EquipmentName" (или "PartName", если необходимо),
            // иначе – оставляем подписи годом (столбец "Year").
            string labelColumn = "Year";
            if (string.IsNullOrEmpty(partName))
            {
                if (dataTable.Columns.Contains("EquipmentName"))
                    labelColumn = "EquipmentName";
                else if (dataTable.Columns.Contains("PartName"))
                    labelColumn = "PartName";
            }

            // Заполнение серии данными с использованием выбранного столбца для подписей
            foreach (DataRow row in dataTable.Rows)
            {
                string label = row[labelColumn].ToString();
                int totalQuantity = Convert.ToInt32(row["TotalQuantity"]);
                DataPoint point = new DataPoint
                {
                    AxisLabel = label,
                    YValues = new double[] { totalQuantity },
                    ToolTip = $"{label}: {totalQuantity}"
                };
                series.Points.Add(point);
            }

            // Создание и настройка легенды
            Legend legend = new Legend
            {
                Name = "Легенда",
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                BackColor = Color.Transparent
            };
            chart1.Legends.Add(legend);

            series.IsVisibleInLegend = true;
            series.Legend = legend.Name;
        }

    }
}
