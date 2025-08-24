namespace PharmacyInventorySystem
{
    partial class MedicineForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxCategory;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.TextBox textBoxQuantity;
        private System.Windows.Forms.TextBox textBoxMedicineID;
        private System.Windows.Forms.TextBox textBoxQuantitySold;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button btnAddMedicine;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnRecordSale;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.DataGridView dataGridView1;
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxCategory = new System.Windows.Forms.TextBox();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.textBoxQuantity = new System.Windows.Forms.TextBox();
            this.textBoxMedicineID = new System.Windows.Forms.TextBox();
            this.textBoxQuantitySold = new System.Windows.Forms.TextBox();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.btnAddMedicine = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            this.btnRecordSale = new System.Windows.Forms.Button();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.Text = "Name:";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(120, 20);
            this.textBoxName.Size = new System.Drawing.Size(150, 22);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.Text = "Category:";
            // 
            // textBoxCategory
            // 
            this.textBoxCategory.Location = new System.Drawing.Point(120, 50);
            this.textBoxCategory.Size = new System.Drawing.Size(150, 22);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.Text = "Price:";
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(120, 80);
            this.textBoxPrice.Size = new System.Drawing.Size(150, 22);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 110);
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.Text = "Quantity:";
            // 
            // textBoxQuantity
            // 
            this.textBoxQuantity.Location = new System.Drawing.Point(120, 110);
            this.textBoxQuantity.Size = new System.Drawing.Size(150, 22);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(20, 140);
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.Text = "Medicine ID:";
            // 
            // textBoxMedicineID
            // 
            this.textBoxMedicineID.Location = new System.Drawing.Point(120, 140);
            this.textBoxMedicineID.Size = new System.Drawing.Size(150, 22);
            // 
            // textBoxQuantitySold
            // 
            this.textBoxQuantitySold.Location = new System.Drawing.Point(120, 170);
            this.textBoxQuantitySold.Size = new System.Drawing.Size(150, 22);
            this.textBoxQuantitySold.PlaceholderText = "Quantity Sold";
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(300, 20);
            this.textBoxSearch.Size = new System.Drawing.Size(150, 22);
            this.textBoxSearch.PlaceholderText = "Search...";
            // 
            // btnAddMedicine
            // 
            this.btnAddMedicine.Location = new System.Drawing.Point(20, 210);
            this.btnAddMedicine.Size = new System.Drawing.Size(120, 35);
            this.btnAddMedicine.Text = "Add Medicine";
            this.btnAddMedicine.Click += new System.EventHandler(this.btnAddMedicine_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(300, 50);
            this.btnSearch.Size = new System.Drawing.Size(120, 35);
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnUpdateStock
            // 
            this.btnUpdateStock.Location = new System.Drawing.Point(150, 210);
            this.btnUpdateStock.Size = new System.Drawing.Size(120, 35);
            this.btnUpdateStock.Text = "Update Stock";
            this.btnUpdateStock.Click += new System.EventHandler(this.btnUpdateStock_Click);
            // 
            // btnRecordSale
            // 
            this.btnRecordSale.Location = new System.Drawing.Point(280, 210);
            this.btnRecordSale.Size = new System.Drawing.Size(120, 35);
            this.btnRecordSale.Text = "Record Sale";
            this.btnRecordSale.Click += new System.EventHandler(this.btnRecordSale_Click);
            // 
            // btnViewAll
            // 
            this.btnViewAll.Location = new System.Drawing.Point(410, 210);
            this.btnViewAll.Size = new System.Drawing.Size(120, 35);
            this.btnViewAll.Text = "View All";
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(20, 260);
            this.dataGridView1.Size = new System.Drawing.Size(640, 200);
            // 
            // MedicineForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 481);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxCategory);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxPrice);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxQuantity);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxMedicineID);
            this.Controls.Add(this.textBoxQuantitySold);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.btnAddMedicine);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.btnRecordSale);
            this.Controls.Add(this.btnViewAll);
            this.Controls.Add(this.dataGridView1);
            this.Name = "MedicineForm";
            this.Text = "Medicine Management";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
