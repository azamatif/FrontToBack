namespace BackEndProject.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public string ImagePath { get; set; } = "image/products/product-1.jpg";
        public string ShortDescription { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsFeatured { get; set; } = false;
    }
}