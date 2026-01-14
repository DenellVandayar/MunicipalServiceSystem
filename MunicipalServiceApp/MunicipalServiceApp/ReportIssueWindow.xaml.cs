using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using Microsoft.Win32;
using System.IO;

namespace MunicipalServiceApp
{
    
    public partial class ReportIssueWindow : Window
    {
        
            private string AttachedFilePath = "";
            private MyStringList Categories;

            public ReportIssueWindow()
            {
                InitializeComponent();

            // Initialize categories
            Categories = new MyStringList();
            Categories.Add("Road Damage");
            Categories.Add("Garbage");
            Categories.Add("Water Supply");
            Categories.Add("Electricity");
            Categories.Add("Other");
            Categories.Add("Street Lighting");
            Categories.Add("Sewer");
            Categories.Add("Potholes");
            Categories.Add("Traffic Signals");


            // Populated ComboBox using custom list
            for (int i = 0; i < Categories.Count; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = Categories.Get(i);
                    cmbCategory.Items.Add(item);
                }

                btnAttach.Click += BtnAttach_Click;
                btnSubmit.Click += BtnSubmit_Click;
                btnBack.Click += BtnBack_Click;
            }

            private void BtnAttach_Click(object sender, RoutedEventArgs e)
            {
                OpenFileDialog openFile = new OpenFileDialog();
                openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png|Document Files|*.pdf;*.docx";

                if (openFile.ShowDialog() == true)
                {
                    AttachedFilePath = openFile.FileName;
                    lblAttachment.Text = "Attached: " + System.IO.Path.GetFileName(AttachedFilePath);
                    ProgressEngagement.Value = 70;
                    lblMessage.Text = "Great! File attached.";
                }
            }

            private void BtnSubmit_Click(object sender, RoutedEventArgs e)
            {
            string Location = txtLocation.Text;
            string Category = (cmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
            string Description = new TextRange(rtbDescription.Document.ContentStart, rtbDescription.Document.ContentEnd).Text.Trim();

            if (string.IsNullOrWhiteSpace(Location) || string.IsNullOrWhiteSpace(Category) || string.IsNullOrWhiteSpace(Description))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Issue issue = new Issue
            {
                Location = Location,
                Category = Category,
                Description = Description,
                AttachmentPath = AttachedFilePath
            };

            ServiceRequestManager.AddNewRequest(issue);

            ProgressEngagement.Value = 100;
            lblMessage.Text = "Awesome! Issue submitted.";
            MessageBox.Show("Issue reported successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information); ;
        }

            private void BtnBack_Click(object sender, RoutedEventArgs e)
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
        }
    }

