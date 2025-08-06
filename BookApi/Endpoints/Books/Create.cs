using BookApi.Models;
using BookApi.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
namespace BookApi.Endpoints.Books;

public class CreateBookEndpoint : Endpoint<Book, Book>
{
    private readonly Data.BookDb _db;

    public CreateBookEndpoint(BookDb db) => _db = db;

    public override void Configure()
    {
        Post ("/Books");
        AllowAnonymous();
    }

    public override async Task HandleAsync(Book req, CancellationToken ct)
    {
        try
        {
            if (await _db.Books.AnyAsync(b => b.ISBN == req.ISBN, ct))
            {
                AddError("A book with this ISBN already exists.");
                await SendErrorsAsync(409, ct); // 409 Conflict
                return;
            }

            _db.Books.Add(req);
            await _db.SaveChangesAsync(ct);

            await SendCreatedAtAsync<GetBookByIdEndpoint>(new { id = req.Id }, req, cancellation: ct);
        }
        catch (Exception)
        {
            await SendErrorsAsync(500, ct);
        }
    }
}