using BookApi.Models;
using Microsoft.EntityFrameworkCore;
using BookApi.Data; // ✅ Namespace for BookDb
using FastEndpoints;
namespace BookApi.Endpoints.Books;

public class DeleteBookEndpoint : EndpointWithoutRequest<Book>
{
    private readonly BookDb _db;

    public DeleteBookEndpoint(BookDb db) => _db = db;

    public override void Configure()
    {
        Delete ("/books/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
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

            _db.Books.Remove(book);
            await _db.SaveChangesAsync(ct);

            await SendOkAsync(book, ct);
        }
        catch (Exception)
        {
            await SendErrorsAsync(500, ct);
        }
    }
}