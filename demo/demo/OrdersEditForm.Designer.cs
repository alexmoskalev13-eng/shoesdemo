namespace demo
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.TextBox txtOrderNumber;
        private System.Windows.Forms.Label lblArticle;
        private System.Windows.Forms.TextBox txtArticle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblDeliveryPoint;
        private System.Windows.Forms.ComboBox cmbDeliveryPoint;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.TextBox txtOrderDate;
        private System.Windows.Forms.Label lblDeliveryDate;
        private System.Windows.Forms.TextBox txtDeliveryDate;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.TextBox txtClient;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderEditForm));
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.txtOrderNumber = new System.Windows.Forms.TextBox();
            this.lblArticle = new System.Windows.Forms.Label();
            this.txtArticle = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblDeliveryPoint = new System.Windows.Forms.Label();
            this.cmbDeliveryPoint = new System.Windows.Forms.ComboBox();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.txtOrderDate = new System.Windows.Forms.TextBox();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.txtDeliveryDate = new System.Windows.Forms.TextBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.txtClient = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOrderNumber
            // 
            this.lblOrderNumber.AutoSize = true;
            this.lblOrderNumber.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblOrderNumber.Location = new System.Drawing.Point(20, 20);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(109, 19);
            this.lblOrderNumber.TabIndex = 0;
            this.lblOrderNumber.Text = "Номер заказа:";
            // 
            // txtOrderNumber
            // 
            this.txtOrderNumber.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.txtOrderNumber.Location = new System.Drawing.Point(150, 17);
            this.txtOrderNumber.Name = "txtOrderNumber";
            this.txtOrderNumber.ReadOnly = true;
            this.txtOrderNumber.Size = new System.Drawing.Size(100, 27);
            this.txtOrderNumber.TabIndex = 1;
            // 
            // lblArticle
            // 
            this.lblArticle.AutoSize = true;
            this.lblArticle.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblArticle.Location = new System.Drawing.Point(20, 50);
            this.lblArticle.Name = "lblArticle";
            this.lblArticle.Size = new System.Drawing.Size(118, 19);
            this.lblArticle.TabIndex = 2;
            this.lblArticle.Text = "Артикул заказа:";
            // 
            // txtArticle
            // 
            this.txtArticle.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.txtArticle.Location = new System.Drawing.Point(150, 47);
            this.txtArticle.Multiline = true;
            this.txtArticle.Name = "txtArticle";
            this.txtArticle.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtArticle.Size = new System.Drawing.Size(300, 60);
            this.txtArticle.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblStatus.Location = new System.Drawing.Point(20, 120);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(109, 19);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Статус заказа:";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(150, 117);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(200, 27);
            this.cmbStatus.TabIndex = 5;
            // 
            // lblDeliveryPoint
            // 
            this.lblDeliveryPoint.AutoSize = true;
            this.lblDeliveryPoint.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblDeliveryPoint.Location = new System.Drawing.Point(20, 150);
            this.lblDeliveryPoint.Name = "lblDeliveryPoint";
            this.lblDeliveryPoint.Size = new System.Drawing.Size(163, 19);
            this.lblDeliveryPoint.TabIndex = 6;
            this.lblDeliveryPoint.Text = "Адрес пункта выдачи:";
            // 
            // cmbDeliveryPoint
            // 
            this.cmbDeliveryPoint.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.cmbDeliveryPoint.FormattingEnabled = true;
            this.cmbDeliveryPoint.Location = new System.Drawing.Point(150, 147);
            this.cmbDeliveryPoint.Name = "cmbDeliveryPoint";
            this.cmbDeliveryPoint.Size = new System.Drawing.Size(300, 27);
            this.cmbDeliveryPoint.TabIndex = 7;
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblOrderDate.Location = new System.Drawing.Point(20, 180);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(94, 19);
            this.lblOrderDate.TabIndex = 8;
            this.lblOrderDate.Text = "Дата заказа:";
            // 
            // txtOrderDate
            // 
            this.txtOrderDate.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.txtOrderDate.Location = new System.Drawing.Point(150, 177);
            this.txtOrderDate.Name = "txtOrderDate";
            this.txtOrderDate.Size = new System.Drawing.Size(150, 27);
            this.txtOrderDate.TabIndex = 9;
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblDeliveryDate.Location = new System.Drawing.Point(20, 210);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(115, 19);
            this.lblDeliveryDate.TabIndex = 10;
            this.lblDeliveryDate.Text = "Дата доставки:";
            // 
            // txtDeliveryDate
            // 
            this.txtDeliveryDate.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.txtDeliveryDate.Location = new System.Drawing.Point(150, 207);
            this.txtDeliveryDate.Name = "txtDeliveryDate";
            this.txtDeliveryDate.Size = new System.Drawing.Size(150, 27);
            this.txtDeliveryDate.TabIndex = 11;
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblClient.Location = new System.Drawing.Point(20, 240);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(109, 19);
            this.lblClient.TabIndex = 12;
            this.lblClient.Text = "ФИО клиента:";
            // 
            // txtClient
            // 
            this.txtClient.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.txtClient.Location = new System.Drawing.Point(150, 237);
            this.txtClient.Name = "txtClient";
            this.txtClient.Size = new System.Drawing.Size(300, 27);
            this.txtClient.TabIndex = 13;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.lblCode.Location = new System.Drawing.Point(20, 270);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(149, 19);
            this.lblCode.TabIndex = 14;
            this.lblCode.Text = "Код для получения:";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.txtCode.Location = new System.Drawing.Point(150, 267);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(100, 27);
            this.txtCode.TabIndex = 15;
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.btnSave.Location = new System.Drawing.Point(150, 310);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.btnCancel.Location = new System.Drawing.Point(270, 310);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // OrderEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 360);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtClient);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.txtDeliveryDate);
            this.Controls.Add(this.lblDeliveryDate);
            this.Controls.Add(this.txtOrderDate);
            this.Controls.Add(this.lblOrderDate);
            this.Controls.Add(this.cmbDeliveryPoint);
            this.Controls.Add(this.lblDeliveryPoint);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtArticle);
            this.Controls.Add(this.lblArticle);
            this.Controls.Add(this.txtOrderNumber);
            this.Controls.Add(this.lblOrderNumber);
            this.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Редактирование заказа";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}