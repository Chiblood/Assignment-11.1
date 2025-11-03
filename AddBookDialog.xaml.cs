using System;
using System.Windows;
using Assignment_11._1.Models;

namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for AddBookDialog.xaml
    /// </summary>
    public partial class AddBookDialog : Window
    {
        public Book NewBook { get; private set; }

        public AddBookDialog()
        {
            InitializeComponent();
            NewBook = new Book();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Title is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(AuthorTextBox.Text))
            {
                MessageBox.Show("Author is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(PublishedYearTextBox.Text, out int year))
            {
                MessageBox.Show("Published Year must be a valid number.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Set the book properties
            NewBook.Title = TitleTextBox.Text;
            NewBook.Author = AuthorTextBox.Text;
            NewBook.Genre = GenreTextBox.Text;
            NewBook.PublishedYear = year;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
