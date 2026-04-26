using Microsoft.AspNetCore.Mvc;
using CafeMenu.Models;

namespace CafeMenu.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new MenuViewModel
            {
                CafeName = "Noir Café",
                CafeSlogan = "Where Every Sip Tells a Story",
                Categories = new List<MenuCategory>
                {
                    new MenuCategory
                    {
                        Id = "hot",
                        Name = "Hot Drinks",
                        NameAr = "المشروبات الساخنة",
                        Icon = "🔥",
                        Items = new List<MenuItem>
                        {
                            new MenuItem { Id=1, Name="Espresso", NameAr="إسبريسو", Description="Rich double shot with golden crema", Price=18, ImageUrl="https://images.unsplash.com/photo-1510707577719-ae7c14805e3a?w=400&q=80", Category="hot", IsFeatured=true, Badge="Best Seller" },
                            new MenuItem { Id=2, Name="Cappuccino", NameAr="كابتشينو", Description="Espresso with steamed milk foam", Price=25, ImageUrl="https://images.unsplash.com/photo-1572442388796-11668a67e53d?w=400&q=80", Category="hot", IsFeatured=true },
                            new MenuItem { Id=3, Name="Flat White", NameAr="فلات وايت", Description="Velvety microfoam over double ristretto", Price=28, ImageUrl="https://images.unsplash.com/photo-1529892485617-25f63cd7b1e9?w=400&q=80", Category="hot" },
                            new MenuItem { Id=4, Name="Latte", NameAr="لاتيه", Description="Smooth espresso with steamed milk", Price=27, ImageUrl="https://images.unsplash.com/photo-1561882468-9110d70d2a78?w=400&q=80", Category="hot" },
                            new MenuItem { Id=5, Name="Turkish Coffee", NameAr="قهوة تركية", Description="Traditional cardamom-spiced brew", Price=20, ImageUrl="https://images.unsplash.com/photo-1578374173705-969cbe6f2d6b?w=400&q=80", Category="hot", Badge="Local Fav" },
                            new MenuItem { Id=6, Name="Americano", NameAr="أمريكانو", Description="Espresso diluted with hot water", Price=22, ImageUrl="https://images.unsplash.com/photo-1551030173-122aabc4489c?w=400&q=80", Category="hot" },
                            new MenuItem { Id=7, Name="Mocha", NameAr="موكا", Description="Espresso with chocolate and steamed milk", Price=30, ImageUrl="https://images.unsplash.com/photo-1578314675249-a6910f80cc4e?w=400&q=80", Category="hot", IsFeatured=true },
                            new MenuItem { Id=8, Name="Chai Latte", NameAr="شاي لاتيه", Description="Spiced tea with steamed milk", Price=24, ImageUrl="https://images.unsplash.com/photo-1545042746-ec9e2e13a6ac?w=400&q=80", Category="hot" },
                        }
                    },
                    new MenuCategory
                    {
                        Id = "cold",
                        Name = "Cold Drinks",
                        NameAr = "المشروبات الباردة",
                        Icon = "❄️",
                        Items = new List<MenuItem>
                        {
                            new MenuItem { Id=9,  Name="Cold Brew", NameAr="كولد برو", Description="12-hour steeped dark roast over ice", Price=32, ImageUrl="https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=400&q=80", Category="cold", IsFeatured=true, Badge="Signature" },
                            new MenuItem { Id=10, Name="Iced Latte", NameAr="آيس لاتيه", Description="Chilled espresso over creamy milk", Price=29, ImageUrl="https://images.unsplash.com/photo-1497935586351-b67a49e012bf?w=400&q=80", Category="cold" },
                            new MenuItem { Id=11, Name="Frappuccino", NameAr="فرابتشينو", Description="Blended ice coffee with whipped cream", Price=35, ImageUrl="https://images.unsplash.com/photo-1553361371-9b22f78e8b1d?w=400&q=80", Category="cold", IsFeatured=true },
                            new MenuItem { Id=12, Name="Matcha Latte", NameAr="ماتشا لاتيه", Description="Japanese green tea with oat milk", Price=33, ImageUrl="https://images.unsplash.com/photo-1536256263959-770b48d82b0a?w=400&q=80", Category="cold", Badge="Trending" },
                            new MenuItem { Id=13, Name="Iced Americano", NameAr="آيس أمريكانو", Description="Double espresso chilled over ice", Price=24, ImageUrl="https://images.unsplash.com/photo-1544145945-f90425340c7e?w=400&q=80", Category="cold" },
                            new MenuItem { Id=14, Name="Strawberry Smoothie", NameAr="سموذي فراولة", Description="Fresh berries blended with yogurt", Price=30, ImageUrl="https://images.unsplash.com/photo-1553530666-ba11a90b0868?w=400&q=80", Category="cold" },
                            new MenuItem { Id=15, Name="Mango Tango", NameAr="مانجو تانجو", Description="Fresh mango shake with mint", Price=28, ImageUrl="https://images.unsplash.com/photo-1546173159-315724a31696?w=400&q=80", Category="cold", IsFeatured=true },
                            new MenuItem { Id=16, Name="Lemonade Mint", NameAr="ليمون بالنعناع", Description="Fresh squeezed lemon with crushed mint", Price=22, ImageUrl="https://images.unsplash.com/photo-1621263764928-df1444c5e859?w=400&q=80", Category="cold" },
                        }
                    },
                    new MenuCategory
                    {
                        Id = "specialty",
                        Name = "Specialty",
                        NameAr = "المشروبات المميزة",
                        Icon = "✨",
                        Items = new List<MenuItem>
                        {
                            new MenuItem { Id=17, Name="Noir Signature Blend", NameAr="خلطة نوار المميزة", Description="Our secret recipe — hazelnut, dark roast, cream", Price=45, ImageUrl="https://images.unsplash.com/photo-1541167760496-1628856ab772?w=400&q=80", Category="specialty", IsFeatured=true, Badge="Chef's Pick" },
                            new MenuItem { Id=18, Name="Rose Latte", NameAr="روز لاتيه", Description="Floral rose syrup with warm steamed milk", Price=38, ImageUrl="https://images.unsplash.com/photo-1611854779393-1b2da9d400fe?w=400&q=80", Category="specialty", Badge="New" },
                            new MenuItem { Id=19, Name="Dalgona Coffee", NameAr="قهوة دالجونا", Description="Whipped coffee foam over iced milk", Price=35, ImageUrl="https://images.unsplash.com/photo-1590165482129-1b8b27698780?w=400&q=80", Category="specialty" },
                            new MenuItem { Id=20, Name="Lavender Cloud", NameAr="سحابة اللافندر", Description="Lavender-infused latte with vanilla foam", Price=40, ImageUrl="https://images.unsplash.com/photo-1571658735792-9e7a9e2f0451?w=400&q=80", Category="specialty", Badge="New" },
                        }
                    }
                }
            };

            return View(model);
        }
    }
}
