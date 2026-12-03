using PR10.Pages;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace PR10
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadMovies();

        }
        private void Account_Click(object sender, RoutedEventArgs e)
        {
            LoginPage page = new LoginPage();
            page.ShowDialog();

            if(LoginPage.CurrentUser != null)
            {
                MessageBox.Show("Вы вошли как " + LoginPage.CurrentUser.Name);
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            LoadMovies();
        }

        private void LoadMovies()
        {

            using (pr_10Entities2 db = new pr_10Entities2())
            {
                var movies = db.Movies.ToList();

                if(!string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    string search = SearchBox.Text.ToLower().Trim();
                    movies = movies.Where(m => m.Title.ToLower().Contains(search)).ToList();
                }

                if(SortBox.SelectedIndex == 0)
                {
                    movies = movies.OrderBy(m => m.Title).ToList();
                }    
                else if (SortBox.SelectedIndex == 1)
                {
                    movies = movies.OrderByDescending(m => m.Rating).ToList();
                }

                foreach (var movie in movies)
                {
                    movie.PosterPath = "/Images/" + movie.PosterPath;
                }
                MoviesList.ItemsSource = movies;
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(IsLoaded)
            {
                LoadMovies();
            }
        }

        private void Movie_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Movies movie = button.DataContext as Movies;

            MoviePage page = new MoviePage(movie);
            page.ShowDialog();
        }
    }
}
