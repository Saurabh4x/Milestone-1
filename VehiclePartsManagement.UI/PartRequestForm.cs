using VehiclePartsManagement.Business.Services;

namespace VehiclePartsManagement.UI;

public partial class PartRequestForm : Form
{
    private readonly PartRequestService _partRequestService = new();

    public PartRequestForm()
    {
        InitializeComponent();
    }

    private void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            _partRequestService.SubmitRequest(txtCustomerName.Text, txtPartName.Text, txtDescription.Text);
            MessageBox.Show("Part request submitted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation/Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearForm()
    {
        txtCustomerName.Clear();
        txtPartName.Clear();
        txtDescription.Clear();
        txtCustomerName.Focus();
    }
}
