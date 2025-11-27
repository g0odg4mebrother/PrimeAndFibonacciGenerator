namespace PrimeAndFibonacciGenerator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPagePrimes = new System.Windows.Forms.TabPage();
            this.lblPrimeStatus = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClearPrimes = new System.Windows.Forms.Button();
            this.btnRestartPrimes = new System.Windows.Forms.Button();
            this.btnPausePrimes = new System.Windows.Forms.Button();
            this.btnStopPrimes = new System.Windows.Forms.Button();
            this.btnStartPrimes = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPrimeEnd = new System.Windows.Forms.TextBox();
            this.txtPrimeStart = new System.Windows.Forms.TextBox();
            this.dataGridViewPrimes = new System.Windows.Forms.DataGridView();
            this.tabPageFibonacci = new System.Windows.Forms.TabPage();
            this.lblFibonacciStatus = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnClearFibonacci = new System.Windows.Forms.Button();
            this.btnRestartFibonacci = new System.Windows.Forms.Button();
            this.btnPauseFibonacci = new System.Windows.Forms.Button();
            this.btnStopFibonacci = new System.Windows.Forms.Button();
            this.btnStartFibonacci = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFibonacciEnd = new System.Windows.Forms.TextBox();
            this.dataGridViewFibonacci = new System.Windows.Forms.DataGridView();
            this.tabControl.SuspendLayout();
            this.tabPagePrimes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPrimes)).BeginInit();
            this.tabPageFibonacci.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFibonacci)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPagePrimes);
            this.tabControl.Controls.Add(this.tabPageFibonacci);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(784, 561);
            this.tabControl.TabIndex = 0;
            // 
            // tabPagePrimes
            // 
            this.tabPagePrimes.Controls.Add(this.lblPrimeStatus);
            this.tabPagePrimes.Controls.Add(this.label4);
            this.tabPagePrimes.Controls.Add(this.btnClearPrimes);
            this.tabPagePrimes.Controls.Add(this.btnRestartPrimes);
            this.tabPagePrimes.Controls.Add(this.btnPausePrimes);
            this.tabPagePrimes.Controls.Add(this.btnStopPrimes);
            this.tabPagePrimes.Controls.Add(this.btnStartPrimes);
            this.tabPagePrimes.Controls.Add(this.label2);
            this.tabPagePrimes.Controls.Add(this.label1);
            this.tabPagePrimes.Controls.Add(this.txtPrimeEnd);
            this.tabPagePrimes.Controls.Add(this.txtPrimeStart);
            this.tabPagePrimes.Controls.Add(this.dataGridViewPrimes);
            this.tabPagePrimes.Location = new System.Drawing.Point(4, 22);
            this.tabPagePrimes.Name = "tabPagePrimes";
            this.tabPagePrimes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePrimes.Size = new System.Drawing.Size(776, 535);
            this.tabPagePrimes.TabIndex = 0;
            this.tabPagePrimes.Text = "Простые числа";
            this.tabPagePrimes.UseVisualStyleBackColor = true;
            // 
            // lblPrimeStatus
            // 
            this.lblPrimeStatus.AutoSize = true;
            this.lblPrimeStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPrimeStatus.ForeColor = System.Drawing.Color.Red;
            this.lblPrimeStatus.Location = new System.Drawing.Point(665, 54);
            this.lblPrimeStatus.Name = "lblPrimeStatus";
            this.lblPrimeStatus.Size = new System.Drawing.Size(71, 13);
            this.lblPrimeStatus.TabIndex = 11;
            this.lblPrimeStatus.Text = "Остановлено";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(665, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Статус:";
            // 
            // btnClearPrimes
            // 
            this.btnClearPrimes.Location = new System.Drawing.Point(665, 80);
            this.btnClearPrimes.Name = "btnClearPrimes";
            this.btnClearPrimes.Size = new System.Drawing.Size(95, 23);
            this.btnClearPrimes.TabIndex = 9;
            this.btnClearPrimes.Text = "Очистить";
            this.btnClearPrimes.UseVisualStyleBackColor = true;
            this.btnClearPrimes.Click += new System.EventHandler(this.btnClearPrimes_Click);
            // 
            // btnRestartPrimes
            // 
            this.btnRestartPrimes.Location = new System.Drawing.Point(544, 80);
            this.btnRestartPrimes.Name = "btnRestartPrimes";
            this.btnRestartPrimes.Size = new System.Drawing.Size(95, 23);
            this.btnRestartPrimes.TabIndex = 8;
            this.btnRestartPrimes.Text = "Рестарт";
            this.btnRestartPrimes.UseVisualStyleBackColor = true;
            this.btnRestartPrimes.Click += new System.EventHandler(this.btnRestartPrimes_Click);
            // 
            // btnPausePrimes
            // 
            this.btnPausePrimes.Location = new System.Drawing.Point(423, 80);
            this.btnPausePrimes.Name = "btnPausePrimes";
            this.btnPausePrimes.Size = new System.Drawing.Size(95, 23);
            this.btnPausePrimes.TabIndex = 7;
            this.btnPausePrimes.Text = "Приостановить";
            this.btnPausePrimes.UseVisualStyleBackColor = true;
            this.btnPausePrimes.Click += new System.EventHandler(this.btnPausePrimes_Click);
            // 
            // btnStopPrimes
            // 
            this.btnStopPrimes.Location = new System.Drawing.Point(302, 80);
            this.btnStopPrimes.Name = "btnStopPrimes";
            this.btnStopPrimes.Size = new System.Drawing.Size(95, 23);
            this.btnStopPrimes.TabIndex = 6;
            this.btnStopPrimes.Text = "Остановить";
            this.btnStopPrimes.UseVisualStyleBackColor = true;
            this.btnStopPrimes.Click += new System.EventHandler(this.btnStopPrimes_Click);
            // 
            // btnStartPrimes
            // 
            this.btnStartPrimes.Location = new System.Drawing.Point(181, 80);
            this.btnStartPrimes.Name = "btnStartPrimes";
            this.btnStartPrimes.Size = new System.Drawing.Size(95, 23);
            this.btnStartPrimes.TabIndex = 5;
            this.btnStartPrimes.Text = "Старт";
            this.btnStartPrimes.UseVisualStyleBackColor = true;
            this.btnStartPrimes.Click += new System.EventHandler(this.btnStartPrimes_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Конец диапазона:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Начало диапазона:";
            // 
            // txtPrimeEnd
            // 
            this.txtPrimeEnd.Location = new System.Drawing.Point(123, 51);
            this.txtPrimeEnd.Name = "txtPrimeEnd";
            this.txtPrimeEnd.Size = new System.Drawing.Size(143, 20);
            this.txtPrimeEnd.TabIndex = 2;
            this.txtPrimeEnd.Text = "100";
            this.txtPrimeEnd.TextChanged += new System.EventHandler(this.txtPrimeEnd_TextChanged);
            // 
            // txtPrimeStart
            // 
            this.txtPrimeStart.Location = new System.Drawing.Point(123, 25);
            this.txtPrimeStart.Name = "txtPrimeStart";
            this.txtPrimeStart.Size = new System.Drawing.Size(143, 20);
            this.txtPrimeStart.TabIndex = 1;
            this.txtPrimeStart.Text = "2";
            this.txtPrimeStart.TextChanged += new System.EventHandler(this.txtPrimeStart_TextChanged);
            // 
            // dataGridViewPrimes
            // 
            this.dataGridViewPrimes.AllowUserToAddRows = false;
            this.dataGridViewPrimes.AllowUserToDeleteRows = false;
            this.dataGridViewPrimes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPrimes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPrimes.Location = new System.Drawing.Point(8, 109);
            this.dataGridViewPrimes.Name = "dataGridViewPrimes";
            this.dataGridViewPrimes.ReadOnly = true;
            this.dataGridViewPrimes.Size = new System.Drawing.Size(762, 418);
            this.dataGridViewPrimes.TabIndex = 0;
            // 
            // tabPageFibonacci
            // 
            this.tabPageFibonacci.Controls.Add(this.lblFibonacciStatus);
            this.tabPageFibonacci.Controls.Add(this.label5);
            this.tabPageFibonacci.Controls.Add(this.btnClearFibonacci);
            this.tabPageFibonacci.Controls.Add(this.btnRestartFibonacci);
            this.tabPageFibonacci.Controls.Add(this.btnPauseFibonacci);
            this.tabPageFibonacci.Controls.Add(this.btnStopFibonacci);
            this.tabPageFibonacci.Controls.Add(this.btnStartFibonacci);
            this.tabPageFibonacci.Controls.Add(this.label3);
            this.tabPageFibonacci.Controls.Add(this.txtFibonacciEnd);
            this.tabPageFibonacci.Controls.Add(this.dataGridViewFibonacci);
            this.tabPageFibonacci.Location = new System.Drawing.Point(4, 22);
            this.tabPageFibonacci.Name = "tabPageFibonacci";
            this.tabPageFibonacci.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageFibonacci.Size = new System.Drawing.Size(776, 535);
            this.tabPageFibonacci.TabIndex = 1;
            this.tabPageFibonacci.Text = "Числа Фибоначчи";
            this.tabPageFibonacci.UseVisualStyleBackColor = true;
            // 
            // lblFibonacciStatus
            // 
            this.lblFibonacciStatus.AutoSize = true;
            this.lblFibonacciStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFibonacciStatus.ForeColor = System.Drawing.Color.Red;
            this.lblFibonacciStatus.Location = new System.Drawing.Point(665, 54);
            this.lblFibonacciStatus.Name = "lblFibonacciStatus";
            this.lblFibonacciStatus.Size = new System.Drawing.Size(71, 13);
            this.lblFibonacciStatus.TabIndex = 13;
            this.lblFibonacciStatus.Text = "Остановлено";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(665, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Статус:";
            // 
            // btnClearFibonacci
            // 
            this.btnClearFibonacci.Location = new System.Drawing.Point(665, 80);
            this.btnClearFibonacci.Name = "btnClearFibonacci";
            this.btnClearFibonacci.Size = new System.Drawing.Size(95, 23);
            this.btnClearFibonacci.TabIndex = 10;
            this.btnClearFibonacci.Text = "Очистить";
            this.btnClearFibonacci.UseVisualStyleBackColor = true;
            this.btnClearFibonacci.Click += new System.EventHandler(this.btnClearFibonacci_Click);
            // 
            // btnRestartFibonacci
            // 
            this.btnRestartFibonacci.Location = new System.Drawing.Point(544, 80);
            this.btnRestartFibonacci.Name = "btnRestartFibonacci";
            this.btnRestartFibonacci.Size = new System.Drawing.Size(95, 23);
            this.btnRestartFibonacci.TabIndex = 9;
            this.btnRestartFibonacci.Text = "Рестарт";
            this.btnRestartFibonacci.UseVisualStyleBackColor = true;
            this.btnRestartFibonacci.Click += new System.EventHandler(this.btnRestartFibonacci_Click);
            // 
            // btnPauseFibonacci
            // 
            this.btnPauseFibonacci.Location = new System.Drawing.Point(423, 80);
            this.btnPauseFibonacci.Name = "btnPauseFibonacci";
            this.btnPauseFibonacci.Size = new System.Drawing.Size(95, 23);
            this.btnPauseFibonacci.TabIndex = 8;
            this.btnPauseFibonacci.Text = "Приостановить";
            this.btnPauseFibonacci.UseVisualStyleBackColor = true;
            this.btnPauseFibonacci.Click += new System.EventHandler(this.btnPauseFibonacci_Click);
            // 
            // btnStopFibonacci
            // 
            this.btnStopFibonacci.Location = new System.Drawing.Point(302, 80);
            this.btnStopFibonacci.Name = "btnStopFibonacci";
            this.btnStopFibonacci.Size = new System.Drawing.Size(95, 23);
            this.btnStopFibonacci.TabIndex = 7;
            this.btnStopFibonacci.Text = "Остановить";
            this.btnStopFibonacci.UseVisualStyleBackColor = true;
            this.btnStopFibonacci.Click += new System.EventHandler(this.btnStopFibonacci_Click);
            // 
            // btnStartFibonacci
            // 
            this.btnStartFibonacci.Location = new System.Drawing.Point(181, 80);
            this.btnStartFibonacci.Name = "btnStartFibonacci";
            this.btnStartFibonacci.Size = new System.Drawing.Size(95, 23);
            this.btnStartFibonacci.TabIndex = 6;
            this.btnStartFibonacci.Text = "Старт";
            this.btnStartFibonacci.UseVisualStyleBackColor = true;
            this.btnStartFibonacci.Click += new System.EventHandler(this.btnStartFibonacci_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(167, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Количество чисел (опционально):";
            // 
            // txtFibonacciEnd
            // 
            this.txtFibonacciEnd.Location = new System.Drawing.Point(181, 51);
            this.txtFibonacciEnd.Name = "txtFibonacciEnd";
            this.txtFibonacciEnd.Size = new System.Drawing.Size(143, 20);
            this.txtFibonacciEnd.TabIndex = 4;
            this.txtFibonacciEnd.Text = "20";
            this.txtFibonacciEnd.TextChanged += new System.EventHandler(this.txtFibonacciEnd_TextChanged);
            // 
            // dataGridViewFibonacci
            // 
            this.dataGridViewFibonacci.AllowUserToAddRows = false;
            this.dataGridViewFibonacci.AllowUserToDeleteRows = false;
            this.dataGridViewFibonacci.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewFibonacci.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFibonacci.Location = new System.Drawing.Point(8, 109);
            this.dataGridViewFibonacci.Name = "dataGridViewFibonacci";
            this.dataGridViewFibonacci.ReadOnly = true;
            this.dataGridViewFibonacci.Size = new System.Drawing.Size(762, 418);
            this.dataGridViewFibonacci.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.tabControl);
            this.Name = "MainForm";
            this.Text = "Генератор простых чисел и чисел Фибоначчи";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.tabControl.ResumeLayout(false);
            this.tabPagePrimes.ResumeLayout(false);
            this.tabPagePrimes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPrimes)).EndInit();
            this.tabPageFibonacci.ResumeLayout(false);
            this.tabPageFibonacci.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFibonacci)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPagePrimes;
        private System.Windows.Forms.TabPage tabPageFibonacci;
        private System.Windows.Forms.DataGridView dataGridViewPrimes;
        private System.Windows.Forms.DataGridView dataGridViewFibonacci;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPrimeEnd;
        private System.Windows.Forms.TextBox txtPrimeStart;
        private System.Windows.Forms.Button btnStartPrimes;
        private System.Windows.Forms.Button btnPausePrimes;
        private System.Windows.Forms.Button btnStopPrimes;
        private System.Windows.Forms.Button btnRestartPrimes;
        private System.Windows.Forms.Button btnStartFibonacci;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFibonacciEnd;
        private System.Windows.Forms.Button btnRestartFibonacci;
        private System.Windows.Forms.Button btnPauseFibonacci;
        private System.Windows.Forms.Button btnStopFibonacci;
        private System.Windows.Forms.Button btnClearPrimes;
        private System.Windows.Forms.Button btnClearFibonacci;
        private System.Windows.Forms.Label lblPrimeStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFibonacciStatus;
        private System.Windows.Forms.Label label5;
    }
}