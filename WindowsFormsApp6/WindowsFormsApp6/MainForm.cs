using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrimeAndFibonacciGenerator
{
    public partial class MainForm : Form
    {
        private Thread primeThread;
        private Thread fibonacciThread;

        private volatile bool primeThreadRunning = false;
        private volatile bool fibonacciThreadRunning = false;

        private volatile bool primeThreadPaused = false;
        private volatile bool fibonacciThreadPaused = false;

        private ManualResetEvent primePauseEvent = new ManualResetEvent(true);
        private ManualResetEvent fibonacciPauseEvent = new ManualResetEvent(true);

        private long primeStart = 2;
        private long primeEnd = long.MaxValue;
        private long fibonacciEnd = long.MaxValue;

        public MainForm()
        {
            InitializeComponent();
            SetupDataGridViews();
            UpdateButtonStates();
        }

        private void SetupDataGridViews()
        {
            dataGridViewPrimes.Columns.Clear();
            dataGridViewPrimes.Columns.Add("Number", "Простое число");
            dataGridViewPrimes.Columns[0].Width = 150;
            dataGridViewPrimes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewPrimes.ReadOnly = true;

            dataGridViewFibonacci.Columns.Clear();
            dataGridViewFibonacci.Columns.Add("Number", "Число Фибоначчи");
            dataGridViewFibonacci.Columns[0].Width = 150;
            dataGridViewFibonacci.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewFibonacci.ReadOnly = true;
        }


        private void StartPrimeGeneration()
        {
            if (primeThreadRunning) return;

            primeThreadRunning = true;
            primeThreadPaused = false;
            primePauseEvent.Set();

            primeThread = new Thread(() =>
            {
                long current = primeStart;

                while (current <= primeEnd && primeThreadRunning)
                {
                    primePauseEvent.WaitOne(); 

                    if (!primeThreadRunning) break;

                    if (IsPrime(current))
                    {

                        this.Invoke(new Action(() =>
                        {
                            dataGridViewPrimes.Rows.Add(current);
                            dataGridViewPrimes.FirstDisplayedScrollingRowIndex = dataGridViewPrimes.RowCount - 1;
                        }));
                    }

                    current++;
                    Thread.Sleep(100);
                }

                primeThreadRunning = false;
                this.Invoke(new Action(() => UpdateButtonStates()));
            });

            primeThread.IsBackground = true;
            primeThread.Start();
        }

      
        private void StartFibonacciGeneration()
        {
            if (fibonacciThreadRunning) return;

            fibonacciThreadRunning = true;
            fibonacciThreadPaused = false;
            fibonacciPauseEvent.Set();

            fibonacciThread = new Thread(() =>
            {
                BigInteger a = 0, b = 1;
                long count = 0;


                this.Invoke(new Action(() =>
                {
                    dataGridViewFibonacci.Rows.Add(a);
                }));

                while (count < fibonacciEnd && fibonacciThreadRunning)
                {
                    fibonacciPauseEvent.WaitOne(); 

                    if (!fibonacciThreadRunning) break;

                    BigInteger temp = a;
                    a = b;
                    b = temp + b;

                    this.Invoke(new Action(() =>
                    {
                        dataGridViewFibonacci.Rows.Add(a);
                        dataGridViewFibonacci.FirstDisplayedScrollingRowIndex = dataGridViewFibonacci.RowCount - 1;
                    }));

                    count++;
                    Thread.Sleep(500); 
                }

                fibonacciThreadRunning = false;
                this.Invoke(new Action(() => UpdateButtonStates()));
            });

            fibonacciThread.IsBackground = true;
            fibonacciThread.Start();
        }

        private bool IsPrime(long number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            var boundary = (long)Math.Floor(Math.Sqrt(number));

            for (long i = 3; i <= boundary; i += 2)
                if (number % i == 0)
                    return false;

            return true;
        }

        private void btnStartPrimes_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtPrimeStart.Text, out primeStart) || primeStart < 2)
            {
                primeStart = 2;
                txtPrimeStart.Text = "2";
            }

            if (string.IsNullOrWhiteSpace(txtPrimeEnd.Text))
            {
                primeEnd = long.MaxValue;
            }
            else if (!long.TryParse(txtPrimeEnd.Text, out primeEnd) || primeEnd < primeStart)
            {
                MessageBox.Show("Введите корректную верхнюю границу для простых чисел.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StartPrimeGeneration();
            UpdateButtonStates();
        }

        private void btnStartFibonacci_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFibonacciEnd.Text))
            {
                fibonacciEnd = long.MaxValue;
            }
            else if (!long.TryParse(txtFibonacciEnd.Text, out fibonacciEnd) || fibonacciEnd < 1)
            {
                MessageBox.Show("Введите корректное количество чисел Фибоначчи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StartFibonacciGeneration();
            UpdateButtonStates();
        }

        private void btnStopPrimes_Click(object sender, EventArgs e)
        {
            StopPrimeThread();
            UpdateButtonStates();
        }

        private void btnStopFibonacci_Click(object sender, EventArgs e)
        {
            StopFibonacciThread();
            UpdateButtonStates();
        }

        private void btnPausePrimes_Click(object sender, EventArgs e)
        {
            if (primeThreadRunning && !primeThreadPaused)
            {
                primeThreadPaused = true;
                primePauseEvent.Reset();
                btnPausePrimes.Text = "Возобновить простые числа";
                lblPrimeStatus.Text = "Приостановлено";
            }
            else if (primeThreadRunning && primeThreadPaused)
            {
                primeThreadPaused = false;
                primePauseEvent.Set();
                btnPausePrimes.Text = "Приостановить простые числа";
                lblPrimeStatus.Text = "Выполняется";
            }
            UpdateButtonStates();
        }

        private void btnPauseFibonacci_Click(object sender, EventArgs e)
        {
            if (fibonacciThreadRunning && !fibonacciThreadPaused)
            {
                fibonacciThreadPaused = true;
                fibonacciPauseEvent.Reset();
                btnPauseFibonacci.Text = "Возобновить Фибоначчи";
                lblFibonacciStatus.Text = "Приостановлено";
            }
            else if (fibonacciThreadRunning && fibonacciThreadPaused)
            {
                fibonacciThreadPaused = false;
                fibonacciPauseEvent.Set();
                btnPauseFibonacci.Text = "Приостановить Фибоначчи";
                lblFibonacciStatus.Text = "Выполняется";
            }
            UpdateButtonStates();
        }

        private void btnRestartPrimes_Click(object sender, EventArgs e)
        {
            StopPrimeThread();
            dataGridViewPrimes.Rows.Clear();

            if (!long.TryParse(txtPrimeStart.Text, out primeStart) || primeStart < 2)
            {
                primeStart = 2;
                txtPrimeStart.Text = "2";
            }

            if (string.IsNullOrWhiteSpace(txtPrimeEnd.Text))
            {
                primeEnd = long.MaxValue;
            }
            else if (!long.TryParse(txtPrimeEnd.Text, out primeEnd) || primeEnd < primeStart)
            {
                MessageBox.Show("Введите корректную верхнюю границу для простых чисел.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StartPrimeGeneration();
            UpdateButtonStates();
        }

        private void btnRestartFibonacci_Click(object sender, EventArgs e)
        {
            StopFibonacciThread();
            dataGridViewFibonacci.Rows.Clear();

            if (string.IsNullOrWhiteSpace(txtFibonacciEnd.Text))
            {
                fibonacciEnd = long.MaxValue;
            }
            else if (!long.TryParse(txtFibonacciEnd.Text, out fibonacciEnd) || fibonacciEnd < 1)
            {
                MessageBox.Show("Введите корректное количество чисел Фибоначчи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StartFibonacciGeneration();
            UpdateButtonStates();
        }

        private void StopPrimeThread()
        {
            primeThreadRunning = false;
            primePauseEvent.Set();

            if (primeThread != null && primeThread.IsAlive)
            {
                primeThread.Join(1000);
                if (primeThread.IsAlive)
                    primeThread.Abort();
            }

            primeThreadPaused = false;
            btnPausePrimes.Text = "Приостановить простые числа";
            lblPrimeStatus.Text = "Остановлено";
        }

        private void StopFibonacciThread()
        {
            fibonacciThreadRunning = false;
            fibonacciPauseEvent.Set(); 

            if (fibonacciThread != null && fibonacciThread.IsAlive)
            {
                fibonacciThread.Join(1000); 
                if (fibonacciThread.IsAlive)
                    fibonacciThread.Abort();
            }

            fibonacciThreadPaused = false;
            btnPauseFibonacci.Text = "Приостановить Фибоначчи";
            lblFibonacciStatus.Text = "Остановлено";
        }

        private void UpdateButtonStates()
        {
            btnStartPrimes.Enabled = !primeThreadRunning;
            btnStopPrimes.Enabled = primeThreadRunning;
            btnPausePrimes.Enabled = primeThreadRunning;
            btnRestartPrimes.Enabled = true;

            btnStartFibonacci.Enabled = !fibonacciThreadRunning;
            btnStopFibonacci.Enabled = fibonacciThreadRunning;
            btnPauseFibonacci.Enabled = fibonacciThreadRunning;
            btnRestartFibonacci.Enabled = true;

            if (primeThreadRunning)
            {
                lblPrimeStatus.Text = primeThreadPaused ? "Приостановлено" : "Выполняется";
                lblPrimeStatus.ForeColor = primeThreadPaused ? Color.Orange : Color.Green;
            }
            else
            {
                lblPrimeStatus.Text = "Остановлено";
                lblPrimeStatus.ForeColor = Color.Red;
            }

            if (fibonacciThreadRunning)
            {
                lblFibonacciStatus.Text = fibonacciThreadPaused ? "Приостановлено" : "Выполняется";
                lblFibonacciStatus.ForeColor = fibonacciThreadPaused ? Color.Orange : Color.Green;
            }
            else
            {
                lblFibonacciStatus.Text = "Остановлено";
                lblFibonacciStatus.ForeColor = Color.Red;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopPrimeThread();
            StopFibonacciThread();
        }

        private void btnClearPrimes_Click(object sender, EventArgs e)
        {
            dataGridViewPrimes.Rows.Clear();
        }

        private void btnClearFibonacci_Click(object sender, EventArgs e)
        {
            dataGridViewFibonacci.Rows.Clear();
        }

        private void txtPrimeStart_TextChanged(object sender, EventArgs e)
        {
            if (!long.TryParse(txtPrimeStart.Text, out long result) && !string.IsNullOrEmpty(txtPrimeStart.Text))
            {
                MessageBox.Show("Введите корректное число для начала диапазона.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrimeStart.Text = "2";
            }
        }

        private void txtPrimeEnd_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPrimeEnd.Text) && !long.TryParse(txtPrimeEnd.Text, out long result))
            {
                MessageBox.Show("Введите корректное число для конца диапазона.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrimeEnd.Clear();
            }
        }

        private void txtFibonacciEnd_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFibonacciEnd.Text) && !long.TryParse(txtFibonacciEnd.Text, out long result))
            {
                MessageBox.Show("Введите корректное количество чисел.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFibonacciEnd.Clear();
            }
        }
    }
}