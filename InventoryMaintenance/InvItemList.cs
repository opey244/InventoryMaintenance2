namespace InventoryMaintenance
{
    public class InvItemList
    {
        private List<InvItem> invItems;

        // Opey Obute
        public delegate void ChangeHandler(InvItemList invItems);
        public event ChangeHandler? Changed;

        // Opey Obute
        public InvItemList()
        {
            invItems = new List<InvItem>();
        }

        public int Count => invItems.Count;

        public InvItem this[int i]
        {
            get
            {
                if (i < 0)
                {
                    throw new ArgumentOutOfRangeException(i.ToString());
                }
                else if (i >= invItems.Count)
                {
                    throw new ArgumentOutOfRangeException(i.ToString());
                }
                return invItems[i];
            }
            set
            {
                invItems[i] = value;
                Changed?.Invoke(this);
            }
        }


        // Opey Obute
        public void Add(InvItem invItem)
        {
            invItems.Add(invItem);
            Changed?.Invoke(this);
        }

        // Opey Obute
        public void Add(int itemNo, string description, decimal price)
        {
            InvItem i = new InvItem(itemNo, description, price);
            invItems.Add(i);
            Changed?.Invoke(this);
        }

        // Opey Obute
        public void Remove(InvItem invItem)
        {
            invItems.Remove(invItem);
            Changed?.Invoke(this);
        }

        // Opey Obute
        public static InvItemList operator +(InvItemList il, InvItem i)
        {
            il.Add(i);
            return il;
        }

        // Opey Obute
        public static InvItemList operator -(InvItemList il, InvItem i)
        {
            il.Remove(i);
            return il;
        }

        // Opey Obute
        public void Fill() => invItems = InvItemDB.GetItems();

        // Opey Obute
        public void Save() => InvItemDB.SaveItems(invItems);
    }
}
