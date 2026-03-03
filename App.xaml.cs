using System.Windows;
using book_library.Data;
using Microsoft.EntityFrameworkCore;

namespace book_library;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        using var db = new LibraryContext();
        db.Database.Migrate();
    }
}
