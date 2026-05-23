namespace CompanyManagementSystem
{
    partial class ProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnView_All = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnInsert = new System.Windows.Forms.Button();
            this.lbl_PRD_stock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lbl_PRD_Menufacturer = new System.Windows.Forms.Label();
            this.txtManufacturer = new System.Windows.Forms.TextBox();
            this.lbl_PRD_expiry = new System.Windows.Forms.Label();
            this.txtExpiry = new System.Windows.Forms.TextBox();
            this.lbl_PRD_selling_price = new System.Windows.Forms.Label();
            this.txtSellingPrice = new System.Windows.Forms.TextBox();
            this.lbl_PRD_buying_price = new System.Windows.Forms.Label();
            this.txtBuyingPrice = new System.Windows.Forms.TextBox();
            this.lbl_PRD_Title = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lbl_PRD_ID = new System.Windows.Forms.Label();
            this.txtPrdID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(94, 321);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(953, 267);
            this.dataGridView1.TabIndex = 45;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(972, 219);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 44;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click_1);
            // 
            // btnView_All
            // 
            this.btnView_All.Location = new System.Drawing.Point(870, 219);
            this.btnView_All.Name = "btnView_All";
            this.btnView_All.Size = new System.Drawing.Size(75, 23);
            this.btnView_All.TabIndex = 43;
            this.btnView_All.Text = "View All";
            this.btnView_All.UseVisualStyleBackColor = true;
            this.btnView_All.Click += new System.EventHandler(this.btnView_All_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(972, 158);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 42;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(870, 158);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(972, 108);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 40;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click_1);
            // 
            // btnInsert
            // 
            this.btnInsert.Location = new System.Drawing.Point(870, 107);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(75, 23);
            this.btnInsert.TabIndex = 39;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // lbl_PRD_stock
            // 
            this.lbl_PRD_stock.AutoSize = true;
            this.lbl_PRD_stock.Location = new System.Drawing.Point(471, 222);
            this.lbl_PRD_stock.Name = "lbl_PRD_stock";
            this.lbl_PRD_stock.Size = new System.Drawing.Size(75, 16);
            this.lbl_PRD_stock.TabIndex = 36;
            this.lbl_PRD_stock.Text = "PRD_stock";
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(604, 217);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(207, 22);
            this.txtStock.TabIndex = 35;
            // 
            // lbl_PRD_Menufacturer
            // 
            this.lbl_PRD_Menufacturer.AutoSize = true;
            this.lbl_PRD_Menufacturer.Location = new System.Drawing.Point(471, 164);
            this.lbl_PRD_Menufacturer.Name = "lbl_PRD_Menufacturer";
            this.lbl_PRD_Menufacturer.Size = new System.Drawing.Size(120, 16);
            this.lbl_PRD_Menufacturer.TabIndex = 34;
            this.lbl_PRD_Menufacturer.Text = "PRD_Menufacturer";
            // 
            // txtManufacturer
            // 
            this.txtManufacturer.Location = new System.Drawing.Point(604, 164);
            this.txtManufacturer.Name = "txtManufacturer";
            this.txtManufacturer.Size = new System.Drawing.Size(207, 22);
            this.txtManufacturer.TabIndex = 33;
            // 
            // lbl_PRD_expiry
            // 
            this.lbl_PRD_expiry.AutoSize = true;
            this.lbl_PRD_expiry.Location = new System.Drawing.Point(471, 109);
            this.lbl_PRD_expiry.Name = "lbl_PRD_expiry";
            this.lbl_PRD_expiry.Size = new System.Drawing.Size(72, 16);
            this.lbl_PRD_expiry.TabIndex = 32;
            this.lbl_PRD_expiry.Text = "EMP_Dept";
            // 
            // txtExpiry
            // 
            this.txtExpiry.Location = new System.Drawing.Point(604, 109);
            this.txtExpiry.Name = "txtExpiry";
            this.txtExpiry.Size = new System.Drawing.Size(207, 22);
            this.txtExpiry.TabIndex = 31;
            // 
            // lbl_PRD_selling_price
            // 
            this.lbl_PRD_selling_price.AutoSize = true;
            this.lbl_PRD_selling_price.Location = new System.Drawing.Point(91, 274);
            this.lbl_PRD_selling_price.Name = "lbl_PRD_selling_price";
            this.lbl_PRD_selling_price.Size = new System.Drawing.Size(119, 16);
            this.lbl_PRD_selling_price.TabIndex = 30;
            this.lbl_PRD_selling_price.Text = "PRD_selling_price";
            // 
            // txtSellingPrice
            // 
            this.txtSellingPrice.Location = new System.Drawing.Point(226, 268);
            this.txtSellingPrice.Name = "txtSellingPrice";
            this.txtSellingPrice.Size = new System.Drawing.Size(207, 22);
            this.txtSellingPrice.TabIndex = 29;
            // 
            // lbl_PRD_buying_price
            // 
            this.lbl_PRD_buying_price.AutoSize = true;
            this.lbl_PRD_buying_price.Location = new System.Drawing.Point(91, 217);
            this.lbl_PRD_buying_price.Name = "lbl_PRD_buying_price";
            this.lbl_PRD_buying_price.Size = new System.Drawing.Size(120, 16);
            this.lbl_PRD_buying_price.TabIndex = 28;
            this.lbl_PRD_buying_price.Text = "PRD_buying_price";
            // 
            // txtBuyingPrice
            // 
            this.txtBuyingPrice.Location = new System.Drawing.Point(226, 219);
            this.txtBuyingPrice.Name = "txtBuyingPrice";
            this.txtBuyingPrice.Size = new System.Drawing.Size(207, 22);
            this.txtBuyingPrice.TabIndex = 27;
            // 
            // lbl_PRD_Title
            // 
            this.lbl_PRD_Title.AutoSize = true;
            this.lbl_PRD_Title.Location = new System.Drawing.Point(91, 159);
            this.lbl_PRD_Title.Name = "lbl_PRD_Title";
            this.lbl_PRD_Title.Size = new System.Drawing.Size(69, 16);
            this.lbl_PRD_Title.TabIndex = 26;
            this.lbl_PRD_Title.Text = "PRD_Title";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(226, 159);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(207, 22);
            this.txtTitle.TabIndex = 25;
            // 
            // lbl_PRD_ID
            // 
            this.lbl_PRD_ID.AutoSize = true;
            this.lbl_PRD_ID.Location = new System.Drawing.Point(91, 103);
            this.lbl_PRD_ID.Name = "lbl_PRD_ID";
            this.lbl_PRD_ID.Size = new System.Drawing.Size(56, 16);
            this.lbl_PRD_ID.TabIndex = 24;
            this.lbl_PRD_ID.Text = "PRD_ID";
            // 
            // txtPrdID
            // 
            this.txtPrdID.Location = new System.Drawing.Point(226, 103);
            this.txtPrdID.Name = "txtPrdID";
            this.txtPrdID.Size = new System.Drawing.Size(207, 22);
            this.txtPrdID.TabIndex = 23;
            // 
            // ProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1138, 690);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnView_All);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.lbl_PRD_stock);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.lbl_PRD_Menufacturer);
            this.Controls.Add(this.txtManufacturer);
            this.Controls.Add(this.lbl_PRD_expiry);
            this.Controls.Add(this.txtExpiry);
            this.Controls.Add(this.lbl_PRD_selling_price);
            this.Controls.Add(this.txtSellingPrice);
            this.Controls.Add(this.lbl_PRD_buying_price);
            this.Controls.Add(this.txtBuyingPrice);
            this.Controls.Add(this.lbl_PRD_Title);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lbl_PRD_ID);
            this.Controls.Add(this.txtPrdID);
            this.Name = "ProductForm";
            this.Text = "ProductForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnView_All;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Label lbl_PRD_stock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lbl_PRD_Menufacturer;
        private System.Windows.Forms.TextBox txtManufacturer;
        private System.Windows.Forms.Label lbl_PRD_expiry;
        private System.Windows.Forms.TextBox txtExpiry;
        private System.Windows.Forms.Label lbl_PRD_selling_price;
        private System.Windows.Forms.TextBox txtSellingPrice;
        private System.Windows.Forms.Label lbl_PRD_buying_price;
        private System.Windows.Forms.TextBox txtBuyingPrice;
        private System.Windows.Forms.Label lbl_PRD_Title;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lbl_PRD_ID;
        private System.Windows.Forms.TextBox txtPrdID;
    }
}