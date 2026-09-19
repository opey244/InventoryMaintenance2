namespace InventoryMaintenance
{
    public class Supply : InvItem
    {
        public string Manufacturer { get; set; } = string.Empty;

        // Opey Obute
        public Supply() { }

        // Opey Obute
        public Supply(int itemNo, string description, decimal price, string manufacturer)
            : base(itemNo, description, price)
        {
            Manufacturer = manufacturer;
        }

        // Opey Obute
        public override string GetDisplayText() =>
            $"{ItemNo}    {Manufacturer} {Description} ({Price:c})";
    }
}
