using MozaikaApp.Styles;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static MozaikaApp.MainForm;

namespace MozaikaApp
{
    public partial class MaterialsForm : Form
    {
        private string connectionString;
        private string userRole;
        private DataTable dataTable;
        private DataView dataView;

        // Элементы интерфейса
        private DataGridView dataGridViewMaterials;
        private ComboBox comboBoxFilterField;
        private TextBox txtFilterValue;
        private TextBox txtSearch;
        private Button btnApplyFilter;
        private Button btnClearFilter;
        private Button btnSortAsc;
        private Button btnSortDesc;
        private Button btnSearch;
        private Button btnMaterials;
        private Button btnRefresh;
        private Button btnExport;
        private Button btnBack;
        private Button btnCalculateMinBatch;
        private Label lblRecordCount;
        private Label lblTitle;
        private Label lblFilter;
        private Label lblSearch;

        public MaterialsForm(string connectionString, string userRole)
        {
            this.connectionString = connectionString;
            this.userRole = userRole;

            InitializeInterface();
            ApplyStyleToControls();
            SetupDataGridView();
            LoadMaterialsData();
            SetupFilterComboBox();
            SetupRoleBasedAccess();
        }

        private void InitializeInterface()
        {
            // Применить стиль к форме
            ApplyStyle.ApplyToForm(this, ApplyStyle.MaterialsFormSize);
            this.Text = $"Материалы - {userRole}";

            // Заголовок
            lblTitle = ApplyStyle.CreateFormTitle("📦 Управление материалами", new Point(20, 20));
            lblTitle.Size = new Size(400, 40);
            this.Controls.Add(lblTitle);

            // DataGridView для материалов
            dataGridViewMaterials = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(1140, 350),
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(dataGridViewMaterials);

            // Панель фильтрации
            lblFilter = new Label
            {
                Text = "Фильтрация:",
                Location = new Point(20, 440),
                Size = new Size(80, 25)
            };
            this.Controls.Add(lblFilter);

            comboBoxFilterField = new ComboBox
            {
                Location = new Point(110, 440),
                Size = new Size(150, 25)
            };
            this.Controls.Add(comboBoxFilterField);

            txtFilterValue = new TextBox
            {
                Location = new Point(270, 440),
                Size = new Size(150, 25),
            };
            this.Controls.Add(txtFilterValue);

            btnApplyFilter = new Button
            {
                Text = "Применить фильтр",
                Location = new Point(430, 440),
                Size = new Size(120, 25)
            };
            btnApplyFilter.Click += BtnApplyFilter_Click;
            this.Controls.Add(btnApplyFilter);

            btnClearFilter = new Button
            {
                Text = "Сбросить фильтр",
                Location = new Point(560, 440),
                Size = new Size(120, 25)
            };
            btnClearFilter.Click += BtnClearFilter_Click;
            this.Controls.Add(btnClearFilter);

            // Кнопки сортировки
            btnSortAsc = new Button
            {
                Text = "Сортировка ↑",
                Location = new Point(690, 440),
                Size = new Size(100, 25)
            };
            btnSortAsc.Click += BtnSortAsc_Click;
            this.Controls.Add(btnSortAsc);

            btnSortDesc = new Button
            {
                Text = "Сортировка ↓",
                Location = new Point(800, 440),
                Size = new Size(100, 25)
            };
            btnSortDesc.Click += BtnSortDesc_Click;
            this.Controls.Add(btnSortDesc);

            // Панель поиска
            lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(20, 480),
                Size = new Size(60, 25)
            };
            this.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(90, 480),
                Size = new Size(200, 25),
            };
            this.Controls.Add(txtSearch);

            btnSearch = new Button
            {
                Text = "Найти",
                Location = new Point(300, 480),
                Size = new Size(80, 25)
            };
            btnSearch.Click += BtnSearch_Click;
            this.Controls.Add(btnSearch);

            // Кнопка расчета минимальной партии
            btnCalculateMinBatch = new Button
            {
                Text = "💰 Рассчитать мин. партию",
                Location = new Point(400, 480),
                Size = new Size(180, 25),
                Visible = false
            };
            btnCalculateMinBatch.Click += BtnCalculateMinBatch_Click;
            this.Controls.Add(btnCalculateMinBatch);

            // Статистика
            lblRecordCount = new Label
            {
                Text = "Записей: 0",
                Location = new Point(900, 440),
                Size = new Size(150, 25),
                ForeColor = ApplyStyle.TitleColor
            };
            this.Controls.Add(lblRecordCount);

            // === ИСПРАВЛЕННЫЙ БЛОК КНОПОК ===
            // Первая основная кнопка
            btnMaterials = new Button
            {
                Text = "📦 Управление материалами",
                Size = new Size(250, 80), // Уменьшим ширину
                Location = new Point(50, 530), // Переместим вниз
                Tag = "materials_full"
            };
            btnMaterials.Click += BtnMaterials_Click;
            this.Controls.Add(btnMaterials);

            // Вторая кнопка рядом с первой
            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Size = new Size(120, 80), // Выровняем по высоте
                Location = new Point(310, 530), // Справа от первой кнопки
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold)
            };
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            // Третья кнопка рядом со второй
            btnExport = new Button
            {
                Text = "📊 Экспорт в CSV",
                Size = new Size(120, 80), // Выровняем по высоте
                Location = new Point(440, 530), // Справа от второй кнопки
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold)
            };
            btnExport.Click += BtnExport_Click;
            this.Controls.Add(btnExport);

            btnBack = new Button
            {
                Text = "← Назад в меню",
                Location = new Point(1010, 600),
                Size = new Size(150, 40)
            };
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void ApplyStyleToControls()
        {
            // Применить стиль к заголовку
            ApplyStyle.ApplyTitleStyle(lblTitle);

            // Применить стиль к меткам
            ApplyStyle.ApplyLabelStyle(lblFilter);
            ApplyStyle.ApplyLabelStyle(lblSearch);
            ApplyStyle.ApplyLabelStyle(lblRecordCount);

            // Применить стиль к текстовым полям
            ApplyStyle.ApplyTextBoxStyle(txtFilterValue);
            ApplyStyle.ApplyTextBoxStyle(txtSearch);

            // Применить стиль к комбобоксу
            ApplyStyle.ApplyComboBoxStyle(comboBoxFilterField);

            // Применить стиль к кнопкам действий
            ApplyStyle.ApplyMainButtonStyle(btnMaterials); // Используем LargeButtonStyle для большей кнопки
            ApplyStyle.ApplyMainButtonStyle(btnRefresh);
            ApplyStyle.ApplyMainButtonStyle(btnExport);
            ApplyStyle.ApplyMainButtonStyle(btnCalculateMinBatch);

            // Применить стиль к кнопкам фильтрации
            ApplyStyle.ApplySecondaryButtonStyle(btnApplyFilter);
            ApplyStyle.ApplySecondaryButtonStyle(btnClearFilter);
            ApplyStyle.ApplySecondaryButtonStyle(btnSortAsc);
            ApplyStyle.ApplySecondaryButtonStyle(btnSortDesc);
            ApplyStyle.ApplySecondaryButtonStyle(btnSearch);

            // Применить стиль к кнопке Назад
            ApplyStyle.ApplyExitButtonStyle(btnBack);

            // Применить стиль к DataGridView
            ApplyStyle.ApplyDataGridViewStyle(dataGridViewMaterials);
        }

        private void SetupRoleBasedAccess()
        {
            // Настройка доступа в зависимости от роли
            switch (userRole)
            {
                case "Админ":
                    // Полный доступ
                    btnMaterials.Enabled = true;
                    btnCalculateMinBatch.Visible = true;
                    break;

                case "Менеджер":
                    // Менеджер может добавлять и редактировать
                    btnMaterials.Enabled = true;
                    btnCalculateMinBatch.Visible = true;
                    break;

                case "Технолог":
                    // Технолог только просматривает и считает
                    btnMaterials.Enabled = false;
                    btnCalculateMinBatch.Visible = true;
                    break;
            }
        }

        private void SetupDataGridView()
        {
            dataGridViewMaterials.ReadOnly = true;
            dataGridViewMaterials.AllowUserToAddRows = false;
            dataGridViewMaterials.AllowUserToDeleteRows = false;
        }

        private void LoadMaterialsData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            m.material_id AS 'ID',
                            m.name AS 'Наименование',
                            mt.typename AS 'Тип материала',
                            m.current_quantity AS 'Количество на складе',
                            m.unit AS 'Единица измерения',
                            m.package_quantity AS 'Кол-во в упаковке',
                            m.min_quantity AS 'Минимальное количество',
                            m.price AS 'Цена за единицу',
                            s.supplier_name AS 'Поставщик',
                            m.supplier_id AS 'ID поставщика',
                            m.material_type_id AS 'ID материала'
                        FROM MATERIALS m
                        LEFT JOIN MATERIAL_TYPES mt ON m.material_type_id = mt.material_type_id
                        LEFT JOIN SUPPLIERS s ON m.supplier_id = s.supplier_id
                        ORDER BY m.material_id";

                    dataTable = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.Fill(dataTable);
                    }

                    dataView = new DataView(dataTable);
                    dataGridViewMaterials.DataSource = dataView;
                }

                dataGridViewMaterials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblRecordCount.Text = $"Записей: {dataTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupFilterComboBox()
        {
            comboBoxFilterField.Items.Clear();
            if (dataTable != null)
            {
                foreach (DataColumn column in dataTable.Columns)
                {
                    comboBoxFilterField.Items.Add(column.ColumnName);                    
                }
                if (comboBoxFilterField.Items.Count > 0)
                    comboBoxFilterField.SelectedIndex = 0;
            }
        }

        // ФИЛЬТРАЦИЯ И СОРТИРОВКА
        private void BtnSortAsc_Click(object sender, EventArgs e)
        {
            if (dataView != null && comboBoxFilterField.SelectedItem != null)
            {
                dataView.Sort = comboBoxFilterField.SelectedItem.ToString() + " ASC";
            }
        }

        private void BtnSortDesc_Click(object sender, EventArgs e)
        {
            if (dataView != null && comboBoxFilterField.SelectedItem != null)
            {
                dataView.Sort = comboBoxFilterField.SelectedItem.ToString() + " DESC";
            }
        }

        private void BtnApplyFilter_Click(object sender, EventArgs e)
        {
            if (dataView != null && comboBoxFilterField.SelectedItem != null)
            {
                string filterValue = txtFilterValue.Text.Trim();
                if (!string.IsNullOrEmpty(filterValue))
                {
                    string filterField = comboBoxFilterField.SelectedItem.ToString();
                    dataView.RowFilter = $"CONVERT([{filterField}], 'System.String') LIKE '%{filterValue}%'";
                }
                else
                {
                    dataView.RowFilter = "";
                }
                lblRecordCount.Text = $"Записей: {dataView.Count}";
            }
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            if (dataView != null)
            {
                dataView.RowFilter = "";
                txtFilterValue.Text = "";
                lblRecordCount.Text = $"Записей: {dataTable.Rows.Count}";
            }
        }

        // ПОИСК
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText) && dataGridViewMaterials.Rows.Count > 0)
            {
                bool found = false;
                foreach (DataGridViewRow row in dataGridViewMaterials.Rows)
                {
                    row.Selected = false;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchText.ToLower()))
                        {
                            row.Selected = true;
                            dataGridViewMaterials.FirstDisplayedScrollingRowIndex = row.Index;
                            found = true;
                            break;
                        }
                    }
                    if (found) break;
                }
                if (!found)
                {
                    MessageBox.Show("Запись не найдена.", "Поиск",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // РАСЧЕТ МИНИМАЛЬНОЙ ПАРТИИ (Модуль 2)
        private void BtnCalculateMinBatch_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.CurrentRow != null && !dataGridViewMaterials.CurrentRow.IsNewRow)
            {
                try
                {
                    DataRowView rowView = (DataRowView)dataGridViewMaterials.CurrentRow.DataBoundItem;

                    decimal currentQuantity = Convert.ToDecimal(rowView["Количество на складе"]);
                    decimal minQuantity = Convert.ToDecimal(rowView["Минимальное количество"]);
                    decimal packageQuantity = Convert.ToDecimal(rowView["Кол-во в упаковке"]);
                    decimal price = Convert.ToDecimal(rowView["Цена за единицу"]);
                    string materialName = rowView["Наименование"].ToString();

                    if (currentQuantity >= minQuantity)
                    {
                        MessageBox.Show($"Материал '{materialName}' не требует закупки.\n" +
                            $"Текущий запас: {currentQuantity}\n" +
                            $"Минимальный запас: {minQuantity}",
                            "Расчет минимальной партии",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Расчет по алгоритму из Модуля 2
                    decimal deficit = minQuantity - currentQuantity;
                    decimal packagesNeeded = Math.Ceiling(deficit / packageQuantity);
                    decimal orderQuantity = packagesNeeded * packageQuantity;
                    decimal orderCost = orderQuantity * price;

                    string result = $"Материал: {materialName}\n\n" +
                        $"Текущий запас: {currentQuantity}\n" +
                        $"Минимальный запас: {minQuantity}\n" +
                        $"Дефицит: {deficit}\n" +
                        $"Кол-во в упаковке: {packageQuantity}\n" +
                        $"Необходимо упаковок: {packagesNeeded}\n" +
                        $"Объем закупки: {orderQuantity}\n" +
                        $"Цена за единицу: {price:C}\n" +
                        $"\n💰 Стоимость минимальной партии: {orderCost:C}";

                    MessageBox.Show(result, "Расчет минимальной партии для закупки",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка расчета: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите материал для расчета.", "Расчет минимальной партии",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ДОБАВЛЕНИЕ, РЕДАКТИРОВАНИЕ, УДАЛЕНИЕ
        private void BtnMaterials_Click(object sender, EventArgs e)
        {
            // Открываем форму полноценного управления материалами
            using (var waitForm = new LoadingForm("Форма управления материалами загружается. Пожалуйста, подождите"))
            {
                waitForm.Show();
                Application.DoEvents();

                MaterialsManagementForm materialsForm = new MaterialsManagementForm(connectionString, userRole);
                waitForm.Close();
                materialsForm.ShowDialog();
            }
        }

        // ОБНОВЛЕНИЕ ДАННЫХ
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadMaterialsData();
        }

        // ЭКСПОРТ В CSV
        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта.", "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv",
                    Title = "Экспорт материалов",
                    FileName = $"Материалы_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveDialog.FileName;
                    ExportToCSV(filePath);

                    MessageBox.Show($"Данные успешно экспортированы в файл:\n{filePath}", "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // Заголовки
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    if (!dataTable.Columns[i].ColumnName.EndsWith("_id"))
                    {
                        writer.Write($"\"{dataTable.Columns[i].ColumnName}\"");
                        if (i < dataTable.Columns.Count - 1)
                            writer.Write(";");
                    }
                }
                writer.WriteLine();

                // Данные
                foreach (DataRow row in dataTable.Rows)
                {
                    int colCount = 0;
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        if (!dataTable.Columns[i].ColumnName.EndsWith("_id"))
                        {
                            string value = row[i]?.ToString() ?? "";
                            value = value.Replace("\"", "\"\"");
                            writer.Write($"\"{value}\"");
                            colCount++;
                            if (colCount < dataTable.Columns.Count - 2) // минус 2 технических поля
                                writer.Write(";");
                        }
                    }
                    writer.WriteLine();
                }
            }
        }

        // НАВИГАЦИЯ
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ЗАГРУЗКА ФОРМЫ
        private void MaterialsForm_Load(object sender, EventArgs e)
        {
            LoadMaterialsData();
        }
    }
}