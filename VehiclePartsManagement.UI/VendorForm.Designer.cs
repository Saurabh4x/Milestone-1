namespace VehiclePartsManagement.UI;

partial class VendorForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblName = null!;
    private Label lblPhone = null!;
    private Label lblAddress = null!;
    private TextBox txtName = null!;
    private TextBox txtPhone = null!;
    private TextBox txtAddress = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private DataGridView dgvVendors = null!;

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
        lblName = new Label();
        lblPhone = new Label();
        lblAddress = new Label();
        txtName = new TextBox();
        txtPhone = new TextBox();
        txtAddress = new TextBox();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        dgvVendors = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvVendors).BeginInit();
        SuspendLayout();
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(23, 26);
        lblName.Name = "lblName";
        lblName.Size = new Size(42, 15);
        lblName.TabIndex = 0;
        lblName.Text = "Name:";
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(23, 61);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(44, 15);
        lblPhone.TabIndex = 1;
        lblPhone.Text = "Phone:";
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(23, 96);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(52, 15);
        lblAddress.TabIndex = 2;
        lblAddress.Text = "Address:";
        // 
        // txtName
        // 
        txtName.Location = new Point(84, 23);
        txtName.Name = "txtName";
        txtName.Size = new Size(226, 23);
        txtName.TabIndex = 3;
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(84, 58);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(226, 23);
        txtPhone.TabIndex = 4;
        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(84, 93);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(226, 23);
        txtAddress.TabIndex = 5;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(342, 22);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(87, 27);
        btnAdd.TabIndex = 6;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(342, 56);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(87, 27);
        btnEdit.TabIndex = 7;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(342, 90);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(87, 27);
        btnDelete.TabIndex = 8;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // dgvVendors
        // 
        dgvVendors.AllowUserToAddRows = false;
        dgvVendors.AllowUserToDeleteRows = false;
        dgvVendors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvVendors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvVendors.Location = new Point(23, 138);
        dgvVendors.MultiSelect = false;
        dgvVendors.Name = "dgvVendors";
        dgvVendors.ReadOnly = true;
        dgvVendors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvVendors.Size = new Size(524, 237);
        dgvVendors.TabIndex = 9;
        dgvVendors.SelectionChanged += dgvVendors_SelectionChanged;
        // 
        // VendorForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(571, 392);
        Controls.Add(dgvVendors);
        Controls.Add(btnDelete);
        Controls.Add(btnEdit);
        Controls.Add(btnAdd);
        Controls.Add(txtAddress);
        Controls.Add(txtPhone);
        Controls.Add(txtName);
        Controls.Add(lblAddress);
        Controls.Add(lblPhone);
        Controls.Add(lblName);
        Name = "VendorForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vendor Management";
        ((System.ComponentModel.ISupportInitialize)dgvVendors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
