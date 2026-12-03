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
    /// Логика взаимодействия для SessionPage.xaml
    /// </summary>
    public partial class SessionPage : Window
    {
        public SessionPage(Sessions session)
        {
            InitializeComponent();

            using (pr_10Entities2 db = new pr_10Entities2())
            {
                var seats = db.Seats.Where(s =>  s.Id == session.Id).OrderBy(s => s.RowNumber).ThenBy(s => s.SeatNumber).Select(s => new
                {
                    s.Id, s.RowNumber, s.SeatNumber, IsTaken = db.Tickets.Any(t =>  t.Id == session.Id && t.SeatId == s.Id)
                }).ToList();
                SeatsList.ItemsSource = seats;
            }
        }
    }
}
