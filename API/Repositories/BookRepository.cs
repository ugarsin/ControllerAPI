using api.Controllers;
using api.Data;
using api.Dtos;
using api.Entities;
using api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class BookRepository : Repository<Book>
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        //public async Task<Book> AddBookWithAuthorAsync(CreateBookDto createBookDto)
        //{
        //    var book = new Book() { Title = createBookDto.Title };
        //    _context.Books.Add(book);

        //    var SelectedAuthorIds = createBookDto.Authors;
        //    foreach (var i in SelectedAuthorIds)
        //    {
        //        _context.BooksAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = i });
        //    }

        //    await _context.SaveChangesAsync();
        //    return book;
        //}

        public async Task<Book> UpdateBookWithAuthorsAsync(CreateBookDto createBookDto) 
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var book = await _context.Books.FindAsync(createBookDto.Id);
                if (book != null)
                {
                    book.Title = createBookDto.Title;
                    _context.Books.Update(book);
                    await _context.SaveChangesAsync();
                    var SelectedAuthorIds = createBookDto.AuthorIds.ToList();
                    var OriginalAuthorIds = _context.BooksAuthors.Where(w => w.BookId == book.Id).Select(s => s.AuthorId).ToList();
                    var toAdd = SelectedAuthorIds.Except(OriginalAuthorIds);
                    var toRemove = OriginalAuthorIds.Except(SelectedAuthorIds);
                    foreach (var i in toRemove)
                    {
                        var ba = await _context.BooksAuthors.Where(s => s.AuthorId == i && s.BookId == book.Id).FirstOrDefaultAsync();
                        if (ba != null)
                            _context.BooksAuthors.Remove(ba);
                    }
                    foreach (var i in toAdd)
                    {
                        var ba = await _context.BooksAuthors.Where(s => s.AuthorId == i && s.BookId == book.Id).FirstOrDefaultAsync();
                        if (ba != null)
                        { }
                        else
                            _context.BooksAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = i });
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();  // 👈 commit everything
                    return book;
                }
                else
                    return null!;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();  // 👈 undo everything
                throw;  // bubble up the error
            }
        }

        public async Task<Book> AddBookWithAuthorsAsync(CreateBookDto createBookDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var book = new Book { Title = createBookDto.Title };
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                // Save now so `book.Id` is generated and available for BookAuthor rows
                foreach (var authorId in createBookDto.AuthorIds)
                {
                    _context.BooksAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = authorId });
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();  // 👈 commit everything
                return book;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();  // 👈 undo everything
                throw;  // bubble up the error
            }
        }
    }
}
