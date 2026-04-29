namespace VehiclePartsManagement.UI;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null!;
    private Button btnVendors = null!;
    private Button btnCustomers = null!;
    private Button btnPartRequests = null!;
    private Label lblTitle = null!;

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
        btnVendors = new Button();
        btnCustomers = new Button();
        btnPartRequests = new Button();
        lblTitle = new Label();
        SuspendLayout();
        // 
        // btnVendors
        // 
        btnVendors.Location = new Point(71, 95);
        btnVendors.Name = "btnVendors";
        btnVendors.Size = new Size(222, 40);
        btnVendors.TabIndex = 0;
        btnVendors.Text = "Vendor Management (F5)";
        btnVendors.UseVisualStyleBackColor = true;
        btnVendors.Click += btnVendors_Click;
        // 
        // btnCustomers
        // 
        btnCustomers.Location = new Point(71, 153);
        btnCustomers.Name = "btnCustomers";
        btnCustomers.Size = new Size(222, 40);
        btnCustomers.TabIndex = 1;
        btnCustomers.Text = "Customer Registration (F6)";
        btnCustomers.UseVisualStyleBackColor = true;
        btnCustomers.Click += btnCustomers_Click;
        // 
        // btnPartRequests
        // 
        btnPartRequests.Location = new Point(71, 211);
        btnPartRequests.Name = "btnPartRequests";
        btnPartRequests.Size = new Size(222, 40);
        btnPartRequests.TabIndex = 2;
        btnPartRequests.Text = "Part Request Form (F12)";
        btnPartRequests.UseVisualStyleBackColor = true;
        btnPartRequests.Click += btnPartRequests_Click;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(34, 35);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(302, 21);
        lblTitle.TabIndex = 3;
        lblTitle.Text = "Vehicle Parts Management Dashboard";
        // 
        // DashboardForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(373, 294);
        Controls.Add(lblTitle);
        Controls.Add(btnPartRequests);
        Controls.Add(btnCustomers);
        Controls.Add(btnVendors);
        Name = "DashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Main Dashboard";
        ResumeLayout(false);
        PerformLayout();
    }
}
