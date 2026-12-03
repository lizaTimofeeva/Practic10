using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PR10.Pages
{
    /// <summary>
    /// Логика взаимодействия для MoviePage.xaml
    /// </summary>
    public partial class MoviePage : Window
    {
        public MoviePage(Movies movie)
        {
            InitializeComponent();

            MovieTitle.Text = movie.Title;
            MovieRating.Text = "Рейтинг: " + movie.Rating;
            MovieAge.Text = "Возраст: " + movie.AgeRating;
            MovieDescription.Text = movie.Description;
            using (pr_10Entities2 db = new pr_10Entities2())
            {
                var genres  = db.MovieGenres.Where(g => g.MovieId == movie.Id).Select(g => g.Genres.Name).ToList();
                MovieGenres.Text = string.Join(", ", genres);
            }
            using (pr_10Entities2 db = new pr_10Entities2   ())
            {
                var sessions = db.Sessions.Where(g => g.MovieId == movie.Id).ToList();
                SessionsList.ItemsSource = sessions;
            }
            MoviePoster.Source = new BitmapImage(new Uri(movie.PosterPath, UriKind.Relative));
        }
    }
}
