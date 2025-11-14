namespace TicketWinFormsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvTickets = new DataGridView();
            Date = new DataGridViewTextBoxColumn();
            SeatType = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            lblDate = new Label();
            cmbType = new ComboBox();
            dtpDate = new DateTimePicker();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            nudQuantity = new NumericUpDown();
            btnAdd = new Button();
            btnRemove = new Button();
            btnDaySales = new Button();
            btnAverage = new Button();
            btnMinDay = new Button();
            groupBoxReports = new GroupBox();
            txtResult = new TextBox();
            lblResult = new Label();
            lblDay = new Label();
            lblEnd = new Label();
            dtpReportDay = new DateTimePicker();
            lblStart = new Label();
            lblType = new Label();
            lblQuantity = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            groupBoxReports.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Columns.AddRange(new DataGridViewColumn[] { Date, SeatType, Quantity });
            dgvTickets.Location = new Point(12, 160);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.Size = new Size(430, 115);
            dgvTickets.TabIndex = 0;
            // 
            // Date
            // 
            Date.HeaderText = "Дата";
            Date.MinimumWidth = 6;
            Date.Name = "Date";
            Date.Width = 125;
            // 
            // SeatType
            // 
            SeatType.HeaderText = "Тип места";
            SeatType.MinimumWidth = 6;
            SeatType.Name = "SeatType";
            SeatType.Width = 125;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Количество";
            Quantity.MinimumWidth = 6;
            Quantity.Name = "Quantity";
            Quantity.Width = 125;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(12, 17);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(44, 20);
            lblDate.TabIndex = 1;
            lblDate.Text = "Дата:";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(108, 45);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(334, 28);
            cmbType.TabIndex = 3;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(108, 12);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(334, 27);
            dtpDate.TabIndex = 4;
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(157, 57);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(267, 27);
            dtpStart.TabIndex = 5;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(157, 90);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(267, 27);
            dtpEnd.TabIndex = 6;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(108, 79);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(334, 27);
            nudQuantity.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 112);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(211, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(229, 112);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(213, 29);
            btnRemove.TabIndex = 9;
            btnRemove.Text = "Удалить выбранную";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click_1;
            // 
            // btnDaySales
            // 
            btnDaySales.Location = new Point(6, 132);
            btnDaySales.Name = "btnDaySales";
            btnDaySales.Size = new Size(158, 29);
            btnDaySales.TabIndex = 10;
            btnDaySales.Text = "Продажи за день";
            btnDaySales.UseVisualStyleBackColor = true;
            // 
            // btnAverage
            // 
            btnAverage.Location = new Point(170, 132);
            btnAverage.Name = "btnAverage";
            btnAverage.Size = new Size(254, 29);
            btnAverage.TabIndex = 11;
            btnAverage.Text = "Средние продажи по местам";
            btnAverage.UseVisualStyleBackColor = true;
            // 
            // btnMinDay
            // 
            btnMinDay.Location = new Point(6, 167);
            btnMinDay.Name = "btnMinDay";
            btnMinDay.Size = new Size(202, 29);
            btnMinDay.TabIndex = 12;
            btnMinDay.Text = "Минимальные продажи";
            btnMinDay.UseVisualStyleBackColor = true;
            // 
            // groupBoxReports
            // 
            groupBoxReports.Controls.Add(txtResult);
            groupBoxReports.Controls.Add(lblResult);
            groupBoxReports.Controls.Add(lblDay);
            groupBoxReports.Controls.Add(lblEnd);
            groupBoxReports.Controls.Add(dtpReportDay);
            groupBoxReports.Controls.Add(lblStart);
            groupBoxReports.Controls.Add(btnMinDay);
            groupBoxReports.Controls.Add(dtpStart);
            groupBoxReports.Controls.Add(btnAverage);
            groupBoxReports.Controls.Add(dtpEnd);
            groupBoxReports.Controls.Add(btnDaySales);
            groupBoxReports.Location = new Point(12, 293);
            groupBoxReports.Name = "groupBoxReports";
            groupBoxReports.Size = new Size(430, 269);
            groupBoxReports.TabIndex = 13;
            groupBoxReports.TabStop = false;
            groupBoxReports.Text = "Анализ продаж";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(10, 229);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(414, 27);
            txtResult.TabIndex = 16;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(10, 206);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(78, 20);
            lblResult.TabIndex = 20;
            lblResult.Text = "Результат:";
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Location = new Point(6, 28);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(118, 20);
            lblDay.TabIndex = 16;
            lblDay.Text = "Выберите день:";
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(6, 95);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(120, 20);
            lblEnd.TabIndex = 19;
            lblEnd.Text = "Конец периода:";
            // 
            // dtpReportDay
            // 
            dtpReportDay.Location = new Point(157, 23);
            dtpReportDay.Name = "dtpReportDay";
            dtpReportDay.Size = new Size(267, 27);
            dtpReportDay.TabIndex = 17;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(6, 62);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(128, 20);
            lblStart.TabIndex = 18;
            lblStart.Text = "Начало периода:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(12, 48);
            lblType.Name = "lblType";
            lblType.Size = new Size(82, 20);
            lblType.TabIndex = 14;
            lblType.Text = "Тип места:";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(12, 81);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(93, 20);
            lblQuantity.TabIndex = 15;
            lblQuantity.Text = "Количество:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 573);
            Controls.Add(lblQuantity);
            Controls.Add(lblType);
            Controls.Add(groupBoxReports);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(nudQuantity);
            Controls.Add(dtpDate);
            Controls.Add(cmbType);
            Controls.Add(lblDate);
            Controls.Add(dgvTickets);
            Name = "MainForm";
            Text = "Учет продаж билетов";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            groupBoxReports.ResumeLayout(false);
            groupBoxReports.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTickets;
        private Label lblDate;
        private ComboBox cmbType;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private NumericUpDown nudQuantity;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnDaySales;
        private Button btnAverage;
        private Button btnMinDay;
        private GroupBox groupBoxReports;
        private Label lblType;
        private Label lblQuantity;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn SeatType;
        private DataGridViewTextBoxColumn Quantity;
        private Label lblDay;
        private DateTimePicker dtpReportDay;
        private Label lblStart;
        private Label lblEnd;
        private Label lblResult;
        private TextBox txtResult;
    }
}
