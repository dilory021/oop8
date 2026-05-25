namespace ProductAccounting
{
    public abstract class BaseEntity : IStorable
    {
        public string Name { get; set; }

        public abstract bool ContainsKeyword(string keyword);
    }
}