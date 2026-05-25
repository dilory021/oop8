namespace ProductAccounting
{
    public class Category : BaseEntity
    {
        public override bool ContainsKeyword(string keyword)
        {
            return Name.ToLower().Contains(keyword.ToLower());
        }
    }
}