namespace ProductAccounting
{
    public class Supplier : BaseEntity
    {
        public string Phone { get; set; }

        public override bool ContainsKeyword(string keyword)
        {
            return Name.ToLower().Contains(keyword.ToLower()) || 
                   Phone.Contains(keyword);
        }
    }
}