using System.Windows;
using book_library.Data;
using book_library.Models;
using Microsoft.EntityFrameworkCore;

namespace book_library.Views;

public partial class BookEditWindow : Window
{
    private readonly int? _bookId;

    public BookEditWindow(int? bookId = null)
    {
        InitializeComponent();
        _bookId = bookId;
        Title = bookId.HasValue ? "Редактировать книгу" : "Добавить книгу";
        LoadLists();
        if (bookId.HasValue) LoadBook(bookId.Value);
    }

    private void LoadLists()
    {
        using var db = new LibraryContext();

        LstAuthors.ItemsSource = db.Authors
            .OrderBy(a => a.LastName)
            .Select(a => new AuthorItem { Id = a.Id, FullName = a.FirstName + " " + a.LastName })
            .ToList();

        LstGenres.ItemsSource = db.Genres
            .OrderBy(g => g.Name)
            .ToList();
    }

    private void LoadBook(int id)
    {
        using var db = new LibraryContext();
        var book = db.Books
            .Include(b => b.Authors)
            .Include(b => b.Genres)
            .FirstOrDefault(b => b.Id == id);
        if (book == null) return;

        TxtTitle.Text = book.Title;
        TxtYear.Text = book.PublishYear?.ToString() ?? string.Empty;
        TxtISBN.Text = book.ISBN ?? string.Empty;
        TxtQuantity.Text = book.QuantityInStock.ToString();

        var authorIds = book.Authors.Select(a => a.Id).ToHashSet();
        foreach (var item in LstAuthors.Items)
            if (item is AuthorItem a && authorIds.Contains(a.Id))
                LstAuthors.SelectedItems.Add(item);

        var genreIds = book.Genres.Select(g => g.Id).ToHashSet();
        foreach (var item in LstGenres.Items)
            if (item is Genre g && genreIds.Contains(g.Id))
                LstGenres.SelectedItems.Add(item);
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtTitle.Text))
        {
            MessageBox.Show("Введите название книги.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            TxtTitle.Focus();
            return;
        }

        if (LstAuthors.SelectedItems.Count == 0)
        {
            MessageBox.Show("Выберите хотя бы одного автора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (LstGenres.SelectedItems.Count == 0)
        {
            MessageBox.Show("Выберите хотя бы один жанр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(TxtQuantity.Text, out int quantity) || quantity < 0)
        {
            MessageBox.Show("Введите корректное количество (целое неотрицательное число).",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        int? year = null;
        if (!string.IsNullOrWhiteSpace(TxtYear.Text))
        {
            if (!int.TryParse(TxtYear.Text, out int parsedYear) || parsedYear < 1 || parsedYear > 9999)
            {
                MessageBox.Show("Введите корректный год издания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            year = parsedYear;
        }

        var isbn = TxtISBN.Text.Trim();
        if (!string.IsNullOrEmpty(isbn) && !isbn.All(char.IsDigit))
        {
            MessageBox.Show("ISBN должен содержать только цифры.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var db = new LibraryContext();

        var title = TxtTitle.Text.Trim();
        var duplicate = db.Books.AsEnumerable()
            .FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase)
                              && b.Id != _bookId);
        if (duplicate != null)
        {
            MessageBox.Show($"Книга \"{duplicate.Title}\" уже существует.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var selectedAuthorIds = LstAuthors.SelectedItems.Cast<AuthorItem>().Select(a => a.Id).ToList();
        var selectedGenreIds = LstGenres.SelectedItems.Cast<Genre>().Select(g => g.Id).ToList();

        Book book;
        if (_bookId.HasValue)
        {
            book = db.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .First(b => b.Id == _bookId.Value);
        }
        else
        {
            book = new Book();
            db.Books.Add(book);
        }

        book.Title = title;
        book.PublishYear = year;
        book.ISBN = string.IsNullOrEmpty(isbn) ? null : isbn;
        book.QuantityInStock = quantity;
        book.Authors = db.Authors.Where(a => selectedAuthorIds.Contains(a.Id)).ToList();
        book.Genres = db.Genres.Where(g => selectedGenreIds.Contains(g.Id)).ToList();

        db.SaveChanges();
        DialogResult = true;
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}

internal class AuthorItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
}
