using VoltNest.Web.Models;

namespace VoltNest.Web.ViewModels;

public class HomeVM
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> NewArrivals { get; set; } = new();
}
