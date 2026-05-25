namespace ProductAccounting
{
    public class Product : BaseEntity
    {
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }

        public override bool ContainsKeyword(string keyword)
        {
            return Name.ToLower().Contains(keyword.ToLower()) || 
                   Description.ToLower().Contains(keyword.ToLower()) ||
                   Price.ToString().Contains(keyword);
        }
    }
}