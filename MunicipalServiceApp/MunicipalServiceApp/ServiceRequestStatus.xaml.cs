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

namespace MunicipalServiceApp
{
    /// <summary>
    /// Interaction logic for ServiceRequestStatus.xaml
    /// </summary>
    public partial class ServiceRequestStatus : Window
    {

        private enum CurrentFilter { Date, StatusAVL, Priority, Dependencies }
        private CurrentFilter activeFilter = CurrentFilter.Date;

        public ServiceRequestStatus()
        {
            InitializeComponent();

            btnBack.Click += BtnBack_Click;

            
            DisplayRequestsByDate();

            
            ServiceRequestManager.OnRequestAdded += (req) => Dispatcher.Invoke(() => DisplayRequestsByDate());
        }

        // --- Filter Button Handlers ---
        private void BtnFilterAVL_Click(object sender, RoutedEventArgs e)
        {
            activeFilter = CurrentFilter.StatusAVL;
            lstRequests.Items.Clear();
            foreach (var req in ServiceRequestManager.RequestAVL.InOrder())
                lstRequests.Items.Add(FormatRequest(req));
        }

        private void BtnFilterCategory_Click(object sender, RoutedEventArgs e)
        {
            activeFilter = CurrentFilter.StatusAVL; 
            lstRequests.Items.Clear();
            foreach (var req in ServiceRequestManager.RequestBST.InOrder())
                lstRequests.Items.Add(FormatRequest(req));
        }

        private void BtnFilterPriority_Click(object sender, RoutedEventArgs e)
        {
            activeFilter = CurrentFilter.Priority;
            lstRequests.Items.Clear();
            foreach (var req in ServiceRequestManager.PriorityHeap.GetAll())
                lstRequests.Items.Add(FormatRequest(req));
        }


       




        private void BtnFilterDependencies_Click(object sender, RoutedEventArgs e)
        {
            activeFilter = CurrentFilter.Dependencies;
            lstRequests.Items.Clear();
            var mstDisplay = ServiceRequestManager.DependencyGraph.GetMSTDisplay(ServiceRequestManager.AllRequests);
            foreach (var line in mstDisplay)
                lstRequests.Items.Add(line);
        }


        private void DisplayRequestsByDate()
        {
            activeFilter = CurrentFilter.Date;
            lstRequests.Items.Clear();
            foreach (var req in ServiceRequestManager.AllRequests.Values.OrderBy(r => r.RequestId))
                lstRequests.Items.Add(FormatRequest(req));
        }

        private string FormatRequest(ServiceRequest req)
        {
            string deps = req.Dependencies.Count > 0 ? $" | Depends on: {string.Join(",", req.Dependencies)}" : "";
            return $"ID: {req.RequestId} | Location: {req.Location} | Category: {req.Category} | Description: {req.Description} | Status: {req.Status} | Priority: {req.Priority}{deps}";
        }


        private void BtnFilterByPriorityText_Click(object sender, RoutedEventArgs e)
        {
            
            var dialog = new Window
            {
                Title = "Select Priority",
                Width = 250,
                Height = 180,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            var panel = new StackPanel { Margin = new Thickness(10) };
            var combo = new ComboBox { Width = 150, Margin = new Thickness(0, 0, 0, 10) };
            combo.Items.Add("Low");
            combo.Items.Add("Medium");
            combo.Items.Add("High");
            combo.SelectedIndex = 1; 

            var btn = new Button { Content = "Filter", Width = 100, Height = 30, HorizontalAlignment = HorizontalAlignment.Center };
            btn.Click += (s, ev) =>
            {
                string selectedPriority = combo.SelectedItem.ToString();
                lstRequests.Items.Clear();
                var filtered = ServiceRequestManager.RBTree.GetAllByPriorityDesc()
                    .Where(r => r.Priority == selectedPriority); 

                foreach (var req in filtered)
                    lstRequests.Items.Add(FormatRequest(req));

                dialog.Close();
            };

            panel.Children.Add(combo);
            panel.Children.Add(btn);
            dialog.Content = panel;
            dialog.ShowDialog();
        }


        
        private void LstRequests_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstRequests.SelectedItem == null) return;

            
            string selectedText = lstRequests.SelectedItem.ToString();
            int idStart = selectedText.IndexOf("ID: ") + 4;
            int idEnd = selectedText.IndexOf(" |", idStart);
            if (idStart < 0 || idEnd < 0) return;

            if (!int.TryParse(selectedText.Substring(idStart, idEnd - idStart), out int requestId)) return;

            if (!ServiceRequestManager.AllRequests.TryGetValue(requestId, out ServiceRequest req)) return;

            
            Window popup = new Window
            {
                Title = $"Update Status - Request {req.RequestId}",
                Height = 150,
                Width = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            StackPanel panel = new StackPanel { Margin = new Thickness(10) };
            ComboBox combo = new ComboBox { Width = 200, Margin = new Thickness(0, 0, 0, 10) };
            combo.Items.Add("Pending");
            combo.Items.Add("InProgress");
            combo.Items.Add("Resolved");
            combo.SelectedItem = req.Status;

            Button btn = new Button { Content = "Update", Width = 100, Height = 30, HorizontalAlignment = HorizontalAlignment.Center };
            btn.Click += (s, ev) =>
            {
                if (combo.SelectedItem != null)
                {
                    
                    ServiceRequestManager.RequestAVL.Remove(req); 
                    req.Status = combo.SelectedItem.ToString();
                    
                    ServiceRequestManager.RequestAVL.Insert(req);

                    RefreshRequestList();
                    popup.Close();
                    MessageBox.Show($"Request {req.RequestId} status updated to {req.Status}.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            };

            panel.Children.Add(combo);
            panel.Children.Add(btn);
            popup.Content = panel;
            popup.ShowDialog();
        }


        
        private void RefreshRequestList()
        {
            switch (activeFilter)
            {
                case CurrentFilter.StatusAVL:
                    BtnFilterAVL_Click(null, null);
                    break;
                case CurrentFilter.Priority:
                    BtnFilterPriority_Click(null, null);
                    break;
                case CurrentFilter.Dependencies:
                    BtnFilterDependencies_Click(null, null);
                    break;
                default:
                    DisplayRequestsByDate();
                    break;
            }
        }


        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();
            lstRequests.Items.Clear();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter a keyword to search.", "Search", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            
            var results = ServiceRequestManager.RequestAVL.SearchByText(query);

            if (results.Count == 0)
            {
                lstRequests.Items.Add("No matching requests found.");
            }
            else
            {
                foreach (var req in results)
                    lstRequests.Items.Add(FormatRequest(req));
            }
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            
            txtSearch.Text = string.Empty;
            lstRequests.Items.Clear();

            
            var allRequests = ServiceRequestManager.AllRequests
                                .Values
                                .OrderBy(r => r.RequestId)
                                .ToList();

            
            foreach (var req in allRequests)
            {
                lstRequests.Items.Add(FormatRequest(req));
            }

            MessageBox.Show("Filters have been reset. Showing all requests in Request ID order.",
                            "Reset Filters", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}