using System.Globalization;

namespace KinoAfisha.Models;

public static class SampleData
{
    public static List<Film> GetFilms()
    {
        var culture = new CultureInfo("ru-RU");

        var films = new List<Film>
        {
            new Film
            {
                Id = 1,
                Title = "Король и Шут. Навсегда",
                Director = "Рустам Мосафир",
                Genre = "Фэнтези, комедия, драма",
                Description = "Панк-вселенной «Короля и Шута» грозит гибель. Сказочный мир рушится под поступью мертвецов, воскрешённых безумным Некромантом. " +
                "Одолеть злодея не дано никому, кроме его создателей – друзей, разделённых смертью, Горшка и Князя.",
                PosterPath = "/images/posters/korol-i-shut.jpg", 
                Sessions = new List<Session>
                {
                    new Session { Id = 1, FilmId = 1, StartTime = DateTime.Parse("02.03.2026 21:35", culture)},
                    new Session { Id = 2, FilmId = 1, StartTime = DateTime.Parse("03.03.2026 21:35", culture)},
                    new Session { Id = 3, FilmId = 1, StartTime = DateTime.Parse("04.03.2026 21:35", culture)}
                }
            },
            new Film
            {
                Id = 2,
                Title = "Убежище",
                Director = "Рик Роман Во",
                Genre = "Боевик, триллер",
                Description = "После спасения девочки во время шторма жизнь одинокого островитянина рушится. " +
                "Ребёнок оказывается мишенью, а прошлое, от которого затворник бежал многие годы, наконец настигает его. " +
                "Теперь им двоим предстоит бегство сквозь стихию и угрозы, где каждый шаг – выбор между борьбой и попыткой вновь исчезнуть.",
                PosterPath = "/images/posters/ubezhishche.jpg", 
                Sessions = new List<Session>
                {
                    new Session { Id = 4, FilmId = 2, StartTime = DateTime.Parse("02.03.2026 22:55", culture)},
                    new Session { Id = 5, FilmId = 2, StartTime = DateTime.Parse("03.03.2026 22:55", culture)},
                    new Session { Id = 6, FilmId = 2, StartTime = DateTime.Parse("04.03.2026 22:55", culture)}
                }
            },
            new Film
            {
                Id = 3,
                Title = "Возвращение в Сайлент Хилл",
                Director = "Кристоф Ганс",
                Genre = "Ужасы",
                Description = "Получив загадочное письмо, Джеймс отправляется в Сайлент Хилл на поиски своей возлюбленной. " +
                "Однако некогда знакомый город ныне окутан густым туманом, в котором скрываются порождения самых жутких кошмаров. " +
                "Сомневаясь в собственном рассудке, Джеймс должен любой ценой остаться в живых, чтобы спасти ту, кого любит.",
                PosterPath = "/images/posters/silent-hill.jpg", 
                Sessions = new List<Session>
                {
                    new Session { Id = 7, FilmId = 3, StartTime = DateTime.Parse("02.03.2026 20:45", culture)},
                    new Session { Id = 8, FilmId = 3, StartTime = DateTime.Parse("03.03.2026 20:45", culture)},
                    new Session { Id = 9, FilmId = 3, StartTime = DateTime.Parse("04.03.2026 20:45", culture)}
                }
            },
        };
        return films;
    }
}