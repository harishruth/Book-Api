using BookApi.Models;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookApi.Data; // ✅ Namespace for BookDb
namespace BookApi.Endpoints.Books;

public class GetBookByIdEndpoint : EndpointWithoutRequest<Book>
{
    private readonly BookDb _db;

    public GetBookByIdEndpoint(BookDb db) => _db = db;

    public override void Configure()
    {
        Get("/books/{id:int}");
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

            await SendOkAsync(book, ct);
        }
        catch (Exception)
        {
            await SendErrorsAsync(500, ct);
        }
    }
}