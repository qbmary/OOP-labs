namespace Vector3DWinFormsApp
{
    partial class Form1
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
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            txtScalar = new TextBox();
            lblScalar = new Label();
            txtVector2 = new TextBox();
            lblV2 = new Label();
            txtVector1 = new TextBox();
            lblV1 = new Label();
            cmbOperation = new ComboBox();
            grpOperation = new GroupBox();
            btnClear = new Button();
            btnCalculate = new Button();
            grpResult = new GroupBox();
            txtResult = new TextBox();
            groupBox1.SuspendLayout();
            grpOperation.SuspendLayout();
            grpResult.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 11F);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(310, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Vector3D — калькулятор векторов";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtScalar);
            groupBox1.Controls.Add(lblScalar);
            groupBox1.Controls.Add(txtVector2);
            groupBox1.Controls.Add(lblV2);
            groupBox1.Controls.Add(txtVector1);
            groupBox1.Controls.Add(lblV1);
            groupBox1.Location = new Point(12, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(319, 160);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Вектора";
            // 
            // txtScalar
            // 
            txtScalar.Location = new Point(181, 117);
            txtScalar.Name = "txtScalar";
            txtScalar.Size = new Size(125, 27);
            txtScalar.TabIndex = 5;
            txtScalar.Text = "2";
            txtScalar.TextChanged += txtScalar_TextChanged;
            // 
            // lblScalar
            // 
            lblScalar.AutoSize = true;
            lblScalar.Location = new Point(12, 117);
            lblScalar.Name = "lblScalar";
            lblScalar.Size = new Size(61, 20);
            lblScalar.TabIndex = 4;
            lblScalar.Text = "Скаляр:";
            // 
            // txtVector2
            // 
            txtVector2.Location = new Point(181, 80);
            txtVector2.Name = "txtVector2";
            txtVector2.PlaceholderText = "1 2 3";
            txtVector2.Size = new Size(125, 27);
            txtVector2.TabIndex = 3;
            // 
            // lblV2
            // 
            lblV2.AutoSize = true;
            lblV2.Location = new Point(12, 83);
            lblV2.Name = "lblV2";
            lblV2.Size = new Size(115, 20);
            lblV2.TabIndex = 2;
            lblV2.Text = "Вектор 2 (x y z):";
            // 
            // txtVector1
            // 
            txtVector1.Location = new Point(181, 39);
            txtVector1.Name = "txtVector1";
            txtVector1.PlaceholderText = "1 2 3";
            txtVector1.Size = new Size(125, 27);
            txtVector1.TabIndex = 1;
            // 
            // lblV1
            // 
            lblV1.AutoSize = true;
            lblV1.Location = new Point(12, 42);
            lblV1.Name = "lblV1";
            lblV1.Size = new Size(115, 20);
            lblV1.TabIndex = 0;
            lblV1.Text = "Вектор 1 (x y z):";
            // 
            // cmbOperation
            // 
            cmbOperation.FormattingEnabled = true;
            cmbOperation.Items.AddRange(new object[] { "Сложение", "Вычитание", "Умножение на число", "Деление на число", "Длина вектора", "Нормализация", "Скалярное произведение", "Векторное произведение" });
            cmbOperation.Location = new Point(12, 26);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(294, 28);
            cmbOperation.TabIndex = 2;
            // 
            // grpOperation
            // 
            grpOperation.Controls.Add(btnClear);
            grpOperation.Controls.Add(btnCalculate);
            grpOperation.Controls.Add(cmbOperation);
            grpOperation.Location = new Point(12, 203);
            grpOperation.Name = "grpOperation";
            grpOperation.Size = new Size(319, 109);
            grpOperation.TabIndex = 3;
            grpOperation.TabStop = false;
            grpOperation.Text = "Операция";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(181, 67);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 29);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(12, 67);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(115, 29);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Вычислить";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // grpResult
            // 
            grpResult.Controls.Add(txtResult);
            grpResult.Location = new Point(12, 318);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(319, 125);
            grpResult.TabIndex = 4;
            grpResult.TabStop = false;
            grpResult.Text = "Результат:";
            // 
            // txtResult
            // 
            txtResult.Location = new Point(12, 26);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(294, 93);
            txtResult.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 450);
            Controls.Add(grpResult);
            Controls.Add(grpOperation);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpOperation.ResumeLayout(false);
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox groupBox1;
        private Label lblV1;
        private TextBox txtVector1;
        private Label lblV2;
        private TextBox txtVector2;
        private Label lblScalar;
        private TextBox txtScalar;
        private ComboBox cmbOperation;
        private GroupBox grpOperation;
        private Button btnCalculate;
        private Button btnClear;
        private GroupBox grpResult;
        private TextBox txtResult;
    }
}
