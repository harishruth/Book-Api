using BookApi.Models;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookApi.Data; // ✅ Namespace for BookDb

namespace BookApi.Endpoints.Books;

public class UpdateBookEndpoint : Endpoint<Book>
{
    private readonly BookDb _db;

    public UpdateBookEndpoint(BookDb db) => _db = db;

    public override void Configure()
    {
        Put ("/books/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(Book req, CancellationToken ct)
    {
        try
        {
            var id = Route<int>("id");
            var book = await _db.Books.FindAsync(new object?[] { id }, cancellationToken: ct);

            if (book is null)
            {
                await SendNotFoundAsync(ct);
                return;
            }

            if (await _db.Books.AnyAsync(b => b.ISBN == req.ISBN && b.Id != id, ct))
            {
                AddError($"Another book with ISBN {req.ISBN} already exists.");
                await SendErrorsAsync(409, ct); // 409 Conflict
                return;
            }

            book.Title = req.Title;
            book.Author = req.Author;
            book.PublicationYear = req.PublicationYear;
            book.ISBN = req.ISBN;

            await _db.SaveChangesAsync(ct);
            await SendNoContentAsync(ct);
        }
        catch (Exception)
        {
            await SendErrorsAsync(500, ct);
        }
    }
}