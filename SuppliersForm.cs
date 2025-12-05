using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MozaikaApp.Styles;

namespace MozaikaApp
{
    public partial class SuppliersForm : Form
    {
        private string connectionString;
        private string userRole;
        private DataTable dataTable;

        // Элементы интерфейса
        private DataGridView dataGridViewSuppliers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSave;
        private Button btnRefresh;
        private Button btnBack;
        private Label lblTitle;
        private Label lblRecordCount;

        public SuppliersForm(string connectionString, string userRole)
        {
            this.connectionString = connectionString;
            this.userRole = userRole;

            InitializeInterface();
            ApplyStyleToControls();
            SetupRoleBasedAccess();
            LoadSuppliersData();
        }

        private void InitializeInterface()
        {
            // Применить стиль к форме
            ApplyStyle.ApplyToForm(this, new Size(1200, 600));
            this.Text = $"Управление поставщиками - {userRole}";

            // Заголовок
            lblTitle = ApplyStyle.CreateFormTitle("🏢 Управление поставщиками", new Point(20, 20));
            lblTitle.Size = new Size(500, 40);
            this.Controls.Add(lblTitle);

            // DataGridView для поставщиков
            dataGridViewSuppliers = new DataGridView
            {
                Name = "dataGridViewSuppliers",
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
            dataGridViewSuppliers.CellDoubleClick += DataGridViewSuppliers_CellDoubleClick;
            this.Controls.Add(dataGridViewSuppliers);

            // Статистика
            lblRecordCount = new Label
            {
                Text = "Записей: 0",
                Location = new Point(20, 430),
                Size = new Size(150, 25),
                ForeColor = ApplyStyle.TitleColor
            };
            this.Controls.Add(lblRecordCount);

            // Панель кнопок CRUD
            btnAdd = new Button
            {
                Text = "➕ Добавить",
                Location = new Point(20, 470),
                Size = new Size(120, 40)
            };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnEdit = new Button
            {
                Text = "✏️ Редактировать",
                Location = new Point(150, 470),
                Size = new Size(140, 40)
            };
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            btnDelete = new Button
            {
                Text = "🗑️ Удалить",
                Location = new Point(300, 470),
                Size = new Size(120, 40)
            };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnSave = new Button
            {
                Text = "💾 Сохранить",
                Location = new Point(430, 470),
                Size = new Size(120, 40)
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Location = new Point(560, 470),
                Size = new Size(120, 40)
            };
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnBack = new Button
            {
                Text = "← Назад",
                Location = new Point(1040, 470),
                Size = new Size(120, 40)
            };
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);
        }

        private void ApplyStyleToControls()
        {
            // Применить стиль к заголовку
            ApplyStyle.ApplyTitleStyle(lblTitle);

            // Применить стиль к метке
            ApplyStyle.ApplyLabelStyle(lblRecordCount);

            // Применить стиль к кнопкам CRUD
            ApplyStyle.ApplyMainButtonStyle(btnAdd);
            ApplyStyle.ApplyMainButtonStyle(btnEdit);
            ApplyStyle.ApplyMainButtonStyle(btnDelete);
            ApplyStyle.ApplyMainButtonStyle(btnSave);
            ApplyStyle.ApplyMainButtonStyle(btnRefresh);

            // Применить стиль к кнопке Назад
            ApplyStyle.ApplyExitButtonStyle(btnBack);

            // Применить стиль к DataGridView
            ApplyStyle.ApplyDataGridViewStyle(dataGridViewSuppliers);
        }

        private void SetupRoleBasedAccess()
        {
            // Настройка доступа в зависимости от роли
            switch (userRole)
            {
                case "Администратор":
                case "Админ": // Добавляем оба варианта на всякий случай
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnSave.Enabled = true;
                    break;

                case "Менеджер":
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnSave.Enabled = true;
                    break;

                case "Технолог":
                    btnAdd.Enabled = false;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnSave.Enabled = false;
                    break;
            }
        }

        private void LoadSuppliersData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Запрос для таблицы SUPPLIERS
                    string query = "SELECT * FROM SUPPLIERS ORDER BY supplier_id";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Настраиваем DataGridView
                        dataGridViewSuppliers.DataSource = dataTable;
                        dataGridViewSuppliers.ReadOnly = true; // По умолчанию только чтение

                        // Настраиваем столбцы для удобства
                        if (dataGridViewSuppliers.Columns.Contains("supplier_id"))
                        {
                            dataGridViewSuppliers.Columns["supplier_id"].HeaderText = "ID поставщика";
                            dataGridViewSuppliers.Columns["supplier_id"].ReadOnly = true;
                        }

                        if (dataGridViewSuppliers.Columns.Contains("supplier_name"))
                        {
                            dataGridViewSuppliers.Columns["supplier_name"].HeaderText = "Название поставщика";
                        }

                        if (dataGridViewSuppliers.Columns.Contains("rating"))
                        {
                            dataGridViewSuppliers.Columns["rating"].HeaderText = "Рейтинг";
                            // Для отображения рейтинга с 2 знаками после запятой
                            dataGridViewSuppliers.Columns["rating"].DefaultCellStyle.Format = "N2";
                        }

                        if (dataGridViewSuppliers.Columns.Contains("start_date"))
                        {
                            dataGridViewSuppliers.Columns["start_date"].HeaderText = "Дата начала сотрудничества";
                            // Формат даты
                            dataGridViewSuppliers.Columns["start_date"].DefaultCellStyle.Format = "dd.MM.yyyy";
                        }

                        lblRecordCount.Text = $"Записей: {dataTable.Rows.Count}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ДОБАВЛЕНИЕ
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Включаем режим добавления
                dataGridViewSuppliers.ReadOnly = false;
                dataGridViewSuppliers.AllowUserToAddRows = true;

                // Добавляем новую строку в DataTable
                DataRow newRow = dataTable.NewRow();

                // Устанавливаем значения по умолчанию для SUPPLIERS
                newRow["supplier_name"] = "Новый поставщик";
                newRow["rating"] = 0.0; // Десятичное значение для рейтинга
                newRow["start_date"] = DateTime.Today; // Текущая дата

                dataTable.Rows.Add(newRow);

                // Прокручиваем к новой строке
                int newRowIndex = dataTable.Rows.Count - 1;
                if (newRowIndex >= 0 && newRowIndex < dataGridViewSuppliers.Rows.Count)
                {
                    dataGridViewSuppliers.CurrentCell = dataGridViewSuppliers.Rows[newRowIndex].Cells["supplier_name"];
                    dataGridViewSuppliers.BeginEdit(true);
                }

                MessageBox.Show("Введите данные нового поставщика. Для сохранения нажмите кнопку 'Сохранить'.",
                    "Добавление поставщика",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // РЕДАКТИРОВАНИЕ
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.CurrentRow != null && !dataGridViewSuppliers.CurrentRow.IsNewRow)
            {
                // Включаем редактирование всех ячеек
                dataGridViewSuppliers.ReadOnly = false;
                dataGridViewSuppliers.AllowUserToAddRows = false;

                // Разрешаем редактирование всех столбцов, кроме ID
                foreach (DataGridViewColumn column in dataGridViewSuppliers.Columns)
                {
                    if (column.Name != "supplier_id")
                    {
                        column.ReadOnly = false;
                    }
                }

                // Переводим текущую строку в режим редактирования
                dataGridViewSuppliers.CurrentCell = dataGridViewSuppliers.CurrentRow.Cells["supplier_name"];
                dataGridViewSuppliers.BeginEdit(true);

                MessageBox.Show("Редактирование разрешено для всех полей.\nВнесите изменения и нажмите кнопку 'Сохранить'.",
                    "Редактирование поставщика",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите поставщика для редактирования.", "Редактирование",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // СОХРАНЕНИЕ
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Завершаем редактирование текущей ячейки
                if (dataGridViewSuppliers.IsCurrentCellDirty)
                {
                    dataGridViewSuppliers.EndEdit();
                }

                // Применяем все ожидающие изменения DataTable
                if (dataTable.GetChanges() != null)
                {
                    // Валидация данных для SUPPLIERS
                    bool validationPassed = true;
                    string validationMessage = "";

                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
                        {
                            // Проверка обязательного поля "supplier_name"
                            if (row["supplier_name"] == DBNull.Value || string.IsNullOrEmpty(row["supplier_name"].ToString()))
                            {
                                validationPassed = false;
                                validationMessage += "Не заполнено название поставщика.\n";
                            }

                            // Проверка рейтинга (должен быть от 0 до 5 или 0 до 10 в зависимости от системы)
                            if (row["rating"] != DBNull.Value)
                            {
                                decimal rating = Convert.ToDecimal(row["rating"]);
                                if (rating < 0 || rating > 10) // Предполагаем шкалу 0-10
                                {
                                    validationPassed = false;
                                    validationMessage += $"Поставщик '{row["supplier_name"]}': рейтинг должен быть от 0 до 10.\n";
                                }
                            }

                            // Проверка даты (не может быть в будущем для start_date)
                            if (row["start_date"] != DBNull.Value)
                            {
                                DateTime startDate = Convert.ToDateTime(row["start_date"]);
                                if (startDate > DateTime.Today)
                                {
                                    validationPassed = false;
                                    validationMessage += $"Поставщик '{row["supplier_name"]}': дата начала не может быть в будущем.\n";
                                }
                            }
                        }
                    }

                    if (!validationPassed)
                    {
                        MessageBox.Show($"Обнаружены ошибки:\n\n{validationMessage}\nИсправьте ошибки и попробуйте снова.",
                            "Ошибка валидации",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Сохраняем изменения в БД
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "SELECT * FROM SUPPLIERS";

                        using (SqlDataAdapter updateAdapter = new SqlDataAdapter(query, conn))
                        {
                            SqlCommandBuilder builder = new SqlCommandBuilder(updateAdapter);
                            int rowsAffected = updateAdapter.Update(dataTable);

                            MessageBox.Show($"Изменения сохранены успешно.\nОбновлено записей: {rowsAffected}",
                                "Сохранение",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Обновляем данные
                            LoadSuppliersData();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Нет изменений для сохранения.", "Сохранение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Ошибка базы данных: {sqlEx.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Возвращаем режим только для чтения
                dataGridViewSuppliers.ReadOnly = true;
                dataGridViewSuppliers.AllowUserToAddRows = false;

                // Отключаем редактирование всех столбцов
                foreach (DataGridViewColumn column in dataGridViewSuppliers.Columns)
                {
                    column.ReadOnly = true;
                }
            }
        }

        // УДАЛЕНИЕ
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.CurrentRow != null && !dataGridViewSuppliers.CurrentRow.IsNewRow)
            {
                try
                {
                    DataGridViewRow selectedRow = dataGridViewSuppliers.CurrentRow;

                    // Получаем ID поставщика
                    int supplierId = Convert.ToInt32(selectedRow.Cells["supplier_id"].Value);
                    string supplier_name = selectedRow.Cells["supplier_name"].Value?.ToString() ?? "Без названия";

                    DialogResult result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить поставщика?\n\n" +
                        $"Название: {supplier_name}\n" +
                        $"ID: {supplierId}\n\n" +
                        "Внимание: удаление поставщика может повлиять на связанные материалы!",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();

                            // Проверка на использование поставщика в таблице MATERIALS
                            string checkQuery = "SELECT COUNT(*) FROM MATERIALS WHERE supplier_id = @SupplierId";

                            bool hasReferences = false;
                            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                            {
                                checkCmd.Parameters.AddWithValue("@SupplierId", supplierId);
                                int count = (int)checkCmd.ExecuteScalar();
                                hasReferences = count > 0;
                            }

                            if (hasReferences)
                            {
                                MessageBox.Show("Нельзя удалить поставщика, так как он используется в таблице материалов!\n\n" +
                                    "Сначала измените или удалите связанные материалы.",
                                    "Ошибка удаления",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // Удаляем поставщика
                            string deleteQuery = "DELETE FROM SUPPLIERS WHERE supplier_id = @SupplierId";
                            using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                            {
                                deleteCmd.Parameters.AddWithValue("@SupplierId", supplierId);
                                int rowsAffected = deleteCmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Поставщик успешно удален.", "Удаление",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    // Обновляем данные
                                    LoadSuppliersData();
                                }
                                else
                                {
                                    MessageBox.Show("Поставщик не найден или уже удален.", "Удаление",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    if (sqlEx.Number == 547) // Ошибка внешнего ключа
                    {
                        MessageBox.Show("Нельзя удалить поставщика, так как он используется в других таблицах!",
                            "Ошибка удаления",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка базы данных: {sqlEx.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DataGridViewSuppliers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridViewSuppliers.Rows[e.RowIndex].IsNewRow)
            {
                BtnEdit_Click(sender, e);
            }
        }

        // ОБНОВЛЕНИЕ
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadSuppliersData();
        }

        // НАЗАД
        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ЗАГРУЗКА ФОРМЫ
        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            LoadSuppliersData();
        }
    }
}