namespace CafeMenu.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public string Badge { get; set; } = string.Empty;
    }

    public class MenuCategory
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public List<MenuItem> Items { get; set; } = new();
    }

    public class MenuViewModel
    {
        public List<MenuCategory> Categories { get; set; } = new();
        public string CafeName { get; set; } = "Noir Café";
        public string CafeSlogan { get; set; } = "Where Every Sip Tells a Story";
    }
}
