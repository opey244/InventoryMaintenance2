namespace InventoryMaintenance
{
    public partial class frmNewItem : Form
    {
        // Opey Obute
        public frmNewItem()
        {
            InitializeComponent();
        }

        private InvItem? invItem = null;

        // Opey Obute
        public InvItem? GetNewItem()
        {
            LoadComboBox();
            this.ShowDialog();
            return invItem;
        }

        // Opey Obute
        private void LoadComboBox()
        {
            cboSizeOrManufacturer.Items.Clear();
            if (rdoPlant.Checked)
            {
                cboSizeOrManufacturer.Items.Add("1-gallon");
                cboSizeOrManufacturer.Items.Add("5-gallon");
                cboSizeOrManufacturer.Items.Add("15-gallon");
                cboSizeOrManufacturer.Items.Add("24-inch box");
                cboSizeOrManufacturer.Items.Add("36-inch box");
            }
            else
            {
                cboSizeOrManufacturer.Items.Add("Bayer");
                cboSizeOrManufacturer.Items.Add("Jobe's");
                cboSizeOrManufacturer.Items.Add("Ortho");
                cboSizeOrManufacturer.Items.Add("Roundup");
                cboSizeOrManufacturer.Items.Add("Scotts");
            }
            cboSizeOrManufacturer.SelectedIndex = 0;
        }

        // Opey Obute
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (IsValidData())
            {
                int itemNo = int.Parse(txtItemNo.Text);
                string description = txtDescription.Text.Trim();
                decimal price = decimal.Parse(txtPrice.Text);
                string selection = cboSizeOrManufacturer.Text;
                invItem = rdoPlant.Checked
                    ? new Plant(itemNo, description, price, selection)
                    : new Supply(itemNo, description, price, selection);
                this.Close();
            }
        }

        // Opey Obute
        private bool IsValidData()
        {
            return Validator.IsPresent(txtItemNo) &&
                   Validator.IsInt32(txtItemNo) &&
                   Validator.IsPresent(txtDescription) &&
                   Validator.IsPresent(txtPrice) &&
                   Validator.IsDecimal(txtPrice);
        }

        // Opey Obute
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        // Opey Obute
        private void rdoPlant_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoPlant.Checked)
            {
                lblSizeOrManufacturer.Text = "Size:";
            }
            else
            {
                lblSizeOrManufacturer.Text = "Manufacturer:";
            }
            LoadComboBox();
        }
    }
}
