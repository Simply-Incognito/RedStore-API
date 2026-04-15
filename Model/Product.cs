namespace RedStore.Model
{
    public class Product
    {
        public int Id { get; set; } = default;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; } = decimal.Zero;
        public string Category { get; set; } = string.Empty;
    }
}
