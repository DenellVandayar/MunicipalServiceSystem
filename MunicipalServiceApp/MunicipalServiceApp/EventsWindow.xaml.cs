using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace MunicipalServiceApp
{
    /// <summary>
    /// Interaction logic for EventsWindow.xaml
    /// </summary>
    public partial class EventsWindow : Window
    {
        private string currentKeyword = string.Empty;
        private DateTime? currentSelectedDate = null;

        public EventsWindow()
        {
            InitializeComponent();


            LoadSampleEvents();
            DisplayEvents("Date");
            AnnouncementRepository.LoadSampleAnnouncements();
            DisplayAnnouncements();

            txtSearch.TextChanged += TxtSearch_TextChanged;
            dpDate.SelectedDateChanged += DpDate_SelectedDateChanged;
            cmbSort.SelectionChanged += CmbSort_SelectionChanged;
            btnSearch.Click += BtnSearch_Click;
            btnClearFilters.Click += BtnClearFilters_Click;
            btnBack.Click += BtnBack_Click;
        }

       

        private void LoadSampleEvents()
        {
            if (EventRepository.SampleEventsLoaded)
                return;
            // Populating the events
            var events = new List<Event>
            {
                new Event { Title = "Community Clean-Up", Category = "Environment", Date = DateTime.Now.AddDays(2), Description = "Join us to clean the local park." },
                new Event { Title = "Food Festival", Category = "Culture", Date = DateTime.Now.AddDays(5), Description = "Enjoy local cuisines, crafts, and music." },
                new Event { Title = "Charity Run", Category = "Health", Date = DateTime.Now.AddDays(7), Description = "5km run to support local hospital." },
                new Event { Title = "Coding Bootcamp", Category = "Technology", Date = DateTime.Now.AddDays(10), Description = "Learn web development basics." },
                new Event { Title = "Art Exhibition", Category = "Arts", Date = DateTime.Now.AddDays(3), Description = "Discover paintings and sculptures." },
                new Event { Title = "Municipal Budget Meeting", Category = "Government", Date = DateTime.Now.AddDays(4), Description = "Open discussion on the city budget." },
                new Event { Title = "Public Library Storytime", Category = "Education", Date = DateTime.Now.AddDays(6), Description = "Children's story reading session." },
                new Event { Title = "Health Awareness Workshop", Category = "Health", Date = DateTime.Now.AddDays(9), Description = "Learn about nutrition, fitness, and wellness." },
                new Event { Title = "Recycling Drive", Category = "Environment", Date = DateTime.Now.AddDays(11), Description = "Drop off recyclables to reduce community waste." },
                new Event { Title = "Jazz in the Park", Category = "Music", Date = DateTime.Now.AddDays(8), Description = "Live jazz performances under the stars." },
                new Event { Title = "Youth Soccer Tournament", Category = "Sports", Date = DateTime.Now.AddDays(12), Description = "Local youth teams compete." },
                new Event { Title = "Book Club Meetup", Category = "Education", Date = DateTime.Now.AddDays(13), Description = "Monthly discussion on selected book." },
                new Event { Title = "Blood Donation Drive", Category = "Health", Date = DateTime.Now.AddDays(14), Description = "Donate blood to save lives." },
                new Event { Title = "Small Business Fair", Category = "Business", Date = DateTime.Now.AddDays(15), Description = "Local entrepreneurs showcase products." },
                new Event { Title = "Cultural Dance Night", Category = "Culture", Date = DateTime.Now.AddDays(16), Description = "Traditional music and dance performances." },
                new Event { Title = "Outdoor Movie Night", Category = "Entertainment", Date = DateTime.Now.AddDays(17), Description = "Family-friendly movie under the stars." },
                new Event { Title = "Tech Meetup", Category = "Technology", Date = DateTime.Now.AddDays(18), Description = "Networking event for local tech enthusiasts." },
                new Event { Title = "Farmers Market", Category = "Business", Date = DateTime.Now.AddDays(19), Description = "Buy fresh produce directly from local farmers." },
                new Event { Title = "Community Yoga Session", Category = "Health", Date = DateTime.Now.AddDays(20), Description = "Free yoga class at the community center." },
                new Event { Title = "Environmental Awareness Talk", Category = "Environment", Date = DateTime.Now.AddDays(21), Description = "Learn how to protect our local environment." }

            };

            foreach (var ev in events)
                AddEvent(ev);

            EventRepository.SampleEventsLoaded = true;
        }

        private void AddEvent(Event ev)
        {
            if (!EventRepository.EventsByDate.ContainsKey(ev.Date))
                EventRepository.EventsByDate[ev.Date] = new List<Event>();

            EventRepository.EventsByDate[ev.Date].Add(ev);
            EventRepository.Categories.Add(ev.Category);
            EventRepository.UpcomingEvents.Enqueue(ev);
        }


     

        private void DisplayEvents(string sortOption)
        {
            if (lstEvents == null) return;

            lstEvents.Items.Clear();

            var allEvents = EventRepository.EventsByDate.Values.SelectMany(x => x);

            switch (sortOption)
            {
                case "Date":
                    allEvents = allEvents.OrderBy(ev => ev.Date);
                    break;
                case "Title":
                    allEvents = allEvents.OrderBy(ev => ev.Title);
                    break;
                case "Category":
                    allEvents = allEvents.OrderBy(ev => ev.Category);
                    break;
                default:
                    allEvents = allEvents.OrderBy(ev => ev.Date);
                    break;
            }

            foreach (var ev in allEvents)
                lstEvents.Items.Add($"{ev.Date:dd MMM yyyy} - {ev.Title} ({ev.Category}) - {ev.Description}");
        }


        // Real-time search and sorting
        private void PerformSearch(string sortOption = "Date")
        {
            if (lstEvents == null) return;

            currentKeyword = txtSearch.Text.ToLower();
            currentSelectedDate = dpDate.SelectedDate;

            var filtered = EventRepository.EventsByDate.Values
                .SelectMany(x => x)
                .Where(ev =>
                    (string.IsNullOrWhiteSpace(currentKeyword) ||
                     ev.Title.ToLower().Contains(currentKeyword) ||
                     ev.Category.ToLower().Contains(currentKeyword)) &&
                    (!currentSelectedDate.HasValue || ev.Date.Date == currentSelectedDate.Value.Date))
                .ToList();

            // Apply sorting
            switch (sortOption)
            {
                case "Date":
                    filtered = filtered.OrderBy(ev => ev.Date).ToList();
                    break;
                case "Title":
                    filtered = filtered.OrderBy(ev => ev.Title).ToList();
                    break;
                case "Category":
                    filtered = filtered.OrderBy(ev => ev.Category).ToList();
                    break;
            }

            lstEvents.Items.Clear();
            foreach (var ev in filtered)
                lstEvents.Items.Add($"{ev.Date:dd MMM yyyy} - {ev.Title} ({ev.Category}) - {ev.Description}");

            ShowRecommendations(currentKeyword, currentSelectedDate, filtered);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => PerformSearch(GetSelectedSortOption());
        private void DpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e) => PerformSearch(GetSelectedSortOption());
        private void BtnSearch_Click(object sender, RoutedEventArgs e) => PerformSearch(GetSelectedSortOption());

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => PerformSearch(GetSelectedSortOption());

        private string GetSelectedSortOption()
        {
            if (cmbSort.SelectedItem is ComboBoxItem selectedItem)
                return selectedItem.Content.ToString();
            return "Date";
        }

        private void ShowRecommendations(string keyword, DateTime? selectedDate, List<Event> searchResults)
        {
            lstRecommendations.Items.Clear();

            if (string.IsNullOrWhiteSpace(keyword) && !selectedDate.HasValue)
            {
                lstRecommendations.Items.Add("No recommendations available yet.");
                return;
            }

            var allEvents = EventRepository.EventsByDate.Values.SelectMany(x => x);

            var searchCategories = searchResults
                .Select(ev => ev.Category.ToLower())
                .Distinct()
                .ToList();

            var recommended = allEvents
                .Where(ev =>
                    !searchResults.Any(sr => sr.Title == ev.Title && sr.Date == ev.Date) &&
                    searchCategories.Contains(ev.Category.ToLower())
                )
                .OrderBy(ev => ev.Date)
                .Take(7)
                .ToList();

            if (recommended.Any())
            {
                lstRecommendations.Items.Add("🟢 Recommended Events:");
                foreach (var ev in recommended)
                    lstRecommendations.Items.Add($"• {ev.Title} ({ev.Category}) - {ev.Date:dd MMM}");
            }
            else
            {
                lstRecommendations.Items.Add("No matching recommendations found.");
            }
        }

        private void DisplayAnnouncements()
        {
            lstAnnouncements.Items.Clear();

            var sortedAnnouncements = AnnouncementRepository.AnnouncementsByDate
                                        .OrderByDescending(kv => kv.Key)
                                        .SelectMany(kv => kv.Value.Select(a => new { Date = kv.Key, Text = a }));

            foreach (var ann in sortedAnnouncements)
                lstAnnouncements.Items.Add($"{ann.Date:dd MMM yyyy} - {ann.Text}");
        }

        private void BtnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            dpDate.SelectedDate = null;
            cmbSort.SelectedIndex = 0; // reset to Date
            PerformSearch("Date");
            lstRecommendations.Items.Clear();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}


