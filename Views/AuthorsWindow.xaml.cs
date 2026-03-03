using System.Windows;
using System.Windows.Controls;
using book_library.Data;
using book_library.Models;

namespace book_library.Views;

public partial class AuthorsWindow : Window
{
    private int? _selectedAuthorId;

    public AuthorsWindow()
    {
        InitializeComponent();
        LoadAuthors();
    }

    private void LoadAuthors()
    {
        using var db = new LibraryContext();
        AuthorsGrid.ItemsSource = db.Authors.OrderBy(a => a.LastName).ToList();
    }

    private void AuthorsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (AuthorsGrid.SelectedItem is not Author author) return;
        _selectedAuthorId = author.Id;
        TxtFirstName.Text = author.FirstName;
        TxtLastName.Text = author.LastName;
        TxtCountry.Text = author.Country ?? string.Empty;
        DpBirthDate.SelectedDate = author.BirthDate;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        AuthorsGrid.SelectedItem = null;
        _selectedAuthorId = null;
        TxtFirstName.Text = string.Empty;
        TxtLastName.Text = string.Empty;
        TxtCountry.Text = string.Empty;
        DpBirthDate.SelectedDate = null;
        TxtFirstName.Focus();
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtFirstName.Text) || string.IsNullOrWhiteSpace(TxtLastName.Text))
        {
            MessageBox.Show("Введите имя и фамилию автора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var db = new LibraryContext();

        var firstName = TxtFirstName.Text.Trim();
        var lastName = TxtLastName.Text.Trim();
        var duplicate = db.Authors.AsEnumerable()
            .FirstOrDefault(a => a.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase)
                              && a.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase)
                              && a.Id != _selectedAuthorId);
        if (duplicate != null)
        {
            MessageBox.Show($"Автор \"{duplicate.FirstName} {duplicate.LastName}\" уже существует.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Author author;
        if (_selectedAuthorId.HasValue)
        {
            author = db.Authors.Find(_selectedAuthorId.Value)!;
        }
        else
        {
            author = new Author();
            db.Authors.Add(author);
        }

        author.FirstName = TxtFirstName.Text.Trim();
        author.LastName = TxtLastName.Text.Trim();
        author.Country = string.IsNullOrWhiteSpace(TxtCountry.Text) ? null : TxtCountry.Text.Trim();
        author.BirthDate = DpBirthDate.SelectedDate;

        db.SaveChanges();
        LoadAuthors();
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedAuthorId == null)
        {
            MessageBox.Show("Выберите автора для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Удалить автора \"{TxtFirstName.Text} {TxtLastName.Text}\"?\nВсе его книги также будут удалены.",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        using var db = new LibraryContext();
        var author = db.Authors.Find(_selectedAuthorId.Value);
        if (author != null)
        {
            db.Authors.Remove(author);
            db.SaveChanges();
        }

        _selectedAuthorId = null;
        TxtFirstName.Text = string.Empty;
        TxtLastName.Text = string.Empty;
        TxtCountry.Text = string.Empty;
        DpBirthDate.SelectedDate = null;
        LoadAuthors();
    }
}
