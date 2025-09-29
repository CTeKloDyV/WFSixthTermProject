namespace MaintenanceHub
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.главноеМенюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оборудованиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.учётОборудованияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.перемещениеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ремонтToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.запчастиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.учётЗапчастейToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.накладныеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сотрудникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.списокРабочихToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.статистикаМастерскойToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.перемещениеСотрудниковToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оСистемеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.администраторToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.базаДанныхToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.историяИзмененияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.экспортToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.главноеМенюToolStripMenuItem,
            this.оборудованиеToolStripMenuItem,
            this.запчастиToolStripMenuItem,
            this.сотрудникиToolStripMenuItem,
            this.оСистемеToolStripMenuItem,
            this.администраторToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(839, 24);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // главноеМенюToolStripMenuItem
            // 
            this.главноеМенюToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.главноеМенюToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.главноеМенюToolStripMenuItem.Name = "главноеМенюToolStripMenuItem";
            this.главноеМенюToolStripMenuItem.Size = new System.Drawing.Size(102, 20);
            this.главноеМенюToolStripMenuItem.Text = "Главное Меню";
            this.главноеМенюToolStripMenuItem.Click += new System.EventHandler(this.главноеМенюToolStripMenuItem_Click);
            // 
            // оборудованиеToolStripMenuItem
            // 
            this.оборудованиеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.учётОборудованияToolStripMenuItem,
            this.перемещениеToolStripMenuItem,
            this.ремонтToolStripMenuItem});
            this.оборудованиеToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.оборудованиеToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.оборудованиеToolStripMenuItem.Name = "оборудованиеToolStripMenuItem";
            this.оборудованиеToolStripMenuItem.Size = new System.Drawing.Size(98, 20);
            this.оборудованиеToolStripMenuItem.Text = "Оборудование";
            // 
            // учётОборудованияToolStripMenuItem
            // 
            this.учётОборудованияToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.учётОборудованияToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.учётОборудованияToolStripMenuItem.Name = "учётОборудованияToolStripMenuItem";
            this.учётОборудованияToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.учётОборудованияToolStripMenuItem.Text = "Учёт Оборудования";
            this.учётОборудованияToolStripMenuItem.Click += new System.EventHandler(this.учётОборудованияToolStripMenuItem_Click);
            // 
            // перемещениеToolStripMenuItem
            // 
            this.перемещениеToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.перемещениеToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.перемещениеToolStripMenuItem.Name = "перемещениеToolStripMenuItem";
            this.перемещениеToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.перемещениеToolStripMenuItem.Text = "Перемещение";
            this.перемещениеToolStripMenuItem.Click += new System.EventHandler(this.перемещениеToolStripMenuItem_Click);
            // 
            // ремонтToolStripMenuItem
            // 
            this.ремонтToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.ремонтToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.ремонтToolStripMenuItem.Name = "ремонтToolStripMenuItem";
            this.ремонтToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.ремонтToolStripMenuItem.Text = "Ремонт";
            this.ремонтToolStripMenuItem.Click += new System.EventHandler(this.ремонтToolStripMenuItem_Click);
            // 
            // запчастиToolStripMenuItem
            // 
            this.запчастиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.учётЗапчастейToolStripMenuItem,
            this.накладныеToolStripMenuItem});
            this.запчастиToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.запчастиToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.запчастиToolStripMenuItem.Name = "запчастиToolStripMenuItem";
            this.запчастиToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.запчастиToolStripMenuItem.Text = "Запчасти";
            // 
            // учётЗапчастейToolStripMenuItem
            // 
            this.учётЗапчастейToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.учётЗапчастейToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.учётЗапчастейToolStripMenuItem.Name = "учётЗапчастейToolStripMenuItem";
            this.учётЗапчастейToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.учётЗапчастейToolStripMenuItem.Text = "Учёт Запчастей";
            this.учётЗапчастейToolStripMenuItem.Click += new System.EventHandler(this.учётЗапчастейToolStripMenuItem_Click);
            // 
            // накладныеToolStripMenuItem
            // 
            this.накладныеToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.накладныеToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.накладныеToolStripMenuItem.Name = "накладныеToolStripMenuItem";
            this.накладныеToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.накладныеToolStripMenuItem.Text = "Накладные";
            this.накладныеToolStripMenuItem.Click += new System.EventHandler(this.накладныеToolStripMenuItem_Click);
            // 
            // сотрудникиToolStripMenuItem
            // 
            this.сотрудникиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.списокРабочихToolStripMenuItem,
            this.статистикаМастерскойToolStripMenuItem,
            this.перемещениеСотрудниковToolStripMenuItem});
            this.сотрудникиToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.сотрудникиToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            this.сотрудникиToolStripMenuItem.Size = new System.Drawing.Size(86, 20);
            this.сотрудникиToolStripMenuItem.Text = "Сотрудники";
            // 
            // списокРабочихToolStripMenuItem
            // 
            this.списокРабочихToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.списокРабочихToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.списокРабочихToolStripMenuItem.Name = "списокРабочихToolStripMenuItem";
            this.списокРабочихToolStripMenuItem.Size = new System.Drawing.Size(210, 22);
            this.списокРабочихToolStripMenuItem.Text = "Список рабочих";
            this.списокРабочихToolStripMenuItem.Click += new System.EventHandler(this.списокРабочихToolStripMenuItem_Click);
            // 
            // статистикаМастерскойToolStripMenuItem
            // 
            this.статистикаМастерскойToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.статистикаМастерскойToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.статистикаМастерскойToolStripMenuItem.Name = "статистикаМастерскойToolStripMenuItem";
            this.статистикаМастерскойToolStripMenuItem.Size = new System.Drawing.Size(210, 22);
            this.статистикаМастерскойToolStripMenuItem.Text = "Статистика Мастерской";
            this.статистикаМастерскойToolStripMenuItem.Click += new System.EventHandler(this.статистикаМастерскойToolStripMenuItem_Click);
            // 
            // перемещениеСотрудниковToolStripMenuItem
            // 
            this.перемещениеСотрудниковToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.перемещениеСотрудниковToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.перемещениеСотрудниковToolStripMenuItem.Name = "перемещениеСотрудниковToolStripMenuItem";
            this.перемещениеСотрудниковToolStripMenuItem.Size = new System.Drawing.Size(210, 22);
            this.перемещениеСотрудниковToolStripMenuItem.Text = "Перемещение";
            this.перемещениеСотрудниковToolStripMenuItem.Click += new System.EventHandler(this.перемещениеСотрудниковToolStripMenuItem_Click);
            // 
            // оСистемеToolStripMenuItem
            // 
            this.оСистемеToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.оСистемеToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.оСистемеToolStripMenuItem.Name = "оСистемеToolStripMenuItem";
            this.оСистемеToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
            this.оСистемеToolStripMenuItem.Text = "О Системе";
            this.оСистемеToolStripMenuItem.Click += new System.EventHandler(this.оСистемеToolStripMenuItem_Click);
            // 
            // администраторToolStripMenuItem
            // 
            this.администраторToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.базаДанныхToolStripMenuItem,
            this.историяИзмененияToolStripMenuItem,
            this.экспортToolStripMenuItem});
            this.администраторToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.администраторToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.администраторToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.администраторToolStripMenuItem.Name = "администраторToolStripMenuItem";
            this.администраторToolStripMenuItem.Size = new System.Drawing.Size(107, 20);
            this.администраторToolStripMenuItem.Text = "Администратор";
            // 
            // базаДанныхToolStripMenuItem
            // 
            this.базаДанныхToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.базаДанныхToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.базаДанныхToolStripMenuItem.Name = "базаДанныхToolStripMenuItem";
            this.базаДанныхToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.базаДанныхToolStripMenuItem.Text = "База Данных";
            this.базаДанныхToolStripMenuItem.Click += new System.EventHandler(this.базаДанныхToolStripMenuItem_Click);
            // 
            // историяИзмененияToolStripMenuItem
            // 
            this.историяИзмененияToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.историяИзмененияToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.историяИзмененияToolStripMenuItem.Name = "историяИзмененияToolStripMenuItem";
            this.историяИзмененияToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.историяИзмененияToolStripMenuItem.Text = "История Изменения";
            this.историяИзмененияToolStripMenuItem.Click += new System.EventHandler(this.историяИзмененияToolStripMenuItem_Click);
            // 
            // экспортToolStripMenuItem
            // 
            this.экспортToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(72)))), ((int)(((byte)(102)))));
            this.экспортToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.экспортToolStripMenuItem.Name = "экспортToolStripMenuItem";
            this.экспортToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.экспортToolStripMenuItem.Text = "Экспорт";
            this.экспортToolStripMenuItem.Click += new System.EventHandler(this.экспортToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(189)))), ((int)(((byte)(188)))));
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.groupBox1.Location = new System.Drawing.Point(13, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(814, 317);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Сводка";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(102)))), ((int)(((byte)(88)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(7, 20);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(801, 291);
            this.dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.ClientSize = new System.Drawing.Size(839, 357);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Production Accounting Program (MaintenanceHub)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem главноеМенюToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оборудованиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem учётОборудованияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem перемещениеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ремонтToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem запчастиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem учётЗапчастейToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem накладныеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сотрудникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem списокРабочихToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem администраторToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оСистемеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem перемещениеСотрудниковToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem базаДанныхToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem историяИзмененияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem экспортToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem статистикаМастерскойToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

