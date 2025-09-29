using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.Windows.Forms;

namespace MaintenanceHub
{
    // Перечисление для определения типов форм
    public enum FormType
    {
        EmployeeTransfer,
        Repair,
        Invoices,
        MasterStat,
        WorkerList,
        ChangeHistory,
        DataBase
    }

    // Класс-фабрика для создания форм
    public class FormFactory
    {
        private SQLiteConnection connection;

        public FormFactory(SQLiteConnection connection)
        {
            this.connection = connection;
            Debug.WriteLine("[FormFactory] Фабрика инициализирована с подключением к базе данных.");
        }

        public Form CreateForm(FormType type)
        {
            Debug.WriteLine($"[FormFactory] Запрос создания формы типа: {type}");
            switch (type)
            {
                case FormType.EmployeeTransfer:
                    Debug.WriteLine("[FormFactory] Создаётся EmployeeTransfer");
                    return new EmployeeTransfer(connection); // класс из EmployeeTransfer.cs
                case FormType.Repair:
                    Debug.WriteLine("[FormFactory] Создаётся RepairForm");
                    return new RepairForm(connection); // класс из RepairForm.cs
                case FormType.Invoices:
                    Debug.WriteLine("[FormFactory] Создаётся InvoicesForm");
                    return new InvoicesForm(connection); // класс из InvoicesForm.cs
                case FormType.MasterStat:
                    Debug.WriteLine("[FormFactory] Создаётся MasterStat");
                    return new MasterStat(connection); // класс из MasterStat.cs
                case FormType.WorkerList:
                    Debug.WriteLine("[FormFactory] Создаётся WorkerList");
                    return new WorkerList(connection); // класс из WorkerList.cs
                case FormType.ChangeHistory:
                    Debug.WriteLine("[FormFactory] Создаётся ChangeHistory");
                    return new ChangeHistory(connection); // класс из ChangeHistory.cs
                case FormType.DataBase:
                    Debug.WriteLine("[FormFactory] Создаётся DataBaseForm");
                    return new DataBaseForm(connection); // класс из DataBaseForm.cs
                default:
                    Debug.WriteLine("[FormFactory] Неизвестный тип формы!");
                    throw new ArgumentException("Неизвестный тип формы");
            }
        }
    }
}
