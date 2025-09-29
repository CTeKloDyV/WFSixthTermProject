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

namespace MaintenanceHub
{
    public partial class ChangeHistory : Form
    {
        private SQLiteConnection connection;

        public ChangeHistory(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection; // Инициализация соединения переданного в конструктор
            InitializeChangeHistory();
        }

        private void InitializeChangeHistory()
        {
            // Настройка DataGridView
            dataGridViewHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            LoadChangeHistory();
        }

        private void LoadChangeHistory()
        {
            // Загрузка данных из таблицы History в DataGridView
            DataTable dataTable = new DataTable();
            string query = "SELECT * FROM History";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            dataGridViewHistory.DataSource = dataTable;
            dataGridViewHistory.Refresh();
            dataGridViewHistory.AutoResizeColumns();

            // Установка заголовков столбцов на русском языке
            if (dataGridViewHistory.Columns.Contains("ChangeID"))
                dataGridViewHistory.Columns["ChangeID"].HeaderText = "ID Изменения";
            if (dataGridViewHistory.Columns.Contains("ChangeDate"))
                dataGridViewHistory.Columns["ChangeDate"].HeaderText = "Дата Изменения";
            if (dataGridViewHistory.Columns.Contains("Query"))
                dataGridViewHistory.Columns["Query"].HeaderText = "Запрос";
            if (dataGridViewHistory.Columns.Contains("Description"))
                dataGridViewHistory.Columns["Description"].HeaderText = "Описание";
        }
    }
}
