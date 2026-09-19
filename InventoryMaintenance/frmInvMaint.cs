namespace InventoryMaintenance
{
    public partial class frmInvMaint : Form
    {
        // Opey Obute
        public frmInvMaint()
        {
            InitializeComponent();
        }

        private InvItemList invItems = new InvItemList();

        // Opey Obute
        private void frmInvMaint_Load(object? sender, EventArgs e)
        {
            invItems.Changed += new InvItemList.ChangeHandler(HandleChange);
            invItems.Fill();
            FillItemListBox();
        }

        // Opey Obute
        private void FillItemListBox()
        {
            InvItem item;
            lstItems.Items.Clear();
            for (int i = 0; i < invItems.Count; i++)
            {
                item = invItems[i];
                lstItems.Items.Add(item.GetDisplayText());
            }
        }

        // Opey Obute
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using frmNewItem newItemForm = new frmNewItem();
            InvItem? invItem = newItemForm.GetNewItem();
            if (invItem != null)
            {
                invItems += invItem;
            }
        }

        // Opey Obute
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            int i = lstItems.SelectedIndex;
            if (i != -1)
            {
                InvItem invItem = invItems[i];
                string message = "Are you sure you want to delete "
                    + invItem.Description + "?";
                DialogResult button =
                    MessageBox.Show(message, "Confirm Delete",
                    MessageBoxButtons.YesNo);
                if (button == DialogResult.Yes)
                {
                    invItems -= invItem;
                }
            }
        }

        // Opey Obute
        private void HandleChange(InvItemList invItems)
        {
            invItems.Save();
            FillItemListBox();
        }

        // Opey Obute
        private void btnExit_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
