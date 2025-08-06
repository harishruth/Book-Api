using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookApi.Data; // ✅ Namespace for BookDb
using BookApi.Models;
namespace BookApi.Endpoints.Books;

public class GetAllBooksRequest
{
    [QueryParam] public string? Author { get; set; }
    [QueryParam] public int? PublicationYear { get; set; }
}


    public class GetAllBooksEndpoint : Endpoint<GetAllBooksRequest, List<Book>>
{
    private readonly BookDb _db;

    public GetAllBooksEndpoint(BookDb db) => _db = db;

    public override void Configure()
    {
        Get("/api/books");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAllBooksRequest req, CancellationToken ct)
    {
        try
        {
            var query = _db.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(req.Author))
            {
                query = query.Where(b => b.Author.Contains(req.Author));
            }

            if (req.PublicationYear.HasValue)
            {
                query = query.Where(b => b.PublicationYear == req.PublicationYear.Value);
            }

            var books = await query.ToListAsync(ct);
            await SendOkAsync(books, ct);
        }
        catch (Exception)
        {
            await SendErrorsAsync(500, ct);
        }
    }
}