using System.Windows;
using System.Windows.Controls;
using book_library.Data;
using book_library.Models;
using Microsoft.EntityFrameworkCore;

namespace book_library.Views;

public partial class MainWindow : Window
{
    private List<BookViewModel> _allBooks = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadFilters();
        LoadBooks();
    }

    private void LoadFilters()
    {
        using var db = new LibraryContext();

        var authors = db.Authors.OrderBy(a => a.LastName).ToList();
        CmbAuthorFilter.Items.Clear();
        CmbAuthorFilter.Items.Add(new ComboBoxItem { Content = "Все авторы", Tag = null });
        foreach (var a in authors)
            CmbAuthorFilter.Items.Add(new ComboBoxItem { Content = a.ToString(), Tag = a.Id });
        CmbAuthorFilter.SelectedIndex = 0;

        var genres = db.Genres.OrderBy(g => g.Name).ToList();
        CmbGenreFilter.Items.Clear();
        CmbGenreFilter.Items.Add(new ComboBoxItem { Content = "Все жанры", Tag = null });
        foreach (var g in genres)
            CmbGenreFilter.Items.Add(new ComboBoxItem { Content = g.Name, Tag = g.Id });
        CmbGenreFilter.SelectedIndex = 0;
    }

    private void LoadBooks()
    {
        using var db = new LibraryContext();
        var books = db.Books
            .Include(b => b.Authors)
            .Include(b => b.Genres)
            .ToList();

        _allBooks = books.Select(b => new BookViewModel
        {
            Id = b.Id,
            Title = b.Title,
            Author = string.Join(", ", b.Authors.Select(a => a.ToString())),
            Genre = string.Join(", ", b.Genres.Select(g => g.Name)),
            AuthorIds = b.Authors.Select(a => a.Id).ToList(),
            GenreIds = b.Genres.Select(g => g.Id).ToList(),
            PublishYear = b.PublishYear,
            ISBN = b.ISBN,
            QuantityInStock = b.QuantityInStock
        }).ToList();

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var filtered = _allBooks.AsEnumerable();

        var searchText = TxtSearch.Text.Trim().ToLower();
        if (!string.IsNullOrEmpty(searchText))
            filtered = filtered.Where(b => b.Title.ToLower().Contains(searchText));

        if (CmbAuthorFilter.SelectedItem is ComboBoxItem { Tag: int authorId })
            filtered = filtered.Where(b => b.AuthorIds.Contains(authorId));

        if (CmbGenreFilter.SelectedItem is ComboBoxItem { Tag: int genreId })
            filtered = filtered.Where(b => b.GenreIds.Contains(genreId));

        var result = filtered.ToList();
        BooksGrid.ItemsSource = result;
        TxtStatus.Text = $"Книг: {result.Count}";
    }

    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
    private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();

    private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
    {
        TxtSearch.Text = string.Empty;
        CmbAuthorFilter.SelectedIndex = 0;
        CmbGenreFilter.SelectedIndex = 0;
    }

    private void BtnAddBook_Click(object sender, RoutedEventArgs e)
    {
        var window = new BookEditWindow();
        if (window.ShowDialog() == true)
        {
            LoadFilters();
            LoadBooks();
        }
    }

    private void BtnEditBook_Click(object sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not BookViewModel selected)
        {
            MessageBox.Show("Выберите книгу для редактирования.", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var window = new BookEditWindow(selected.Id);
        if (window.ShowDialog() == true)
        {
            LoadFilters();
            LoadBooks();
        }
    }

    private void BtnDeleteBook_Click(object sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not BookViewModel selected)
        {
            MessageBox.Show("Выберите книгу для удаления.", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Удалить книгу \"{selected.Title}\"?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        using var db = new LibraryContext();
        var book = db.Books.Find(selected.Id);
        if (book != null)
        {
            db.Books.Remove(book);
            db.SaveChanges();
        }
        LoadBooks();
    }

    private void BtnAuthors_Click(object sender, RoutedEventArgs e)
    {
        var window = new AuthorsWindow();
        window.ShowDialog();
        LoadFilters();
        LoadBooks();
    }

    private void BtnGenres_Click(object sender, RoutedEventArgs e)
    {
        var window = new GenresWindow();
        window.ShowDialog();
        LoadFilters();
        LoadBooks();
    }
}

public class BookViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public List<int> AuthorIds { get; set; } = new();
    public List<int> GenreIds { get; set; } = new();
    public int? PublishYear { get; set; }
    public string? ISBN { get; set; }
    public int QuantityInStock { get; set; }
}
