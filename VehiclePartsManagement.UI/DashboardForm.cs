namespace VehiclePartsManagement.UI;

public partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();
    }

    private void btnVendors_Click(object sender, EventArgs e)
    {
        using var vendorForm = new VendorForm();
        vendorForm.ShowDialog();
    }

    private void btnCustomers_Click(object sender, EventArgs e)
    {
        using var customerForm = new CustomerForm();
        customerForm.ShowDialog();
    }

    private void btnPartRequests_Click(object sender, EventArgs e)
    {
        using var partRequestForm = new PartRequestForm();
        partRequestForm.ShowDialog();
    }
}
