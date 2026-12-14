using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace GadgetGhar.Web.Infrastructure;

public static class Extensions
{
    public static string UserId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public static string Money(this decimal amount) => "Rs. " + amount.ToString("N0", CultureInfo.InvariantCulture);

    // Dates are stored in UTC and shown in Pakistan time (UTC+5, no daylight saving).
    public static string Local(this DateTime utc) => utc.AddHours(5).ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture);

    public static void Success(this Controller c, string message) => c.TempData["Success"] = message;
    public static void Error(this Controller c, string message) => c.TempData["Error"] = message;
}
