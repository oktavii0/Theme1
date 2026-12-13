using System;
using System.Drawing;
using System.Windows.Forms;
using EquipmentReplacement.Core;
using EquipmentReplacement.Parsing;

namespace EquipmentReplacement
{
    /// <summary>
    /// Главное окно. Только UI: сборка элементов, чтение ввода, отображение результата.
    /// Вся бизнес-логика — в Core, парсинг — в Parsing.
    /// </summary>
    public class MainForm : Form
    {
        // ---- Поля ввода ----
        private readonly TextBox _txtN = new TextBox { Left = 200, Top = 18, Width = 80, Text = "3" };
        private readonly TextBox _txtReplace = new TextBox { Left = 200, Top = 48, Width = 80, Text = "4000" };
        private readonly TextBox _txtInitial = new TextBox { Left = 200, Top = 78, Width = 80, Text = "0" };
        private readonly TextBox _txtRunning = new TextBox { Left = 200, Top = 108, Width = 260, Text = "1200;1800;2700;3900" };

        // ---- Вывод ----
        private readonly DataGridView _grid = new DataGridView
        {
            Left = 20,
            Top = 180,
            Width = 460,
            Height = 260,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        private readonly Label _lblTotal = new Label
        {
            Left = 20,
            Top = 450,
            AutoSize = true,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        // ---- Кнопки ----
        private readonly Button _btnCalc = new Button { Text = "Рассчитать план", Left = 20, Top = 140, Width = 200 };
        private readonly Button _btnReset = new Button { Text = "Сброс", Left = 230, Top = 140, Width = 100 };

        public MainForm()
        {
            Text = "Задача о замене оборудования";
            Size = new Size(510, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            AddLabel("Срок планирования N (лет):", 20, 21);
            AddLabel("Стоимость нового оборудования:", 20, 51);
            AddLabel("Начальный возраст:", 20, 81);
            AddLabel("Затраты по возрастам (через ;):", 20, 111);

            Controls.AddRange(new Control[]
            {
                _txtN, _txtReplace, _txtInitial, _txtRunning,
                _btnCalc, _btnReset, _grid, _lblTotal
            });

            _btnCalc.Click += (s, e) => Calculate();
            _btnReset.Click += (s, e) => Reset();
            AcceptButton = _btnCalc;
        }

        private void AddLabel(string text, int left, int top)
            => Controls.Add(new Label { Text = text, Left = left, Top = top, AutoSize = true });

        // ---- Обработчики ----

        private void Calculate()
        {
            try
            {
                int n = InputParser.ParseInt(_txtN.Text, InputValidator.MinN, InputValidator.MaxN, "Срок планирования");
                double replace = InputParser.ParseDouble(_txtReplace.Text, "Стоимость замены");
                int initial = InputParser.ParseInt(_txtInitial.Text, InputValidator.MinInitialAge, InputValidator.MaxInitialAge, "Начальный возраст");
                double[] running = InputParser.ParseRunningCosts(_txtRunning.Text);

                var result = EquipmentOptimizer.Solve(n, replace, running, initial);
                RenderResult(result, n);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Некорректные данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderResult(OptimizationResult result, int n)
        {
            _grid.Columns.Clear();
            _grid.Rows.Clear();
            _grid.Columns.Add("c0", "Год");
            _grid.Columns.Add("c1", "Возраст на начало");
            _grid.Columns.Add("c2", "Решение");
            _grid.Columns.Add("c3", "Затраты за год");

            for (int t = 0; t < n; t++)
            {
                int idx = _grid.Rows.Add(
                    t + 1,
                    result.AgeAtYearStart[t],
                    result.Keep[t] ? "Сохранить" : "Заменить",
                    result.YearCost[t].ToString("N2"));

                _grid.Rows[idx].DefaultCellStyle.BackColor =
                    result.Keep[t] ? Color.FromArgb(235, 255, 235) : Color.FromArgb(255, 240, 235);
            }

            _lblTotal.Text = "Минимальные суммарные затраты: " + result.TotalCost.ToString("N2");
        }

        private void Reset()
        {
            _txtN.Text = "4";
            _txtReplace.Text = "5000";
            _txtInitial.Text = "0";
            _txtRunning.Text = "1000;1500;2500;4000";
            _grid.Columns.Clear();
            _grid.Rows.Clear();
            _lblTotal.Text = "";
        }
    }
}