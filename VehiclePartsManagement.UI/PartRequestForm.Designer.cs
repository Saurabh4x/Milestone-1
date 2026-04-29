namespace VehiclePartsManagement.UI;

partial class PartRequestForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblCustomerName = null!;
    private Label lblPartName = null!;
    private Label lblDescription = null!;
    private TextBox txtCustomerName = null!;
    private TextBox txtPartName = null!;
    private TextBox txtDescription = null!;
    private Button btnSubmit = null!;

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
        lblCustomerName = new Label();
        lblPartName = new Label();
        lblDescription = new Label();
        txtCustomerName = new TextBox();
        txtPartName = new TextBox();
        txtDescription = new TextBox();
        btnSubmit = new Button();
        SuspendLayout();
        // 
        // lblCustomerName
        // 
        lblCustomerName.AutoSize = true;
        lblCustomerName.Location = new Point(25, 27);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Size = new Size(93, 15);
        lblCustomerName.TabIndex = 0;
        lblCustomerName.Text = "Customer Name:";
        // 
        // lblPartName
        // 
        lblPartName.AutoSize = true;
        lblPartName.Location = new Point(25, 63);
        lblPartName.Name = "lblPartName";
        lblPartName.Size = new Size(63, 15);
        lblPartName.TabIndex = 1;
        lblPartName.Text = "Part Name:";
        // 
        // lblDescription
        // 
        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(25, 99);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(70, 15);
        lblDescription.TabIndex = 2;
        lblDescription.Text = "Description:";
        // 
        // txtCustomerName
        // 
        txtCustomerName.Location = new Point(124, 24);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.Size = new Size(245, 23);
        txtCustomerName.TabIndex = 3;
        // 
        // txtPartName
        // 
        txtPartName.Location = new Point(124, 60);
        txtPartName.Name = "txtPartName";
        txtPartName.Size = new Size(245, 23);
        txtPartName.TabIndex = 4;
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(124, 96);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(245, 87);
        txtDescription.TabIndex = 5;
        // 
        // btnSubmit
        // 
        btnSubmit.Location = new Point(124, 197);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(104, 31);
        btnSubmit.TabIndex = 6;
        btnSubmit.Text = "Submit Request";
        btnSubmit.UseVisualStyleBackColor = true;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // PartRequestForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(404, 246);
        Controls.Add(btnSubmit);
        Controls.Add(txtDescription);
        Controls.Add(txtPartName);
        Controls.Add(txtCustomerName);
        Controls.Add(lblDescription);
        Controls.Add(lblPartName);
        Controls.Add(lblCustomerName);
        Name = "PartRequestForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Part Request Form";
        ResumeLayout(false);
        PerformLayout();
    }
}
