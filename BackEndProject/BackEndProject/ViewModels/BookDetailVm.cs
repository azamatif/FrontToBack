using System;
namespace BackEndProject.ViewModels
{
    public class BookDetailVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public string ImagePath { get; set; } = "";
        public string Description { get; set; } = "";
    }
}

