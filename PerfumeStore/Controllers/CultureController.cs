using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Controllers;

public class CultureController : Controller
{
    [HttpPost]
    public IActionResult SetCulture(string culture, string returnUrl)
    {
        // Persist the chosen culture in a cookie (1 year)
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            });

        return LocalRedirect(returnUrl); // LocalRedirect prevents open-redirect attacks
    }
}