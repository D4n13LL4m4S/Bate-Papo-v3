using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Web;

namespace Bate_Papo.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string UserName { get; set; }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrEmpty(UserName))
            {
                // Sanitize username to prevent XSS
                string sanitizedUserName = HttpUtility.HtmlEncode(UserName);
                HttpContext.Session.SetString("UserName", sanitizedUserName);
                return RedirectToPage("/Chat");
            }
            return Page();
        }
    }
}