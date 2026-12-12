using Microsoft.AspNetCore.Mvc;
using Demeshkevich.Domain.Models;
using Demeshkevich.UI.Extensions;

namespace Demeshkevich.UI.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var cart = HttpContext.Session.Get<Cart>("cart");
        return View(cart);
    }
}
