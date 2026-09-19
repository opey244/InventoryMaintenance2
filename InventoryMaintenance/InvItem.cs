namespace InventoryMaintenance
{
    public class InvItem
    {
        // Opey Obute
        public InvItem() { } 

        // Opey Obute
        public InvItem(int itemNo, string description, decimal price)
        {
            ItemNo = itemNo;
            Description = description;
            Price = price;
        }

        public int ItemNo { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // Opey Obute
        public virtual string GetDisplayText() => $"{ItemNo}    {Description} ({Price:c})";
    }
}
