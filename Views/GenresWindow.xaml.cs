using System.Windows;
using System.Windows.Controls;
using book_library.Data;
using book_library.Models;

namespace book_library.Views;

public partial class GenresWindow : Window
{
    private int? _selectedGenreId;

    public GenresWindow()
    {
        InitializeComponent();
        LoadGenres();
    }

    private void LoadGenres()
    {
        using var db = new LibraryContext();
        GenresGrid.ItemsSource = db.Genres.OrderBy(g => g.Name).ToList();
    }

    private void GenresGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GenresGrid.SelectedItem is not Genre genre) return;
        _selectedGenreId = genre.Id;
        TxtName.Text = genre.Name;
        TxtDescription.Text = genre.Description ?? string.Empty;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        GenresGrid.SelectedItem = null;
        _selectedGenreId = null;
        TxtName.Text = string.Empty;
        TxtDescription.Text = string.Empty;
        TxtName.Focus();
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtName.Text))
        {
            MessageBox.Show("Введите название жанра.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var db = new LibraryContext();

        var name = TxtName.Text.Trim();
        var duplicate = db.Genres.AsEnumerable()
            .FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                              && g.Id != _selectedGenreId);
        if (duplicate != null)
        {
            MessageBox.Show($"Жанр \"{duplicate.Name}\" уже существует.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Genre genre;
        if (_selectedGenreId.HasValue)
        {
            genre = db.Genres.Find(_selectedGenreId.Value)!;
        }
        else
        {
            genre = new Genre();
            db.Genres.Add(genre);
        }

        genre.Name = TxtName.Text.Trim();
        genre.Description = string.IsNullOrWhiteSpace(TxtDescription.Text) ? null : TxtDescription.Text.Trim();

        db.SaveChanges();
        LoadGenres();
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedGenreId == null)
        {
            MessageBox.Show("Выберите жанр для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Удалить жанр \"{TxtName.Text}\"?\nВсе книги этого жанра также будут удалены.",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        using var db = new LibraryContext();
        var genre = db.Genres.Find(_selectedGenreId.Value);
        if (genre != null)
        {
            db.Genres.Remove(genre);
            db.SaveChanges();
        }

        _selectedGenreId = null;
        TxtName.Text = string.Empty;
        TxtDescription.Text = string.Empty;
        LoadGenres();
    }
}
