namespace CompanyManagementSystem
{
    partial class CustomerForm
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
            this.lbl_PRD_Menufacturer = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lbl_PRD_expiry = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lbl_PRD_selling_price = new System.Windows.Forms.Label();
            this.txtCNIC = new System.Windows.Forms.TextBox();
            this.lbl_PRD_buying_price = new System.Windows.Forms.Label();
            this.txtCell = new System.Windows.Forms.TextBox();
            this.lbl_PRD_Title = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl_PRD_ID = new System.Windows.Forms.Label();
            this.txtCustID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(96, 305);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(953, 267);
            this.dataGridView1.TabIndex = 66;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(974, 203);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 65;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnView_All
            // 
            this.btnView_All.Location = new System.Drawing.Point(872, 203);
            this.btnView_All.Name = "btnView_All";
            this.btnView_All.Size = new System.Drawing.Size(75, 23);
            this.btnView_All.TabIndex = 64;
            this.btnView_All.Text = "View All";
            this.btnView_All.UseVisualStyleBackColor = true;
            this.btnView_All.Click += new System.EventHandler(this.btnView_All_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(974, 142);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 63;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(872, 142);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 62;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(974, 92);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 61;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnInsert
            // 
            this.btnInsert.Location = new System.Drawing.Point(872, 91);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(75, 23);
            this.btnInsert.TabIndex = 60;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // lbl_PRD_Menufacturer
            // 
            this.lbl_PRD_Menufacturer.AutoSize = true;
            this.lbl_PRD_Menufacturer.Location = new System.Drawing.Point(473, 148);
            this.lbl_PRD_Menufacturer.Name = "lbl_PRD_Menufacturer";
            this.lbl_PRD_Menufacturer.Size = new System.Drawing.Size(79, 16);
            this.lbl_PRD_Menufacturer.TabIndex = 57;
            this.lbl_PRD_Menufacturer.Text = "CUST_Adrs";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(606, 148);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(207, 22);
            this.txtAddress.TabIndex = 56;
            // 
            // lbl_PRD_expiry
            // 
            this.lbl_PRD_expiry.AutoSize = true;
            this.lbl_PRD_expiry.Location = new System.Drawing.Point(473, 93);
            this.lbl_PRD_expiry.Name = "lbl_PRD_expiry";
            this.lbl_PRD_expiry.Size = new System.Drawing.Size(105, 16);
            this.lbl_PRD_expiry.TabIndex = 55;
            this.lbl_PRD_expiry.Text = "CUST_Email_ID";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(606, 93);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(207, 22);
            this.txtEmail.TabIndex = 54;
            // 
            // lbl_PRD_selling_price
            // 
            this.lbl_PRD_selling_price.AutoSize = true;
            this.lbl_PRD_selling_price.Location = new System.Drawing.Point(93, 258);
            this.lbl_PRD_selling_price.Name = "lbl_PRD_selling_price";
            this.lbl_PRD_selling_price.Size = new System.Drawing.Size(82, 16);
            this.lbl_PRD_selling_price.TabIndex = 53;
            this.lbl_PRD_selling_price.Text = "CUST_CNIC";
            // 
            // txtCNIC
            // 
            this.txtCNIC.Location = new System.Drawing.Point(228, 252);
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(207, 22);
            this.txtCNIC.TabIndex = 52;
            // 
            // lbl_PRD_buying_price
            // 
            this.lbl_PRD_buying_price.AutoSize = true;
            this.lbl_PRD_buying_price.Location = new System.Drawing.Point(93, 201);
            this.lbl_PRD_buying_price.Name = "lbl_PRD_buying_price";
            this.lbl_PRD_buying_price.Size = new System.Drawing.Size(109, 16);
            this.lbl_PRD_buying_price.TabIndex = 51;
            this.lbl_PRD_buying_price.Text = "CUST_Cell_Num";
            // 
            // txtCell
            // 
            this.txtCell.Location = new System.Drawing.Point(228, 203);
            this.txtCell.Name = "txtCell";
            this.txtCell.Size = new System.Drawing.Size(207, 22);
            this.txtCell.TabIndex = 50;
            // 
            // lbl_PRD_Title
            // 
            this.lbl_PRD_Title.AutoSize = true;
            this.lbl_PRD_Title.Location = new System.Drawing.Point(93, 143);
            this.lbl_PRD_Title.Name = "lbl_PRD_Title";
            this.lbl_PRD_Title.Size = new System.Drawing.Size(88, 16);
            this.lbl_PRD_Title.TabIndex = 49;
            this.lbl_PRD_Title.Text = "CUST_Name";
            this.lbl_PRD_Title.Click += new System.EventHandler(this.lbl_PRD_Title_Click);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(228, 143);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(207, 22);
            this.txtName.TabIndex = 48;
            // 
            // lbl_PRD_ID
            // 
            this.lbl_PRD_ID.AutoSize = true;
            this.lbl_PRD_ID.Location = new System.Drawing.Point(93, 87);
            this.lbl_PRD_ID.Name = "lbl_PRD_ID";
            this.lbl_PRD_ID.Size = new System.Drawing.Size(64, 16);
            this.lbl_PRD_ID.TabIndex = 47;
            this.lbl_PRD_ID.Text = "CUST_ID";
            this.lbl_PRD_ID.Click += new System.EventHandler(this.lbl_PRD_ID_Click);
            // 
            // txtCustID
            // 
            this.txtCustID.Location = new System.Drawing.Point(228, 87);
            this.txtCustID.Name = "txtCustID";
            this.txtCustID.Size = new System.Drawing.Size(207, 22);
            this.txtCustID.TabIndex = 46;
            // 
            // CutomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1142, 658);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnView_All);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.lbl_PRD_Menufacturer);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lbl_PRD_expiry);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lbl_PRD_selling_price);
            this.Controls.Add(this.txtCNIC);
            this.Controls.Add(this.lbl_PRD_buying_price);
            this.Controls.Add(this.txtCell);
            this.Controls.Add(this.lbl_PRD_Title);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lbl_PRD_ID);
            this.Controls.Add(this.txtCustID);
            this.Name = "CutomerForm";
            this.Text = "CutomerForm";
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
        private System.Windows.Forms.Label lbl_PRD_Menufacturer;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lbl_PRD_expiry;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lbl_PRD_selling_price;
        private System.Windows.Forms.TextBox txtCNIC;
        private System.Windows.Forms.Label lbl_PRD_buying_price;
        private System.Windows.Forms.TextBox txtCell;
        private System.Windows.Forms.Label lbl_PRD_Title;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl_PRD_ID;
        private System.Windows.Forms.TextBox txtCustID;
    }
}