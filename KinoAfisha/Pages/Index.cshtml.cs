using Microsoft.AspNetCore.Mvc.RazorPages;
using KinoAfisha.Models;

namespace KinoAfisha.Pages
{
    public class IndexModel : PageModel
    {
        public List<Film> Films { get; set; } = new();

        public void OnGet()
        {
            Films = SampleData.GetFilms();
        }
    }
}