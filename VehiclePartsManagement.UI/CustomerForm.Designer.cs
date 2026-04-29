namespace VehiclePartsManagement.UI;

partial class CustomerForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblName = null!;
    private Label lblPhone = null!;
    private Label lblEmail = null!;
    private TextBox txtName = null!;
    private TextBox txtPhone = null!;
    private TextBox txtEmail = null!;
    private Button btnRegister = null!;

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
        lblEmail = new Label();
        txtName = new TextBox();
        txtPhone = new TextBox();
        txtEmail = new TextBox();
        btnRegister = new Button();
        SuspendLayout();
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(29, 29);
        lblName.Name = "lblName";
        lblName.Size = new Size(42, 15);
        lblName.TabIndex = 0;
        lblName.Text = "Name:";
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(29, 65);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(44, 15);
        lblPhone.TabIndex = 1;
        lblPhone.Text = "Phone:";
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(29, 101);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(39, 15);
        lblEmail.TabIndex = 2;
        lblEmail.Text = "Email:";
        // 
        // txtName
        // 
        txtName.Location = new Point(85, 26);
        txtName.Name = "txtName";
        txtName.Size = new Size(233, 23);
        txtName.TabIndex = 3;
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(85, 62);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(233, 23);
        txtPhone.TabIndex = 4;
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(85, 98);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(233, 23);
        txtEmail.TabIndex = 5;
        // 
        // btnRegister
        // 
        btnRegister.Location = new Point(85, 139);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(104, 32);
        btnRegister.TabIndex = 6;
        btnRegister.Text = "Register";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;
        // 
        // CustomerForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(354, 197);
        Controls.Add(btnRegister);
        Controls.Add(txtEmail);
        Controls.Add(txtPhone);
        Controls.Add(txtName);
        Controls.Add(lblEmail);
        Controls.Add(lblPhone);
        Controls.Add(lblName);
        Name = "CustomerForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Customer Registration";
        ResumeLayout(false);
        PerformLayout();
    }
}
