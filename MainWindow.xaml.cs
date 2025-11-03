using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Assignment_11._1.Models;
using Assignment_11._1.Services;

namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CRUD _crud;
        Book newBook = new Book();
        Book selectedBook = new Book();
        // dependency injection of CRUD service
        public MainWindow(ICRUD crud)
        {
            InitializeComponent();
            this._crud = (CRUD)crud; // we get a singleton reference of CRUD class here
            BooksDataGrid.ItemsSource = this._crud.GetBooks();
        }

        private void AddBookButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddBookDialog();
            dialog.Owner = this; // Centers dialog over main window
            
            if (dialog.ShowDialog() == true)
            {
                _crud.AddBook(dialog.NewBook);
                BooksDataGrid.ItemsSource = null; // Force refresh
                BooksDataGrid.ItemsSource = _crud.GetBooks();
                
                MessageBox.Show("Book added successfully!", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void UpdateBookForEdit(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book book)
            {
                selectedBook = book;
                var dialog = new AddBookDialog
                {
                    Owner = this,
                    Title = "Edit Book",
                    TitleTextBox = { Text = selectedBook.Title },
                    AuthorTextBox = { Text = selectedBook.Author },
                    GenreTextBox = { Text = selectedBook.Genre },
                    PublishedYearTextBox = { Text = selectedBook.PublishedYear.ToString() }
                };
                if (dialog.ShowDialog() == true)
                {
                    selectedBook.Title = dialog.NewBook.Title;
                    selectedBook.Author = dialog.NewBook.Author;
                    selectedBook.Genre = dialog.NewBook.Genre;
                    selectedBook.PublishedYear = dialog.NewBook.PublishedYear;
                    _crud.UpdateBook(selectedBook);
                    BooksDataGrid.ItemsSource = null; // Force refresh
                    BooksDataGrid.ItemsSource = _crud.GetBooks();
                    MessageBox.Show("Book updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a book to edit.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book book)
            {
                var result = MessageBox.Show($"Are you sure you want to delete '{book.Title}'?", 
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _crud.DeleteBook(book.Id);
                    BooksDataGrid.ItemsSource = null; // Force refresh
                    BooksDataGrid.ItemsSource = _crud.GetBooks();
                    MessageBox.Show("Book deleted successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a book to delete.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}