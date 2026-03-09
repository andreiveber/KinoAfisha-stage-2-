using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using KinoAfisha.Models;

namespace KinoAfisha.Pages
{
    public class FilmModel : PageModel
    {
        public Film? CurrentFilm { get; set; }

        public IActionResult OnGet(int id)
        {
            var films = SampleData.GetFilms();
            CurrentFilm = films.FirstOrDefault(f => f.Id == id);

            if (CurrentFilm == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}