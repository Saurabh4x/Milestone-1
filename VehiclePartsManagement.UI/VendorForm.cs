using VehiclePartsManagement.Business.Services;
using VehiclePartsManagement.Data.Entities;

namespace VehiclePartsManagement.UI;

public partial class VendorForm : Form
{
    private readonly VendorService _vendorService = new();
    private int _selectedVendorId;

    public VendorForm()
    {
        InitializeComponent();
        LoadVendors();
    }

    private void LoadVendors()
    {
        try
        {
            dgvVendors.DataSource = _vendorService.GetVendors();
            dgvVendors.ClearSelection();
            _selectedVendorId = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load vendors.\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _vendorService.AddVendor(txtName.Text, txtPhone.Text, txtAddress.Text);
            MessageBox.Show("Vendor added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadVendors();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation/Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (_selectedVendorId == 0)
        {
            MessageBox.Show("Select a vendor from the list to edit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _vendorService.UpdateVendor(_selectedVendorId, txtName.Text, txtPhone.Text, txtAddress.Text);
            MessageBox.Show("Vendor updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadVendors();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation/Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedVendorId == 0)
        {
            MessageBox.Show("Select a vendor from the list to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show("Are you sure you want to delete this vendor?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _vendorService.DeleteVendor(_selectedVendorId);
            MessageBox.Show("Vendor deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadVendors();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Delete failed.\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvVendors_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvVendors.CurrentRow?.DataBoundItem is not Vendor vendor)
        {
            return;
        }

        _selectedVendorId = vendor.VendorID;
        txtName.Text = vendor.Name;
        txtPhone.Text = vendor.Phone;
        txtAddress.Text = vendor.Address;
    }

    private void ClearInputs()
    {
        _selectedVendorId = 0;
        txtName.Clear();
        txtPhone.Clear();
        txtAddress.Clear();
        txtName.Focus();
    }
}
