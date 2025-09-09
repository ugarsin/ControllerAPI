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
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly BookRepository _bookRespository;

        public BooksController(
            AppDbContext context,
            BookRepository bookRespository
        )
        {
            _context = context;
            _bookRespository = bookRespository;
        }

        [HttpGet]
        public async Task<List<Book>> GetAllBooksAsync()
        {
            var books = await _bookRespository.GetAllAsync();
            books = books.OrderBy(books => books.Title).ToList();
            return books;
        }

        [HttpGet("get-all-books-with-authors")]
        public async Task<List<BookWithAuthors>> GetBooksWithAuthorsAsync()
        {
            return await _context.Books
                .Include(booksauthors => booksauthors.BooksAuthors)
                .ThenInclude(author => author.Author)
                .Select(s => new BookWithAuthors
                {
                    Id = s.Id,
                    Title = s.Title,
                    Authors = s.BooksAuthors.Select(s => s.Author).ToList()
                })
                .ToListAsync();
        }

        [HttpGet("get-book-with-authors/{id}")]
        public async Task<List<BookWithAuthors>> GetBooksByIdWithAuthorsAsync(int id)
        {
            return await _context.Books
                .Include(booksauthors => booksauthors.BooksAuthors)
                .ThenInclude(author => author.Author)
                .Where(book => book.Id == id)
                .Select(s => new BookWithAuthors
                {
                    Id = s.Id,
                    Title = s.Title,
                    Authors = s.BooksAuthors.Select(s => s.Author).ToList()
                })
                .ToListAsync();
        }

        [HttpPost]
        public async Task<BookWithAuthors> AddBookWithAuthorAsync(CreateBookDto createBookDto) 
        {
            var book = new Book { Title = createBookDto.Title };
            if (createBookDto.Id == 0)
            {
                try
                {
                    book = await _bookRespository.AddBookWithAuthorsAsync(createBookDto);
                }
                catch (Exception)
                {
                    return new BookWithAuthors() { };
                }
            }
            else
            {
                book = await _bookRespository.UpdateBookWithAuthorsAsync(createBookDto);
            }   
            return new BookWithAuthors
            {
                Id = book.Id,
                Title = book.Title,
                Authors = book!.BooksAuthors.Select(s => s.Author).ToList()
            };
        }

        [HttpGet("get-paged-books-with-authors/{page:int}/{size:int}")]
        public async Task<PagedBookWithAuthors> PageBooksWithAuthorsAsync(int page, int size)
        {
            // PagedAuthorWithBooks
            // current page
            // rows per page
            // total pages
            // total count of rows
            // payload

            var FlatData = _context.Books
                .SelectMany(
                    a => a.BooksAuthors.Select(ab => ab.Author),
                    (a, b) => new
                    {
                        BookId = a.Id,
                        BookTitle = a.Title,
                        AuthorId = b.Id,
                        AuthorName = b.Name
                    }
                )
                .OrderBy(a => a.BookId);

            var TotalRows = await FlatData.CountAsync();
            var TotalPages = (int)Math.Ceiling(TotalRows / (double)size);

            var FilteredFlatData = await FlatData
                .Skip((page - 1) * size)
                .Take(size)
                .GroupBy(group => group.BookId)
                .ToListAsync();

            var PageData = FilteredFlatData
                .Select(s => new BookWithAuthors
                {
                    Id = s.Key,
                    Title = s.First().BookTitle,
                    Authors = s.Select(b => new Author
                    {
                        Id = b.AuthorId,
                        Name = b.AuthorName
                    }).ToList()
                })
                .ToList();

            var payload = new PagedBookWithAuthors
            {
                CurrentPage = page,
                RowsPerPage = size,
                TotalPages = TotalPages,
                TotalRows = TotalRows,
                Data = PageData
            };

            return payload;
        }
    }

    public class PagedBookWithAuthors
    {
        public int CurrentPage { get; set; }
        public int RowsPerPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRows { get; set; }
        public List<BookWithAuthors> Data { get; set; }
    }

    public class BookWithAuthors
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<Author> Authors { get; set; }
    }
}
