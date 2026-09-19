namespace InventoryMaintenance
{
    // Plant inherits the common inventory properties from InvItem and overrides
    // GetDisplayText to include its own Size property.
    public class Plant : InvItem
    {
        public string Size { get; set; } = string.Empty;

        // Opey Obute
        public Plant() { }

        // Opey Obute
        public Plant(int itemNo, string description, decimal price, string size)
            : base(itemNo, description, price)
        {
            Size = size;
        }

        // Opey Obute
        public override string GetDisplayText() =>
            $"{ItemNo}    {Size} {Description} ({Price:c})";
    }
}
