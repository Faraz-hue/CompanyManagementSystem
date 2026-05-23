namespace CompanyManagementSystem
{
    partial class EmployeeForm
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
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.lbl_EMP_ID = new System.Windows.Forms.Label();
            this.lbl_EMP_First_Name = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lbl_EMP_Last_Name = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lbl_EMP_Cell = new System.Windows.Forms.Label();
            this.txtCell = new System.Windows.Forms.TextBox();
            this.lbl_EMP_Dept = new System.Windows.Forms.Label();
            this.txtDept = new System.Windows.Forms.TextBox();
            this.lbl_EMP_Designation = new System.Windows.Forms.Label();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.lbl_EMP_DoJ = new System.Windows.Forms.Label();
            this.txtDoJ = new System.Windows.Forms.TextBox();
            this.lbl_EMP_Adrs = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnView_All = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtEmpID
            // 
            this.txtEmpID.Location = new System.Drawing.Point(216, 71);
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(207, 22);
            this.txtEmpID.TabIndex = 0;
            // 
            // lbl_EMP_ID
            // 
            this.lbl_EMP_ID.AutoSize = true;
            this.lbl_EMP_ID.Location = new System.Drawing.Point(81, 71);
            this.lbl_EMP_ID.Name = "lbl_EMP_ID";
            this.lbl_EMP_ID.Size = new System.Drawing.Size(56, 16);
            this.lbl_EMP_ID.TabIndex = 1;
            this.lbl_EMP_ID.Text = "EMP_ID";
            this.lbl_EMP_ID.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbl_EMP_First_Name
            // 
            this.lbl_EMP_First_Name.AutoSize = true;
            this.lbl_EMP_First_Name.Location = new System.Drawing.Point(81, 127);
            this.lbl_EMP_First_Name.Name = "lbl_EMP_First_Name";
            this.lbl_EMP_First_Name.Size = new System.Drawing.Size(112, 16);
            this.lbl_EMP_First_Name.TabIndex = 3;
            this.lbl_EMP_First_Name.Text = "EMP_First_Name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(216, 127);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(207, 22);
            this.txtFirstName.TabIndex = 2;
            // 
            // lbl_EMP_Last_Name
            // 
            this.lbl_EMP_Last_Name.AutoSize = true;
            this.lbl_EMP_Last_Name.Location = new System.Drawing.Point(81, 185);
            this.lbl_EMP_Last_Name.Name = "lbl_EMP_Last_Name";
            this.lbl_EMP_Last_Name.Size = new System.Drawing.Size(112, 16);
            this.lbl_EMP_Last_Name.TabIndex = 5;
            this.lbl_EMP_Last_Name.Text = "EMP_Last_Name";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(216, 187);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(207, 22);
            this.txtLastName.TabIndex = 4;
            // 
            // lbl_EMP_Cell
            // 
            this.lbl_EMP_Cell.AutoSize = true;
            this.lbl_EMP_Cell.Location = new System.Drawing.Point(81, 242);
            this.lbl_EMP_Cell.Name = "lbl_EMP_Cell";
            this.lbl_EMP_Cell.Size = new System.Drawing.Size(66, 16);
            this.lbl_EMP_Cell.TabIndex = 7;
            this.lbl_EMP_Cell.Text = "EMP_Cell";
            // 
            // txtCell
            // 
            this.txtCell.Location = new System.Drawing.Point(216, 236);
            this.txtCell.Name = "txtCell";
            this.txtCell.Size = new System.Drawing.Size(207, 22);
            this.txtCell.TabIndex = 6;
            // 
            // lbl_EMP_Dept
            // 
            this.lbl_EMP_Dept.AutoSize = true;
            this.lbl_EMP_Dept.Location = new System.Drawing.Point(461, 77);
            this.lbl_EMP_Dept.Name = "lbl_EMP_Dept";
            this.lbl_EMP_Dept.Size = new System.Drawing.Size(72, 16);
            this.lbl_EMP_Dept.TabIndex = 9;
            this.lbl_EMP_Dept.Text = "EMP_Dept";
            // 
            // txtDept
            // 
            this.txtDept.Location = new System.Drawing.Point(594, 77);
            this.txtDept.Name = "txtDept";
            this.txtDept.Size = new System.Drawing.Size(207, 22);
            this.txtDept.TabIndex = 8;
            // 
            // lbl_EMP_Designation
            // 
            this.lbl_EMP_Designation.AutoSize = true;
            this.lbl_EMP_Designation.Location = new System.Drawing.Point(461, 132);
            this.lbl_EMP_Designation.Name = "lbl_EMP_Designation";
            this.lbl_EMP_Designation.Size = new System.Drawing.Size(115, 16);
            this.lbl_EMP_Designation.TabIndex = 11;
            this.lbl_EMP_Designation.Text = "EMP_Designation";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(594, 132);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(207, 22);
            this.txtDesignation.TabIndex = 10;
            // 
            // lbl_EMP_DoJ
            // 
            this.lbl_EMP_DoJ.AutoSize = true;
            this.lbl_EMP_DoJ.Location = new System.Drawing.Point(461, 190);
            this.lbl_EMP_DoJ.Name = "lbl_EMP_DoJ";
            this.lbl_EMP_DoJ.Size = new System.Drawing.Size(68, 16);
            this.lbl_EMP_DoJ.TabIndex = 13;
            this.lbl_EMP_DoJ.Text = "EMP_DoJ";
            // 
            // txtDoJ
            // 
            this.txtDoJ.Location = new System.Drawing.Point(594, 185);
            this.txtDoJ.Name = "txtDoJ";
            this.txtDoJ.Size = new System.Drawing.Size(207, 22);
            this.txtDoJ.TabIndex = 12;
            // 
            // lbl_EMP_Adrs
            // 
            this.lbl_EMP_Adrs.AutoSize = true;
            this.lbl_EMP_Adrs.Location = new System.Drawing.Point(461, 249);
            this.lbl_EMP_Adrs.Name = "lbl_EMP_Adrs";
            this.lbl_EMP_Adrs.Size = new System.Drawing.Size(71, 16);
            this.lbl_EMP_Adrs.TabIndex = 15;
            this.lbl_EMP_Adrs.Text = "EMP_Adrs";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(594, 243);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(207, 22);
            this.txtAddress.TabIndex = 14;
            // 
            // btnInsert
            // 
            this.btnInsert.Location = new System.Drawing.Point(860, 75);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(75, 23);
            this.btnInsert.TabIndex = 16;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(962, 76);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 17;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(860, 126);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(962, 126);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 19;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnView_All
            // 
            this.btnView_All.Location = new System.Drawing.Point(860, 187);
            this.btnView_All.Name = "btnView_All";
            this.btnView_All.Size = new System.Drawing.Size(75, 23);
            this.btnView_All.TabIndex = 20;
            this.btnView_All.Text = "View All";
            this.btnView_All.UseVisualStyleBackColor = true;
            this.btnView_All.Click += new System.EventHandler(this.btnView_All_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(962, 187);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(84, 289);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(953, 267);
            this.dataGridView1.TabIndex = 22;
            // 
            // EmployeeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 616);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnView_All);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.lbl_EMP_Adrs);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lbl_EMP_DoJ);
            this.Controls.Add(this.txtDoJ);
            this.Controls.Add(this.lbl_EMP_Designation);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.lbl_EMP_Dept);
            this.Controls.Add(this.txtDept);
            this.Controls.Add(this.lbl_EMP_Cell);
            this.Controls.Add(this.txtCell);
            this.Controls.Add(this.lbl_EMP_Last_Name);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lbl_EMP_First_Name);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lbl_EMP_ID);
            this.Controls.Add(this.txtEmpID);
            this.Name = "EmployeeForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtEmpID;
        private System.Windows.Forms.Label lbl_EMP_ID;
        private System.Windows.Forms.Label lbl_EMP_First_Name;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lbl_EMP_Last_Name;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lbl_EMP_Cell;
        private System.Windows.Forms.TextBox txtCell;
        private System.Windows.Forms.Label lbl_EMP_Dept;
        private System.Windows.Forms.TextBox txtDept;
        private System.Windows.Forms.Label lbl_EMP_Designation;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label lbl_EMP_DoJ;
        private System.Windows.Forms.TextBox txtDoJ;
        private System.Windows.Forms.Label lbl_EMP_Adrs;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnView_All;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

