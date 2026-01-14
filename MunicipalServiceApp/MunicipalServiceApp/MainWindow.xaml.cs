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

namespace MunicipalServiceApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            btnReportIssue.Click += BtnReportIssue_Click;
            btnEvents.Click += BtnEvents_Click;
            btnStatus.Click += BtnStatus_Click;

        }

        private void BtnEvents_Click(object sender, RoutedEventArgs e)
        {
            EventsWindow eventsWindow = new EventsWindow();
            eventsWindow.Show();
            this.Hide();
        }

        private void BtnReportIssue_Click(object sender, RoutedEventArgs e)
        {
            ReportIssueWindow reportWindow = new ReportIssueWindow();
            reportWindow.Show();
            this.Hide();
        }

        private void BtnStatus_Click(object sender, RoutedEventArgs e)
        {
            ServiceRequestStatus statusWindow = new ServiceRequestStatus();
            statusWindow.Show();
            this.Hide();
        }


        private void BtnViewIssues_Click(object sender, RoutedEventArgs e)
        {
            if (IssueRepository.Issues.Count == 0)
            {
                MessageBox.Show("No issues reported yet.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string allIssues = "";

            for (int i = 0; i < IssueRepository.Issues.Count; i++)
            {
                Issue issue = IssueRepository.Issues.Get(i);
                allIssues += $"Issue #{i + 1}\n";
                allIssues += $"Location: {issue.Location}\n";
                allIssues += $"Category: {issue.Category}\n";
                allIssues += $"Description: {issue.Description}\n";
                allIssues += $"Attachment: {(string.IsNullOrEmpty(issue.AttachmentPath) ? "None" : issue.AttachmentPath)}\n";
                allIssues += "----------------------------------\n";
            }

            MessageBox.Show(allIssues, "All Reported Issues", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
    

