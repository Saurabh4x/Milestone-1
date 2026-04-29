using VehiclePartsManagement.Business.Services;

namespace VehiclePartsManagement.UI;

public partial class CustomerForm : Form
{
    private readonly CustomerService _customerService = new();

    public CustomerForm()
    {
        InitializeComponent();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        try
        {
            _customerService.RegisterCustomer(txtName.Text, txtPhone.Text, txtEmail.Text);
            MessageBox.Show("Customer registered successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation/Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearForm()
    {
        txtName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtName.Focus();
    }
}
