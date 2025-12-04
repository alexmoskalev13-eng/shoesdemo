using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace demo
{
    public partial class MainForm : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=demo;Integrated Security=True";
        private int userId;
        private string userFullName;
        private string userRole;
        private DataTable productsData;
        private DataTable ordersData;
        private bool isProductsFormActive = true;

        // Контейнер для карточек заказов
        private FlowLayoutPanel flowLayoutPanelOrders;

        public MainForm(int userId, string fullName, string role)
        {
            InitializeComponent();
            this.userId = userId;
            this.userFullName = fullName;
            this.userRole = role;

            InitializeForm();
            LoadProducts();
            ApplyAccessRights();

            // Инициализируем панель для карточек заказов
            InitializeOrdersPanel();
        }

        private void InitializeForm()
        {
            this.Font = new Font("Times New Roman", 10);
            this.BackColor = Color.White;

            lblUserInfo.Text = $"Пользователь: {userFullName}";
            lblUserInfo.ForeColor = Color.DarkGreen;

            btnProducts.BackColor = Color.FromArgb(127, 255, 0);
            btnOrders.BackColor = Color.FromArgb(127, 255, 0);
            btnAdd.BackColor = Color.FromArgb(0, 250, 154);
            btnEdit.BackColor = Color.FromArgb(0, 250, 154);
            btnDelete.BackColor = Color.FromArgb(220, 20, 60);
            btnLogout.BackColor = Color.LightGray;

            SetupDataGridViewStyle(dataGridView);
        }

        private void InitializeOrdersPanel()
        {
            // Создаем FlowLayoutPanel для карточек заказов
            flowLayoutPanelOrders = new FlowLayoutPanel();
            flowLayoutPanelOrders.Location = new Point(10, 200);
            flowLayoutPanelOrders.Size = new Size(780, 400);
            flowLayoutPanelOrders.AutoScroll = true;
            flowLayoutPanelOrders.BackColor = Color.White;
            flowLayoutPanelOrders.BorderStyle = BorderStyle.Fixed3D;
            flowLayoutPanelOrders.Visible = false;
            this.Controls.Add(flowLayoutPanelOrders);
        }

        private void SetupDataGridViewStyle(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;
            dgv.DefaultCellStyle.Font = new Font("Times New Roman", 9);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(127, 255, 0);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT [Артикул], [Наименование товара], [Категория товара], 
                                   [Описание товара], [Производитель], [Поставщик], [Цена], 
                                   [Единица измерения], [Кол-во на складе], [Действующая скидка], [Фото]
                                   FROM Products";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        productsData = new DataTable();
                        adapter.Fill(productsData);

                        dataGridView.DataSource = productsData;

                        // Добавляем проверку наличия колонок перед применением стилей
                        if (dataGridView.Columns.Contains("Действующая скидка"))
                        {
                            ApplyProductRowStyles();
                        }

                        // Если колонка с фото есть, скрываем ее
                        if (dataGridView.Columns.Contains("Фото"))
                        {
                            dataGridView.Columns["Фото"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyProductRowStyles()
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    // ИСПРАВЛЕНО: Правильное имя столбца "Действующая скидка" (без "и" на конце)
                    // Проверка скидки > 15%
                    if (dataGridView.Columns.Contains("Действующая скидка") &&
                        row.Cells["Действующая скидка"].Value != null &&
                        decimal.TryParse(row.Cells["Действующая скидка"].Value.ToString(), out decimal discount))
                    {
                        if (discount > 15)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(46, 139, 87);
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                    }

                    // Проверка наличия товара
                    if (dataGridView.Columns.Contains("Кол-во на складе") &&
                        row.Cells["Кол-во на складе"].Value != null &&
                        int.TryParse(row.Cells["Кол-во на складе"].Value.ToString(), out int quantity))
                    {
                        if (quantity == 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                        }
                    }

                    // Стиль для цены со скидкой
                    if (dataGridView.Columns.Contains("Цена") &&
                        dataGridView.Columns.Contains("Действующая скидка") &&
                        row.Cells["Цена"].Value != null &&
                        row.Cells["Действующая скидка"].Value != null)
                    {
                        if (decimal.TryParse(row.Cells["Цена"].Value.ToString(), out decimal price) &&
                            decimal.TryParse(row.Cells["Действующая скидка"].Value.ToString(), out discount) &&
                            discount > 0)
                        {
                            row.Cells["Цена"].Style.Font = new Font("Times New Roman", 9, FontStyle.Strikeout);
                            row.Cells["Цена"].Style.ForeColor = Color.Red;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения стилей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyAccessRights()
        {
            // Кнопка "Заказы" только для менеджера и администратора
            btnOrders.Visible = (userRole == "Менеджер" || userRole == "Администратор");

            // Кнопки добавления/редактирования/удаления только для администратора
            bool isAdmin = (userRole == "Администратор");
            btnAdd.Visible = isAdmin;
            btnEdit.Visible = isAdmin;
            btnDelete.Visible = isAdmin;

            // Кнопки должны быть доступны и для товаров и для заказов
            btnAdd.Enabled = isAdmin;
            btnEdit.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;

            // Элементы фильтрации и поиска
            bool canSearch = (userRole == "Менеджер" || userRole == "Администратор");
            txtSearch.Visible = canSearch && isProductsFormActive;
            lblSearch.Visible = canSearch && isProductsFormActive;
            cmbSort.Visible = canSearch && isProductsFormActive;
            lblSort.Visible = canSearch && isProductsFormActive;
            cmbFilter.Visible = canSearch && isProductsFormActive;
            lblFilter.Visible = canSearch && isProductsFormActive;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            isProductsFormActive = true;
            LoadProducts();
            ApplyAccessRights();
            lblTitle.Text = "Список товаров";
            LoadSuppliers();

            // Показываем таблицу и скрываем панель заказов
            dataGridView.Visible = true;
            flowLayoutPanelOrders.Visible = false;

            // Показываем элементы фильтрации для товаров
            bool canSearch = (userRole == "Менеджер" || userRole == "Администратор");
            txtSearch.Visible = canSearch;
            lblSearch.Visible = canSearch;
            cmbSort.Visible = canSearch;
            lblSort.Visible = canSearch;
            cmbFilter.Visible = canSearch;
            lblFilter.Visible = canSearch;
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            isProductsFormActive = false;
            LoadOrders();
            ApplyAccessRights();
            lblTitle.Text = "Список заказов";

            // Скрываем таблицу и показываем панель заказов
            dataGridView.Visible = false;
            flowLayoutPanelOrders.Visible = true;

            // Скрываем элементы фильтрации для заказов
            txtSearch.Visible = false;
            lblSearch.Visible = false;
            cmbSort.Visible = false;
            lblSort.Visible = false;
            cmbFilter.Visible = false;
            lblFilter.Visible = false;
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT [Номер заказа], [Артикул заказа], [Дата заказа], 
                                   [Дата доставки], [Адрес пункта выдачи], 
                                   [ФИО авторизированного клиента], [Код для получения], 
                                   [Статус заказа]
                                   FROM Orders ORDER BY [Номер заказа] DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        ordersData = new DataTable();
                        adapter.Fill(ordersData);
                        CreateOrderCards();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateOrderCards()
        {
            // Очищаем панель
            flowLayoutPanelOrders.Controls.Clear();

            if (ordersData == null || ordersData.Rows.Count == 0)
            {
                // Если заказов нет, показываем сообщение
                Label noOrdersLabel = new Label();
                noOrdersLabel.Text = "Заказов не найдено";
                noOrdersLabel.Font = new Font("Times New Roman", 12, FontStyle.Bold);
                noOrdersLabel.ForeColor = Color.Gray;
                noOrdersLabel.AutoSize = true;
                noOrdersLabel.Dock = DockStyle.Fill;
                noOrdersLabel.TextAlign = ContentAlignment.MiddleCenter;
                flowLayoutPanelOrders.Controls.Add(noOrdersLabel);
                return;
            }

            // Создаем карточки для каждого заказа
            foreach (DataRow order in ordersData.Rows)
            {
                Panel card = CreateOrderCard(order);
                flowLayoutPanelOrders.Controls.Add(card);
            }
        }

        private Panel CreateOrderCard(DataRow order)
        {
            // Создаем панель для карточки
            Panel card = new Panel();
            card.Size = new Size(380, 180);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(10);

            // Добавляем тень (эффект)
            card.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                    Color.LightGray, 1, ButtonBorderStyle.Solid,
                    Color.LightGray, 1, ButtonBorderStyle.Solid,
                    Color.LightGray, 1, ButtonBorderStyle.Solid,
                    Color.LightGray, 1, ButtonBorderStyle.Solid);
            };

            // Номер заказа
            Label lblOrderNumber = new Label();
            lblOrderNumber.Text = $"Заказ №{order["Номер заказа"]}";
            lblOrderNumber.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            lblOrderNumber.ForeColor = Color.DarkBlue;
            lblOrderNumber.Location = new Point(10, 10);
            lblOrderNumber.Size = new Size(200, 20);
            card.Controls.Add(lblOrderNumber);

            // Статус заказа
            Label lblStatus = new Label();
            lblStatus.Text = $"Статус: {order["Статус заказа"]}";
            lblStatus.Font = new Font("Times New Roman", 10, FontStyle.Bold);

            // Цвет статуса
            string status = order["Статус заказа"].ToString();
            switch (status.ToLower())
            {
                case "новый":
                    lblStatus.ForeColor = Color.Blue;
                    break;
                case "в обработке":
                    lblStatus.ForeColor = Color.Orange;
                    break;
                case "отправлен":
                    lblStatus.ForeColor = Color.Purple;
                    break;
                case "завершен":
                    lblStatus.ForeColor = Color.Green;
                    break;
                case "отменен":
                    lblStatus.ForeColor = Color.Red;
                    break;
                default:
                    lblStatus.ForeColor = Color.Black;
                    break;
            }

            lblStatus.Location = new Point(10, 35);
            lblStatus.Size = new Size(200, 20);
            card.Controls.Add(lblStatus);

            // Артикул заказа
            Label lblArticleTitle = new Label();
            lblArticleTitle.Text = "Артикул заказа:";
            lblArticleTitle.Font = new Font("Times New Roman", 10);
            lblArticleTitle.Location = new Point(10, 60);
            lblArticleTitle.Size = new Size(120, 20);
            card.Controls.Add(lblArticleTitle);

            // Поле с артикулом (может быть длинным)
            TextBox txtArticle = new TextBox();
            txtArticle.Text = order["Артикул заказа"].ToString();
            txtArticle.Font = new Font("Times New Roman", 9);
            txtArticle.Location = new Point(10, 80);
            txtArticle.Size = new Size(350, 40);
            txtArticle.Multiline = true;
            txtArticle.ScrollBars = ScrollBars.Vertical;
            txtArticle.ReadOnly = true;
            txtArticle.BorderStyle = BorderStyle.FixedSingle;
            txtArticle.BackColor = Color.WhiteSmoke;
            card.Controls.Add(txtArticle);

            // Клиент
            Label lblClient = new Label();
            lblClient.Text = $"Клиент: {order["ФИО авторизированного клиента"]}";
            lblClient.Font = new Font("Times New Roman", 9);
            lblClient.Location = new Point(10, 125);
            lblClient.Size = new Size(350, 15);
            card.Controls.Add(lblClient);

            // Адрес пункта выдачи
            Label lblAddress = new Label();
            lblAddress.Text = $"Пункт выдачи: {order["Адрес пункта выдачи"]}";
            lblAddress.Font = new Font("Times New Roman", 9);
            lblAddress.Location = new Point(10, 140);
            lblAddress.Size = new Size(350, 15);
            card.Controls.Add(lblAddress);

            // Дата заказа и доставки
            Label lblDates = new Label();
            lblDates.Text = $"Заказ: {order["Дата заказа"]} • Доставка: {order["Дата доставки"]}";
            lblDates.Font = new Font("Times New Roman", 9);
            lblDates.Location = new Point(10, 155);
            lblDates.Size = new Size(350, 15);
            card.Controls.Add(lblDates);

            // Добавляем обработчик клика для редактирования
            if (userRole == "Администратор")
            {
                card.Cursor = Cursors.Hand;
                card.Tag = order["Номер заказа"]; // Сохраняем ID заказа в Tag
                card.Click += (sender, e) =>
                {
                    // Выделяем карточку при клике
                    foreach (Control control in flowLayoutPanelOrders.Controls)
                    {
                        if (control is Panel panel)
                        {
                            panel.BackColor = Color.White;
                        }
                    }
                    card.BackColor = Color.FromArgb(240, 248, 255); // Светло-голубой

                    // Можно добавить функциональность при двойном клике
                    if (e is MouseEventArgs mouseArgs && mouseArgs.Clicks == 2)
                    {
                        int selectedOrderId = Convert.ToInt32(card.Tag);
                        OrderEditForm orderForm = new OrderEditForm(selectedOrderId, connectionString);
                        if (orderForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadOrders(); // Обновляем список заказов
                        }
                    }
                };
            }

            return card;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (isProductsFormActive && userRole == "Администратор")
            {
                ProductEditForm editForm = new ProductEditForm(null, connectionString);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
            else if (!isProductsFormActive && userRole == "Администратор")
            {
                // Правильное создание формы редактирования заказа
                OrderEditForm orderForm = new OrderEditForm(null, connectionString);
                if (orderForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (isProductsFormActive && userRole == "Администратор")
            {
                if (dataGridView.SelectedRows.Count > 0)
                {
                    if (dataGridView.Columns.Contains("Артикул") &&
                        dataGridView.SelectedRows[0].Cells["Артикул"].Value != null)
                    {
                        string article = dataGridView.SelectedRows[0].Cells["Артикул"].Value.ToString();
                        ProductEditForm editForm = new ProductEditForm(article, connectionString);
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите товар для редактирования!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (!isProductsFormActive && userRole == "Администратор")
            {
                // Для заказов - находим выделенную карточку
                Panel selectedCard = null;
                foreach (Control control in flowLayoutPanelOrders.Controls)
                {
                    if (control is Panel panel && panel.BackColor == Color.FromArgb(240, 248, 255))
                    {
                        selectedCard = panel;
                        break;
                    }
                }

                if (selectedCard != null && selectedCard.Tag != null)
                {
                    int orderId = Convert.ToInt32(selectedCard.Tag);
                    OrderEditForm orderForm = new OrderEditForm(orderId, connectionString);
                    if (orderForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadOrders();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите заказ для редактирования! (кликните на карточку заказа)", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (isProductsFormActive)
            {
                if (dataGridView.SelectedRows.Count > 0)
                {
                    DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранный товар?",
                        "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection connection = new SqlConnection(connectionString))
                            {
                                connection.Open();

                                if (dataGridView.Columns.Contains("Артикул"))
                                {
                                    string article = dataGridView.SelectedRows[0].Cells["Артикул"].Value?.ToString();
                                    if (string.IsNullOrEmpty(article))
                                    {
                                        MessageBox.Show("Не удалось получить артикул товара!", "Ошибка",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    // Проверяем, есть ли товар в заказах
                                    string checkQuery = "SELECT COUNT(*) FROM OrderItems WHERE [Артикул товара] = @article";
                                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                                    {
                                        checkCmd.Parameters.AddWithValue("@article", article);
                                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                                        if (count > 0)
                                        {
                                            MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах!",
                                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                    }

                                    // Удаляем товар
                                    string deleteQuery = "DELETE FROM Products WHERE [Артикул] = @article";
                                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, connection))
                                    {
                                        deleteCmd.Parameters.AddWithValue("@article", article);
                                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                                        if (rowsAffected > 0)
                                        {
                                            MessageBox.Show("Товар успешно удален!", "Успех",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            LoadProducts();
                                        }
                                        else
                                        {
                                            MessageBox.Show("Товар не найден!", "Ошибка",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите товар для удаления!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (!isProductsFormActive && userRole == "Администратор")
            {
                // Для заказов - находим выделенную карточку
                Panel selectedCard = null;
                foreach (Control control in flowLayoutPanelOrders.Controls)
                {
                    if (control is Panel panel && panel.BackColor == Color.FromArgb(240, 248, 255))
                    {
                        selectedCard = panel;
                        break;
                    }
                }

                if (selectedCard != null && selectedCard.Tag != null)
                {
                    DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранный заказ?",
                        "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            int orderId = Convert.ToInt32(selectedCard.Tag);

                            using (SqlConnection connection = new SqlConnection(connectionString))
                            {
                                connection.Open();

                                // Удаляем заказ
                                string deleteQuery = "DELETE FROM Orders WHERE [Номер заказа] = @orderId";
                                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, connection))
                                {
                                    deleteCmd.Parameters.AddWithValue("@orderId", orderId);
                                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Заказ успешно удален!", "Успех",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        LoadOrders();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Заказ не найден!", "Ошибка",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Выберите заказ для удаления! (кликните на карточку заказа)", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти из системы?",
                "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (productsData != null && isProductsFormActive)
            {
                string searchText = txtSearch.Text.ToLower();
                DataView dv = productsData.DefaultView;

                if (!string.IsNullOrEmpty(searchText))
                {
                    string filter = $"[Наименование товара] LIKE '%{searchText}%' OR " +
                                   $"[Категория товара] LIKE '%{searchText}%' OR " +
                                   $"[Описание товара] LIKE '%{searchText}%' OR " +
                                   $"[Производитель] LIKE '%{searchText}%' OR " +
                                   $"[Поставщик] LIKE '%{searchText}%' OR " +
                                   $"[Артикул] LIKE '%{searchText}%'";
                    dv.RowFilter = filter;
                }
                else
                {
                    dv.RowFilter = string.Empty;
                }
            }
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (productsData != null && isProductsFormActive)
            {
                DataView dv = productsData.DefaultView;

                switch (cmbSort.SelectedIndex)
                {
                    case 0: // По возрастанию количества
                        dv.Sort = "[Кол-во на складе] ASC";
                        break;
                    case 1: // По убыванию количества
                        dv.Sort = "[Кол-во на складе] DESC";
                        break;
                }
            }
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (productsData != null && isProductsFormActive)
            {
                DataView dv = productsData.DefaultView;

                if (cmbFilter.SelectedIndex == 0) // Все поставщики
                {
                    dv.RowFilter = string.Empty;
                }
                else if (cmbFilter.SelectedItem != null)
                {
                    string supplier = cmbFilter.SelectedItem.ToString();
                    dv.RowFilter = $"[Поставщик] = '{supplier.Replace("'", "''")}'";
                }
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT [Поставщик] FROM Products ORDER BY [Поставщик]";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        cmbFilter.Items.Clear();
                        cmbFilter.Items.Add("Все поставщики");

                        while (reader.Read())
                        {
                            cmbFilter.Items.Add(reader["Поставщик"].ToString());
                        }

                        if (cmbFilter.Items.Count > 0)
                            cmbFilter.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();

            // Заполняем комбобокс сортировки
            cmbSort.Items.Clear();
            cmbSort.Items.Add("По возрастанию количества");
            cmbSort.Items.Add("По убыванию количества");
            if (cmbSort.Items.Count > 0)
                cmbSort.SelectedIndex = 0;
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (isProductsFormActive && e.ColumnIndex >= 0 && e.RowIndex >= 0)
            {
                if (dataGridView.Columns[e.ColumnIndex].Name == "Цена" && e.Value != null)
                {
                    DataGridViewRow row = dataGridView.Rows[e.RowIndex];

                    // ИСПРАВЛЕНО: Правильное имя столбца "Действующая скидка"
                    if (dataGridView.Columns.Contains("Действующая скидка") &&
                        row.Cells["Действующая скидка"].Value != null)
                    {
                        if (decimal.TryParse(row.Cells["Действующая скидка"].Value.ToString(), out decimal discount) && discount > 0)
                        {
                            e.CellStyle.Font = new Font("Times New Roman", 9, FontStyle.Strikeout);
                            e.CellStyle.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }
    }
}