using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel; // Требуется установить через NuGet
using System.Collections.Generic;
namespace MaintenanceHub
{
    public partial class InvoicesForm : Form
    {
        private SQLiteConnection connection;

        public InvoicesForm(SQLiteConnection existingConnection)
        {
            InitializeComponent();
            connection = existingConnection;
            InitializeComboBoxes();
            InitializeTextBoxHints();
            LoadInvoicesDataGrid();
            InitializeItemsDataGrid();
            textBox2.ReadOnly = true; // Общее поле только для чтения

            // Настраиваем событие поиска по накладным через textBoxSearch
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
        }

        #region Инициализация

        private void InitializeComboBoxes()
        {
            comboBox4.Items.AddRange(new string[] { "Регистрационный", "Корректировочный" });
            comboBox4.SelectedIndex = 0;
            comboBox1.Items.AddRange(new string[] { "Получатель 1", "Получатель 2", "Получатель 3" });
            comboBox1.SelectedIndex = 0;
            comboBox2.Items.AddRange(new string[] { "Поставщик 1", "Поставщик 2", "Поставщик 3" });
            comboBox2.SelectedIndex = 0;
        }

        private void InitializeTextBoxHints()
        {
            SetTextBoxHint(textBox1, "Пример: 1001"); // Номер накладной вводится вручную
            SetTextBoxHint(textBox2, "0,00");
            SetRichTextBoxHint(richTextBox1, "Введите комментарии");
        }

        private void SetTextBoxHint(TextBox tb, string hint)
        {
            tb.Tag = hint;
            tb.Text = hint;
            tb.ForeColor = SystemColors.GrayText;
            tb.Enter += textBox_Enter;
        }

        private void SetRichTextBoxHint(RichTextBox rtb, string hint)
        {
            rtb.Tag = hint;
            rtb.Text = hint;
            rtb.ForeColor = SystemColors.GrayText;
            rtb.Enter += richTextBox_Enter;
            rtb.Leave += richTextBox_Leave;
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

        }

        private void richTextBox_Enter(object sender, EventArgs e)
        {
            RichTextBox rtb = sender as RichTextBox;
            if (rtb != null && rtb.Tag != null && rtb.Text == rtb.Tag.ToString())
            {
                rtb.Text = "";
                rtb.ForeColor = SystemColors.WindowText;
            }
        }

        private void richTextBox_Leave(object sender, EventArgs e)
        {
            RichTextBox rtb = sender as RichTextBox;
            if (rtb != null && string.IsNullOrWhiteSpace(rtb.Text))
            {
                rtb.Text = rtb.Tag.ToString();
                rtb.ForeColor = SystemColors.GrayText;
            }
        }
        #endregion

        #region Загрузка накладных и товаров

        private void LoadInvoicesDataGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Invoices";
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            dataGridView1.DataSource = dt;
            dataGridView1.Refresh();
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Русские заголовки
            if (dt.Columns.Contains("InvoiceNumber"))
                dataGridView1.Columns["InvoiceNumber"].HeaderText = "Номер накладной";
            if (dt.Columns.Contains("InvoiceDate"))
                dataGridView1.Columns["InvoiceDate"].HeaderText = "Дата";
            if (dt.Columns.Contains("Supplier"))
                dataGridView1.Columns["Supplier"].HeaderText = "Поставщик";
            if (dt.Columns.Contains("Recipient"))
                dataGridView1.Columns["Recipient"].HeaderText = "Получатель";
            if (dt.Columns.Contains("TotalAmount"))
                dataGridView1.Columns["TotalAmount"].HeaderText = "Общая сумма";
            if (dt.Columns.Contains("Comments"))
                dataGridView1.Columns["Comments"].HeaderText = "Комментарии";
        }

        private void InitializeItemsDataGrid()
        {
            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("PartName", "Название запчасти");
            dataGridView2.Columns.Add("ModelNumber", "Номер модели");
            dataGridView2.Columns.Add("Quantity", "Количество");
            dataGridView2.Columns.Add("Price", "Цена");
            dataGridView2.Columns.Add("Location", "Расположение");
            dataGridView2.Columns.Add("Supplier", "Поставщик");
            dataGridView2.Columns.Add("Condition", "Состояние");

            dataGridView2.CellValueChanged += dataGridView2_CellValueChanged;
        }

        private void LoadInvoiceItems(int invoiceNumber)
        {
            DataTable dt = new DataTable();
            string query = "SELECT PartName, ModelNumber, Quantity, Price, Location, Supplier, Condition FROM InvoiceItems WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            dataGridView2.Rows.Clear();
            foreach (DataRow row in dt.Rows)
            {
                dataGridView2.Rows.Add(
                    row["PartName"],
                    row["ModelNumber"],
                    row["Quantity"],
                    row["Price"],
                    row["Location"],
                    row["Supplier"],
                    row["Condition"]
                );
            }
            UpdateTotalAmount();
        }

        private void dataGridView2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView2.Columns["Price"].Index ||
                e.ColumnIndex == dataGridView2.Columns["Quantity"].Index)
            {
                try
                {
                    UpdateTotalAmount();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Введите корректные значения для цены и количества.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Price"].Value != null && row.Cells["Quantity"].Value != null)
                {
                    if (decimal.TryParse(row.Cells["Price"].Value.ToString(), out decimal price) &&
                        int.TryParse(row.Cells["Quantity"].Value.ToString(), out int qty))
                    {
                        total += price * qty;
                    }
                    else
                    {
                        MessageBox.Show("Введите корректные значения для цены и количества.");
                        return;
                    }
                }
            }
            textBox2.Text = total.ToString("F2");
        }
        #endregion

        #region Поиск и удаление накладной

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = String.Empty;
                return;
            }
            string filter = string.Format("CONVERT(InvoiceNumber, 'System.String') LIKE '%{0}%' OR " +
                                          "Supplier LIKE '%{0}%' OR " +
                                          "Recipient LIKE '%{0}%' OR " +
                                          "CONVERT(TotalAmount, 'System.String') LIKE '%{0}%' OR " +
                                          "Comments LIKE '%{0}%'",
                                          searchText.Replace("'", "''"));
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = filter;
        }
        // Этот метод загружает основные данные накладной и заполняет соответствующие элементы управления
        private void LoadInvoiceDetails(int invoiceNumber)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Invoices WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                // Заполняем элементы формы данными накладной
                // Предполагается, что у вас есть такие элементы:
                // dateTimePicker1 – для даты накладной;
                // comboBox2 – для поставщика;
                // comboBox1 – для получателя;
                // textBox2 – для общей суммы (TotalAmount);
                // richTextBox1 – для комментариев.
                dateTimePicker1.Value = DateTime.TryParse(row["InvoiceDate"].ToString(), out DateTime invDate) ? invDate : DateTime.Now;
                comboBox2.SelectedItem = row["Supplier"].ToString();
                comboBox1.SelectedItem = row["Recipient"].ToString();
                textBox2.Text = row["TotalAmount"].ToString();
                richTextBox1.Text = row["Comments"].ToString();
            }
            else
            {
                MessageBox.Show("Накладная с указанным номером не найдена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = tb.Tag.ToString();
                tb.ForeColor = SystemColors.GrayText;
            }
            // Если выбран тип бланка "Корректировочный" и поле не пустое, пытаемся загрузить данные накладной
            if (comboBox4.SelectedItem != null &&
                comboBox4.SelectedItem.ToString() == "Корректировочный" &&
                !string.IsNullOrWhiteSpace(tb.Text))
            {
                if (int.TryParse(tb.Text, out int invoiceNumber))
                {
                    // Загрузка основных данных накладной
                    LoadInvoiceDetails(invoiceNumber);
                    // Загрузка списка товаров накладной в dataGridView2
                    LoadInvoiceItems(invoiceNumber);
                }
                else
                {
                    MessageBox.Show("Введите корректный номер накладной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите накладную для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int invoiceNumber = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["InvoiceNumber"].Value);

            string checkQuery = "SELECT COUNT(*) FROM Invoices WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(checkQuery, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 0)
                {
                    MessageBox.Show("Накладная не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string deleteInvoiceQuery = "DELETE FROM Invoices WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteInvoiceQuery, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                cmd.ExecuteNonQuery();
            }
            string deleteItemsQuery = "DELETE FROM InvoiceItems WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteItemsQuery, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Накладная успешно удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadInvoicesDataGrid();
        }
        #endregion

        #region Экспорт накладной в Excel

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int invoiceNumber))
            {
                MessageBox.Show("Введите корректный номер накладной для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                ExportInvoiceToExcel(invoiceNumber);
                MessageBox.Show("Накладная успешно экспортирована в Excel.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportInvoiceToExcel(int invoiceNumber)
        {
            // Получаем данные накладной и товаров по указанному номеру
            DataTable invoiceDT = GetInvoice(invoiceNumber);
            DataTable itemsDT = GetInvoiceItems(invoiceNumber);

            if (invoiceDT.Rows.Count == 0)
                throw new Exception("Данные накладной не найдены.");
            if (itemsDT.Rows.Count == 0)
                throw new Exception("Данные товаров не найдены.");

            // Словари для замены английских заголовков на русские
            var invoiceHeaderMapping = new Dictionary<string, string>()
    {
        { "InvoiceNumber", "Номер накладной" },
        { "InvoiceDate", "Дата накладной" },
        { "Supplier", "Поставщик" },
        { "Recipient", "Получатель" },
        { "TotalAmount", "Общая сумма" },
        { "Comments", "Комментарии" }
    };

            var itemsHeaderMapping = new Dictionary<string, string>()
    {
        { "PartName", "Название запчасти" },
        { "ModelNumber", "Номер модели" },
        { "Quantity", "Количество" },
        { "Price", "Цена" },
        { "Location", "Расположение" },
        { "Supplier", "Поставщик" },
        { "Condition", "Состояние" }
    };

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                // Формируем текст шапки, который будет использоваться на обоих листах
                string headerText = $"MaintenanceHub(Мастерская) - {DateTime.Now:dd.MM.yyyy}";

                // Лист "Накладная"
                var wsInvoice = workbook.Worksheets.Add("Накладная");

                // Добавляем шапку (первая строка)
                wsInvoice.Cell(1, 1).Value = headerText;
                wsInvoice.Range(1, 1, 1, invoiceDT.Columns.Count).Merge();
                wsInvoice.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                wsInvoice.Cell(1, 1).Style.Font.Bold = true;
                wsInvoice.Cell(1, 1).Style.Font.FontSize = 14;

                // Записываем заголовки для накладной (начинаем со второй строки)
                for (int i = 0; i < invoiceDT.Columns.Count; i++)
                {
                    string colName = invoiceDT.Columns[i].ColumnName;
                    string header;
                    if (!invoiceHeaderMapping.TryGetValue(colName, out header))
                    {
                        header = colName; // Если преобразование не найдено, используем оригинальное имя
                    }
                    wsInvoice.Cell(2, i + 1).Value = header;
                }

                // Записываем данные накладной, начиная с третьей строки
                for (int r = 0; r < invoiceDT.Rows.Count; r++)
                {
                    for (int c = 0; c < invoiceDT.Columns.Count; c++)
                    {
                        wsInvoice.Cell(r + 3, c + 1).Value = invoiceDT.Rows[r][c]?.ToString();
                    }
                }

                // Преобразуем диапазон с заголовками и данными в таблицу (начиная со второй строки)
                var rangeInvoice = wsInvoice.Range(2, 1, invoiceDT.Rows.Count + 2, invoiceDT.Columns.Count);
                rangeInvoice.CreateTable().Theme = ClosedXML.Excel.XLTableTheme.TableStyleMedium2;
                wsInvoice.Columns().AdjustToContents();

                // Лист "Товары накладной"
                var wsItems = workbook.Worksheets.Add("Товары накладной");

                // Добавляем шапку в первой строке
                wsItems.Cell(1, 1).Value = headerText;
                wsItems.Range(1, 1, 1, itemsDT.Columns.Count).Merge();
                wsItems.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                wsItems.Cell(1, 1).Style.Font.Bold = true;
                wsItems.Cell(1, 1).Style.Font.FontSize = 14;

                // Записываем заголовки для товаров (начинаем со второй строки)
                // Записываем заголовки для товаров (начинаем со второй строки)
                for (int i = 0; i < itemsDT.Columns.Count; i++)
                {
                    string colName = itemsDT.Columns[i].ColumnName;
                    string header;
                    if (!itemsHeaderMapping.TryGetValue(colName, out header))
                    {
                        header = colName; // Если преобразование не найдено, используем оригинальное имя
                    }
                    wsItems.Cell(2, i + 1).Value = header;
                }

                // Записываем данные товаров, начиная с третьей строки
                for (int r = 0; r < itemsDT.Rows.Count; r++)
                {
                    for (int c = 0; c < itemsDT.Columns.Count; c++)
                    {
                        wsItems.Cell(r + 3, c + 1).Value = itemsDT.Rows[r][c]?.ToString();
                    }
                }

                // Преобразуем диапазон с заголовками и данными в таблицу (начиная со второй строки)
                var rangeItems = wsItems.Range(2, 1, itemsDT.Rows.Count + 2, itemsDT.Columns.Count);
                rangeItems.CreateTable().Theme = ClosedXML.Excel.XLTableTheme.TableStyleMedium2;
                wsItems.Columns().AdjustToContents();

                // Открываем диалог сохранения файла
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*",
                    FileName = $"Invoice_{invoiceNumber}.xlsx"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(sfd.FileName);
                }
            }
        }

        private DataTable GetInvoice(int invoiceNumber)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Invoices WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        private DataTable GetInvoiceItems(int invoiceNumber)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM InvoiceItems WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        #endregion

        #region Сохранение накладной и пересбор таблицы SpareParts

        // Метод сохранения накладной; имя изменено на btnSave_Click, чтобы совпадало с Designer
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsFieldEmpty(textBox1, "Пример: 1001") ||
                comboBox1.SelectedItem == null ||
                comboBox2.SelectedItem == null ||
                comboBox4.SelectedItem == null ||
                IsFieldEmpty(richTextBox1, "Введите комментарии"))
            {
                MessageBox.Show("Пожалуйста, заполните все основные поля накладной.");
                return;
            }

            try
            {
                string blankType = comboBox4.SelectedItem.ToString();
                if (!int.TryParse(textBox1.Text, out int invoiceNumber))
                {
                    MessageBox.Show("Введите корректный номер накладной.");
                    return;
                }
                string recipient = comboBox1.SelectedItem.ToString();
                string supplier = comboBox2.SelectedItem.ToString();
                DateTime invoiceDate = dateTimePicker1.Value;
                decimal totalAmount = Convert.ToDecimal(textBox2.Text);
                string comments = richTextBox1.Text;

                if (blankType == "Регистрационный")
                {
                    string insertQuery = @"
                        INSERT INTO Invoices (InvoiceNumber, InvoiceDate, Supplier, Recipient, TotalAmount, Comments)
                        VALUES (@InvoiceNumber, @InvoiceDate, @Supplier, @Recipient, @TotalAmount, @Comments)";
                    using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                        cmd.Parameters.AddWithValue("@InvoiceDate", invoiceDate.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Supplier", supplier);
                        cmd.Parameters.AddWithValue("@Recipient", recipient);
                        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmd.Parameters.AddWithValue("@Comments", comments);
                        cmd.ExecuteNonQuery();
                    }
                    SaveInvoiceItems(invoiceNumber);
                    MessageBox.Show("Новая накладная успешно добавлена.");
                }
                else if (blankType == "Корректировочный")
                {
                    string selectQuery = "SELECT TotalAmount FROM Invoices WHERE InvoiceNumber = @InvoiceNumber";
                    decimal currentTotal;
                    using (SQLiteCommand cmd = new SQLiteCommand(selectQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                        object result = cmd.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Накладная с указанным номером не найдена.");
                            return;
                        }
                        currentTotal = Convert.ToDecimal(result);
                    }
                    string updateQuery = @"
                        UPDATE Invoices
                        SET InvoiceDate = @InvoiceDate, Supplier = @Supplier,
                            Recipient = @Recipient, TotalAmount = @TotalAmount, Comments = @Comments
                        WHERE InvoiceNumber = @InvoiceNumber";
                    using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                        cmd.Parameters.AddWithValue("@InvoiceDate", invoiceDate.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Supplier", supplier);
                        cmd.Parameters.AddWithValue("@Recipient", recipient);
                        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmd.Parameters.AddWithValue("@Comments", comments);
                        cmd.ExecuteNonQuery();
                    }
                    SaveInvoiceItems(invoiceNumber);
                    MessageBox.Show("Накладная успешно обновлена.");
                }

                LoadInvoicesDataGrid();
                RebuildSparePartsTable();

                // Очистка полей
                comboBox4.SelectedIndex = 0;
                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 0;
                textBox1.Clear();
                textBox2.Clear();
                dateTimePicker1.Value = DateTime.Now;
                richTextBox1.Clear();
                dataGridView2.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveInvoiceItems(int invoiceNumber)
        {
            // Удаляем старые записи товаров для данной накладной
            string deleteQuery = "DELETE FROM InvoiceItems WHERE InvoiceNumber = @InvoiceNumber";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteQuery, connection))
            {
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                cmd.ExecuteNonQuery();
            }

            // Сохраняем новые записи товаров
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow)
                    continue;
                string partName = row.Cells["PartName"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(partName))
                {
                    MessageBox.Show("Заполните все поля в списке товаров.");
                    return;
                }
                if (!int.TryParse(row.Cells["Quantity"].Value?.ToString(), out int quantity))
                {
                    MessageBox.Show("Введите корректное количество товара.");
                    return;
                }
                if (!decimal.TryParse(row.Cells["Price"].Value?.ToString(), out decimal price))
                {
                    MessageBox.Show("Введите корректную цену товара.");
                    return;
                }
                string modelNumber = row.Cells["ModelNumber"].Value?.ToString();
                string location = row.Cells["Location"].Value?.ToString();
                string supplier = row.Cells["Supplier"].Value?.ToString();
                string condition = row.Cells["Condition"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(partName) || string.IsNullOrWhiteSpace(modelNumber))
                {
                    MessageBox.Show("Отсутствуют необходимые данные для сохранения товаров накладной.");
                    continue;
                }

                string insertQuery = @"
                    INSERT INTO InvoiceItems 
                    (InvoiceNumber, PartName, ModelNumber, Quantity, Price, Location, Supplier, Condition)
                    VALUES 
                    (@InvoiceNumber, @PartName, @ModelNumber, @Quantity, @Price, @Location, @Supplier, @Condition)";
                using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                    cmd.Parameters.AddWithValue("@PartName", partName);
                    cmd.Parameters.AddWithValue("@ModelNumber", modelNumber);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@Supplier", supplier);
                    cmd.Parameters.AddWithValue("@Condition", condition);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void RebuildSparePartsTable()
        {
            // Полное удаление содержимого таблицы SpareParts
            string deleteQuery = "DELETE FROM SpareParts";
            using (SQLiteCommand cmd = new SQLiteCommand(deleteQuery, connection))
            {
                cmd.ExecuteNonQuery();
            }
            // Агрегация товаров из InvoiceItems и пересбор таблицы SpareParts
            string selectQuery = @"
                SELECT PartName, ModelNumber, Location, Supplier, Condition, SUM(Quantity) AS TotalQuantity
                FROM InvoiceItems
                GROUP BY PartName, ModelNumber, Location, Supplier, Condition";
            using (SQLiteCommand selectCmd = new SQLiteCommand(selectQuery, connection))
            using (SQLiteDataReader reader = selectCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string partName = reader["PartName"].ToString();
                    string modelNumber = reader["ModelNumber"].ToString();
                    string location = reader["Location"].ToString();
                    string supplier = reader["Supplier"].ToString();
                    string condition = reader["Condition"].ToString();
                    int totalQuantity = Convert.ToInt32(reader["TotalQuantity"]);

                    string insertQuery = @"
                        INSERT INTO SpareParts 
                        (PartName, ModelNumber, Quantity, Location, EntryDate, Supplier, Condition)
                        VALUES (@PartName, @ModelNumber, @Quantity, @Location, @EntryDate, @Supplier, @Condition)";
                    using (SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@PartName", partName);
                        insertCmd.Parameters.AddWithValue("@ModelNumber", modelNumber);
                        insertCmd.Parameters.AddWithValue("@Quantity", totalQuantity);
                        insertCmd.Parameters.AddWithValue("@Location", location);
                        insertCmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToString("yyyy-MM-dd"));
                        insertCmd.Parameters.AddWithValue("@Supplier", supplier);
                        insertCmd.Parameters.AddWithValue("@Condition", condition);
                        insertCmd.ExecuteNonQuery();
                    }
                }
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
