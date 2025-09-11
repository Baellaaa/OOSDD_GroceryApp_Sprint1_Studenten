namespace Grocery.Core.Models
{
    public class GroceryListItem : Model
    {
        public int GroceryListId { get; set; } //Property
        //    get {return GroceryListId; } // Getter
        //    set
        //    {GroceryListId = value; } // Setter
        //}
        //    //To do: change it to a property
        public int ProductId { get; set; }     //Property
        public int Amount { get; set; }
        public GroceryListItem(int id, int groceryListId, int productId, int amount) : base(id, "")
        {
            Id = id;
            GroceryListId = groceryListId;
            ProductId = productId;
            Amount = amount;
            //Name = $"Item {id}"; Handig voor later?
        }

        public Product Product { get; set; } = new(0, "None", 0);
    }
}
