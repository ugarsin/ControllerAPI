using api.Data;
using api.Dtos;
using api.Entities;
using api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuthorRepository _authorRepository;

        public AuthorsController(
            AppDbContext context,
            AuthorRepository authorRepository
        )
        {
            _context = context;
            _authorRepository = authorRepository;
        }

        [HttpGet]
        public async Task<List<Author>> GetAllAuthors()
        {
            return await _authorRepository.GetAllAsync();
        }

        [HttpGet("get-paged-authors-with-books/{page:int}/{size:int}")]
        public async Task<PagedAuthorWithBooks> PageAuthorsWithBooksAsync(int page, int size)
        {
            // PagedAuthorWithBooks
            // current page
            // rows per page
            // total pages
            // total count of rows
            // payload

            var FlatData = _context.Authors
                .SelectMany(
                    a => a.BooksAuthors.Select(ab => ab.Book),
                    (a, b) => new
                    {
                        AuthorId = a.Id,
                        AuthorName = a.Name,
                        BookId = b.Id,
                        BookTitle = b.Title
                    }
                )
                .OrderBy(a => a.AuthorId);

            var TotalRows = await FlatData.CountAsync();
            var TotalPages = (int)Math.Ceiling(TotalRows / (double)size);

            var FilteredFlatData = await FlatData
                .Skip((page - 1) * size)
                .Take(size)
                .GroupBy(group => group.AuthorId)
                .ToListAsync();

            var PageData = FilteredFlatData
                .Select(s => new AuthorWithBooks
                {
                    Id = s.Key,
                    Name = s.First().AuthorName,
                    Books = s.Select(b => new Book
                    {
                        Id = b.BookId,
                        Title = b.BookTitle
                    }).ToList()
                })
                .ToList();

            var payload = new PagedAuthorWithBooks
            {
                CurrentPage = page,
                RowsPerPage = size,
                TotalPages = TotalPages,
                TotalRows = TotalRows,
                Data = PageData
            };

            return payload;
        }

        [HttpGet("get-all-authors-with-books")]
        public async Task<List<AuthorWithBooks>> GetAllAuthorsWithBooks()
        {
            return await _context.Authors
                .Include(booksauthors => booksauthors.BooksAuthors)
                .ThenInclude(book => book.Book)
                .Select(s => new AuthorWithBooks
                {
                    Id = s.Id,
                    Name = s.Name,
                    Books = s.BooksAuthors.Select(book => book.Book).ToList()
                })
                .ToListAsync();
        }

        [HttpPost]
        public async Task<AuthorWithBooks> AddAuthorWithBooksAsync(CreateAuthorDto createAuthorDto)
        {
            var author = new Author { Name = createAuthorDto.Name };
            if (createAuthorDto.Id == 0)
            {
                try
                {
                    author = await _authorRepository.AddAuthorWithBooksAsync(createAuthorDto);
                }
                catch (Exception)
                {
                    return new AuthorWithBooks() { };
                }
            }
            else
            {
                author = await _authorRepository.UpdateAuthorWithBooksAsync(createAuthorDto);
            }
            return new AuthorWithBooks
            {
                Id = author!.Id,
                Name = author.Name,
                Books = author!.BooksAuthors.Select(s => s.Book).ToList()
            };
        }

        [HttpGet("get-author-with-books/{id}")]
        public async Task<List<AuthorWithBooks>> GetAuthorWithBooksAsync(int id)
        {
            return await _context.Authors
                .Include(booksauthors => booksauthors.BooksAuthors)
                .ThenInclude(author => author.Book)
                .Where(author => author.Id == id)
                .Select(s => new AuthorWithBooks
                {
                    Id = s.Id,
                    Name = s.Name,
                    Books = s.BooksAuthors.Select(s => s.Book).ToList()
                })
                .ToListAsync();
        }
    }

    public class AuthorWithBooks
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> Books { get; set; }
    }

    public class PagedAuthorWithBooks
    {
        public int CurrentPage { get; set; }
        public int RowsPerPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRows { get; set; }
        public List<AuthorWithBooks> Data { get; set; }
    }
}
