using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace demo
{
    public partial class OrderEditForm : Form
    {
        private string connectionString;
        private int? orderId;
        private bool isNew;

        public OrderEditForm(int? orderId, string connectionString)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.orderId = orderId;
            this.isNew = !orderId.HasValue;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Font = new System.Drawing.Font("Times New Roman", 10);
            this.BackColor = System.Drawing.Color.White;

            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 250, 154);
            btnCancel.BackColor = System.Drawing.Color.LightGray;

            if (isNew)
            {
                this.Text = "Добавление нового заказа";
                LoadNextOrderNumber();
            }
            else
            {
                this.Text = "Редактирование заказа";
                LoadOrderData();
            }

            LoadStatuses();
            LoadDeliveryPoints();
        }

        private void LoadNextOrderNumber()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT MAX([Номер заказа]) FROM Orders";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();
                        int nextNumber = (result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;
                        txtOrderNumber.Text = nextNumber.ToString();
                        txtOrderNumber.ReadOnly = true;
                    }
                }
            }
            catch
            {
                txtOrderNumber.Text = "1";
                txtOrderNumber.ReadOnly = true;
            }
        }

        private void LoadOrderData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Orders WHERE [Номер заказа] = @orderId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId.Value);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtOrderNumber.Text = reader["Номер заказа"].ToString();
                                txtOrderNumber.ReadOnly = true;
                                txtArticle.Text = reader["Артикул заказа"].ToString();
                                txtOrderDate.Text = reader["Дата заказа"].ToString();
                                txtDeliveryDate.Text = reader["Дата доставки"].ToString();
                                cmbDeliveryPoint.Text = reader["Адрес пункта выдачи"].ToString();
                                txtClient.Text = reader["ФИО авторизированного клиента"].ToString();
                                txtCode.Text = reader["Код для получения"].ToString();
                                cmbStatus.Text = reader["Статус заказа"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Новый");
            cmbStatus.Items.Add("В обработке");
            cmbStatus.Items.Add("Отправлен");
            cmbStatus.Items.Add("Завершен");
            cmbStatus.Items.Add("Отменен");
        }

        private void LoadDeliveryPoints()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT [Адрес пункта выдачи] FROM Orders ORDER BY [Адрес пункта выдачи]";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string address = reader["Адрес пункта выдачи"].ToString();
                            if (!string.IsNullOrEmpty(address) && !cmbDeliveryPoint.Items.Contains(address))
                            {
                                cmbDeliveryPoint.Items.Add(address);
                            }
                        }
                    }

                    // Также загружаем из таблицы DeliveryPoints
                    query = "SELECT [Адрес] FROM DeliveryPoints ORDER BY [Адрес]";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string address = reader["Адрес"].ToString();
                            if (!string.IsNullOrEmpty(address) && !cmbDeliveryPoint.Items.Contains(address))
                            {
                                cmbDeliveryPoint.Items.Add(address);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пунктов выдачи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    if (isNew)
                    {
                        InsertOrder(connection);
                    }
                    else
                    {
                        UpdateOrder(connection);
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(txtArticle.Text))
            {
                MessageBox.Show("Введите артикулы товаров!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtArticle.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtOrderDate.Text))
            {
                MessageBox.Show("Введите дату заказа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOrderDate.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtDeliveryDate.Text))
            {
                MessageBox.Show("Введите дату доставки!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDeliveryDate.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(cmbDeliveryPoint.Text))
            {
                MessageBox.Show("Выберите пункт выдачи!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbDeliveryPoint.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtClient.Text))
            {
                MessageBox.Show("Введите ФИО клиента!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClient.Focus();
                return false;
            }

            if (!int.TryParse(txtCode.Text, out int code) || code < 0)
            {
                MessageBox.Show("Введите корректный код получения (положительное целое число)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCode.Focus();
                txtCode.SelectAll();
                return false;
            }

            if (string.IsNullOrEmpty(cmbStatus.Text))
            {
                MessageBox.Show("Выберите статус заказа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbStatus.Focus();
                return false;
            }

            return true;
        }

        private void InsertOrder(SqlConnection connection)
        {
            string query = @"INSERT INTO Orders ([Артикул заказа], [Дата заказа], [Дата доставки], 
                          [Адрес пункта выдачи], [ФИО авторизированного клиента], 
                          [Код для получения], [Статус заказа])
                          VALUES (@article, @orderDate, @deliveryDate, @deliveryPoint, 
                          @client, @code, @status)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddParameters(command);
                command.ExecuteNonQuery();
                MessageBox.Show("Заказ успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateOrder(SqlConnection connection)
        {
            string query = @"UPDATE Orders SET 
                          [Артикул заказа] = @article,
                          [Дата заказа] = @orderDate,
                          [Дата доставки] = @deliveryDate,
                          [Адрес пункта выдачи] = @deliveryPoint,
                          [ФИО авторизированного клиента] = @client,
                          [Код для получения] = @code,
                          [Статус заказа] = @status
                          WHERE [Номер заказа] = @orderNumber";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@orderNumber", orderId.Value);
                AddParameters(command);
                command.ExecuteNonQuery();
                MessageBox.Show("Заказ успешно обновлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddParameters(SqlCommand command)
        {
            command.Parameters.AddWithValue("@article", txtArticle.Text);
            command.Parameters.AddWithValue("@orderDate", txtOrderDate.Text);
            command.Parameters.AddWithValue("@deliveryDate", txtDeliveryDate.Text);
            command.Parameters.AddWithValue("@deliveryPoint", cmbDeliveryPoint.Text);
            command.Parameters.AddWithValue("@client", txtClient.Text);
            command.Parameters.AddWithValue("@code", int.Parse(txtCode.Text));
            command.Parameters.AddWithValue("@status", cmbStatus.Text);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}