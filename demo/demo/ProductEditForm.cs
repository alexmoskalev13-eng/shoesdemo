using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace demo
{
    public partial class ProductEditForm : Form
    {
        private string connectionString;
        private string article;
        private bool isNew;
        private string imagePath;
        private string currentImagePath;

        public ProductEditForm(string article, string connectionString)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            this.article = article;
            this.isNew = string.IsNullOrEmpty(article);

            // Установите обработчик закрытия формы
            this.FormClosing += ProductEditForm_FormClosing;

            InitializeForm();
        }

        private void ProductEditForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            ClearImage();
        }

        private void InitializeForm()
        {
            this.Font = new Font("Times New Roman", 10);
            this.BackColor = Color.White;

            btnSave.BackColor = Color.FromArgb(0, 250, 154);
            btnCancel.BackColor = Color.LightGray;
            btnLoadImage.BackColor = Color.FromArgb(127, 255, 0);
            btnRemoveImage.BackColor = Color.FromArgb(220, 20, 60);

            if (isNew)
            {
                this.Text = "Добавление нового товара";
                LoadNextArticle();
            }
            else
            {
                this.Text = "Редактирование товара";
                LoadProductData();
            }

            LoadCategories();
            LoadManufacturers();
        }

        private void LoadNextArticle()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT MAX([Артикул]) FROM Products";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            txtArticle.Text = "А" + (DateTime.Now.ToString("ddHHmmss"));
                        }
                        else
                        {
                            txtArticle.Text = "А" + DateTime.Now.ToString("ddHHmmss");
                        }
                        txtArticle.ReadOnly = false;
                    }
                }
            }
            catch
            {
                txtArticle.Text = "А" + DateTime.Now.ToString("ddHHmmss");
                txtArticle.ReadOnly = false;
            }
        }

        private void LoadProductData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Products WHERE [Артикул] = @article";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@article", article);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtArticle.Text = reader["Артикул"].ToString();
                                txtArticle.ReadOnly = true;
                                txtName.Text = reader["Наименование товара"].ToString();
                                txtUnit.Text = reader["Единица измерения"].ToString();
                                txtPrice.Text = reader["Цена"].ToString();
                                txtSupplier.Text = reader["Поставщик"].ToString();

                                string manufacturer = reader["Производитель"].ToString();
                                if (!string.IsNullOrEmpty(manufacturer))
                                {
                                    cmbManufacturer.Text = manufacturer;
                                }

                                string category = reader["Категория товара"].ToString();
                                if (!string.IsNullOrEmpty(category))
                                {
                                    cmbCategory.Text = category;
                                }

                                txtDiscount.Text = reader["Действующая скидка"].ToString();
                                txtQuantity.Text = reader["Кол-во на складе"].ToString();
                                txtDescription.Text = reader["Описание товара"].ToString();

                                currentImagePath = reader["Фото"]?.ToString();
                                imagePath = currentImagePath;

                                // Очищаем текущее изображение
                                ClearImage();

                                // Загружаем новое изображение
                                if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                                {
                                    try
                                    {
                                        // Используем копию файла для загрузки
                                        using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(currentImagePath)))
                                        {
                                            using (Image originalImage = Image.FromStream(ms))
                                            {
                                                // Создаем копию для PictureBox
                                                Bitmap imageCopy = new Bitmap(originalImage);
                                                pictureBoxProduct.Image = imageCopy;
                                            }
                                        }
                                    }
                                    catch (Exception imgEx)
                                    {
                                        MessageBox.Show($"Ошибка загрузки изображения: {imgEx.Message}", "Ошибка",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                }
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

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT [Категория товара] FROM Products ORDER BY [Категория товара]";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbCategory.Items.Add(reader["Категория товара"].ToString());
                        }
                    }
                }
            }
            catch
            {
                cmbCategory.Items.Add("Мужская обувь");
                cmbCategory.Items.Add("Женская обувь");
                cmbCategory.Items.Add("Детская обувь");
            }
        }

        private void LoadManufacturers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT DISTINCT [Производитель] FROM Products ORDER BY [Производитель]";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbManufacturer.Items.Add(reader["Производитель"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp, *.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Освобождаем предыдущее изображение
                    ClearImage();

                    // Загружаем новое изображение
                    using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(openFileDialog.FileName)))
                    {
                        using (Image originalImage = Image.FromStream(ms))
                        {
                            // Изменяем размер до 300x200 с сохранением пропорций
                            int targetWidth = 300;
                            int targetHeight = 200;

                            double ratio = Math.Min((double)targetWidth / originalImage.Width,
                                                  (double)targetHeight / originalImage.Height);

                            int newWidth = (int)(originalImage.Width * ratio);
                            int newHeight = (int)(originalImage.Height * ratio);

                            Bitmap resizedImage = new Bitmap(targetWidth, targetHeight);
                            using (Graphics g = Graphics.FromImage(resizedImage))
                            {
                                g.Clear(Color.White); // Белый фон
                                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                g.DrawImage(originalImage,
                                           (targetWidth - newWidth) / 2,
                                           (targetHeight - newHeight) / 2,
                                           newWidth,
                                           newHeight);
                            }

                            // Устанавливаем новое изображение
                            pictureBoxProduct.Image = resizedImage;
                            imagePath = openFileDialog.FileName;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            ClearImage();
            imagePath = null;
        }

        private void ClearImage()
        {
            if (pictureBoxProduct.Image != null)
            {
                Image img = pictureBoxProduct.Image;
                pictureBoxProduct.Image = null;
                img.Dispose();
                img = null;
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

                    string savePath = null;

                    // Обработка изображения
                    if (pictureBoxProduct.Image != null && !string.IsNullOrEmpty(imagePath))
                    {
                        // Определяем путь для сохранения
                        string appPath = Application.StartupPath;
                        string imagesFolder = Path.Combine(appPath, "ProductImages");

                        if (!Directory.Exists(imagesFolder))
                            Directory.CreateDirectory(imagesFolder);

                        // Удаляем старое изображение если редактируем
                        if (!isNew && !string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                        {
                            try
                            {
                                // Освобождаем изображение перед удалением
                                ClearImage();
                                GC.Collect();
                                GC.WaitForPendingFinalizers();

                                // Проверяем, не используется ли файл
                                for (int i = 0; i < 3; i++)
                                {
                                    try
                                    {
                                        File.Delete(currentImagePath);
                                        break;
                                    }
                                    catch
                                    {
                                        System.Threading.Thread.Sleep(100);
                                    }
                                }
                            }
                            catch
                            {
                                // Игнорируем ошибки удаления
                            }
                        }

                        // Сохраняем новое изображение
                        string extension = Path.GetExtension(imagePath);
                        if (string.IsNullOrEmpty(extension))
                            extension = ".jpg";

                        savePath = Path.Combine(imagesFolder, $"{txtArticle.Text}_{Guid.NewGuid():N}{extension}");

                        // Если файл уже существует, удаляем его
                        if (File.Exists(savePath))
                        {
                            try
                            {
                                File.Delete(savePath);
                            }
                            catch
                            {
                                // Игнорируем ошибки удаления
                            }
                        }

                        // Сохраняем изображение с проверкой на null
                        if (pictureBoxProduct.Image != null)
                        {
                            try
                            {
                                string saveExtension = Path.GetExtension(savePath).ToLower();
                                System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Jpeg;

                                switch (saveExtension)
                                {
                                    case ".png":
                                        format = System.Drawing.Imaging.ImageFormat.Png;
                                        break;
                                    case ".bmp":
                                        format = System.Drawing.Imaging.ImageFormat.Bmp;
                                        break;
                                    case ".gif":
                                        format = System.Drawing.Imaging.ImageFormat.Gif;
                                        break;
                                    default:
                                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                        break;
                                }

                                // Используем копию для сохранения
                                using (Bitmap imageToSave = new Bitmap(pictureBoxProduct.Image))
                                {
                                    imageToSave.Save(savePath, format);
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка сохранения изображения: {ex.Message}", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                savePath = null;
                            }
                        }
                    }
                    else if (pictureBoxProduct.Image == null && !isNew && !string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                    {
                        // Если изображение было удалено
                        try
                        {
                            ClearImage();
                            GC.Collect();
                            GC.WaitForPendingFinalizers();

                            for (int i = 0; i < 3; i++)
                            {
                                try
                                {
                                    File.Delete(currentImagePath);
                                    break;
                                }
                                catch
                                {
                                    System.Threading.Thread.Sleep(100);
                                }
                            }
                        }
                        catch
                        {
                            // Игнорируем ошибки удаления
                        }
                        savePath = null;
                    }
                    else
                    {
                        // Сохраняем старый путь к изображению
                        savePath = currentImagePath;
                    }

                    if (isNew)
                    {
                        InsertProduct(connection, savePath);
                    }
                    else
                    {
                        UpdateProduct(connection, savePath);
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
                MessageBox.Show("Введите артикул товара!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtArticle.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену (неотрицательное число)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrice.Focus();
                txtPrice.SelectAll();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (неотрицательное целое число)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtQuantity.Focus();
                txtQuantity.SelectAll();
                return false;
            }

            if (!decimal.TryParse(txtDiscount.Text, out decimal discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Введите корректную скидку (от 0 до 100)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiscount.Focus();
                txtDiscount.SelectAll();
                return false;
            }

            if (string.IsNullOrEmpty(txtUnit.Text))
            {
                MessageBox.Show("Введите единицу измерения!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUnit.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtSupplier.Text))
            {
                MessageBox.Show("Введите поставщика!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSupplier.Focus();
                return false;
            }

            return true;
        }

        private void InsertProduct(SqlConnection connection, string photoPath)
        {
            string query = @"INSERT INTO Products ([Артикул], [Наименование товара], [Единица измерения], 
                          [Цена], [Поставщик], [Производитель], [Категория товара], 
                          [Действующая скидка], [Кол-во на складе], [Описание товара], [Фото])
                          VALUES (@article, @name, @unit, @price, @supplier, @manufacturer, 
                          @category, @discount, @quantity, @description, @photo)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddParameters(command, photoPath);
                command.ExecuteNonQuery();
                MessageBox.Show("Товар успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateProduct(SqlConnection connection, string photoPath)
        {
            string query = @"UPDATE Products SET 
                          [Наименование товара] = @name,
                          [Единица измерения] = @unit,
                          [Цена] = @price,
                          [Поставщик] = @supplier,
                          [Производитель] = @manufacturer,
                          [Категория товара] = @category,
                          [Действующая скидка] = @discount,
                          [Кол-во на складе] = @quantity,
                          [Описание товара] = @description,
                          [Фото] = @photo
                          WHERE [Артикул] = @article";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddParameters(command, photoPath);
                command.ExecuteNonQuery();
                MessageBox.Show("Товар успешно обновлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddParameters(SqlCommand command, string photoPath)
        {
            command.Parameters.AddWithValue("@article", txtArticle.Text);
            command.Parameters.AddWithValue("@name", txtName.Text);
            command.Parameters.AddWithValue("@unit", txtUnit.Text);
            command.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
            command.Parameters.AddWithValue("@supplier", txtSupplier.Text);
            command.Parameters.AddWithValue("@manufacturer", string.IsNullOrEmpty(cmbManufacturer.Text) ? DBNull.Value : (object)cmbManufacturer.Text);
            command.Parameters.AddWithValue("@category", string.IsNullOrEmpty(cmbCategory.Text) ? DBNull.Value : (object)cmbCategory.Text);
            command.Parameters.AddWithValue("@discount", decimal.Parse(txtDiscount.Text));
            command.Parameters.AddWithValue("@quantity", int.Parse(txtQuantity.Text));
            command.Parameters.AddWithValue("@description", string.IsNullOrEmpty(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text);
            command.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(photoPath) ? DBNull.Value : (object)photoPath);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}