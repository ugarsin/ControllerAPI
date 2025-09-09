using api.Data;
using api.Dtos;
using api.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class AuthorRepository : Repository<Author>
    {
        private readonly AppDbContext _context;

        public AuthorRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Author> UpdateAuthorWithBooksAsync(CreateAuthorDto createAuthorDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var author = await _context.Authors.FindAsync(createAuthorDto.Id);
                if (author != null)
                {
                    author.Name = createAuthorDto.Name;
                    _context.Authors.Update(author);
                    await _context.SaveChangesAsync();
                    var SelectedBookIds = createAuthorDto.BookIds.ToList();
                    var OriginalBookIds = _context.BooksAuthors.Where(w => w.AuthorId == author.Id).Select(s => s.BookId).ToList();
                    var toAdd = SelectedBookIds.Except(OriginalBookIds);
                    var toRemove = OriginalBookIds.Except(SelectedBookIds);
                    foreach (var i in toRemove)
                    {
                        var ba = await _context.BooksAuthors.Where(s => s.AuthorId == author.Id && s.BookId == i).FirstOrDefaultAsync();
                        if (ba != null)
                            _context.BooksAuthors.Remove(ba);
                    }
                    foreach (var i in toAdd)
                    {
                        var ba = await _context.BooksAuthors.Where(s => s.AuthorId == author.Id && s.BookId == i).FirstOrDefaultAsync();
                        if (ba != null)
                        { }
                        else
                            _context.BooksAuthors.Add(new BookAuthor { BookId = i, AuthorId = author.Id });
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();  // 👈 commit everything
                    return author;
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

        public async Task<Author> AddAuthorWithBooksAsync(CreateAuthorDto createAuthorDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var author = new Author { Name = createAuthorDto.Name };
                _context.Authors.Add(author);
                await _context.SaveChangesAsync();
                foreach (var bookId in createAuthorDto.BookIds)
                {
                    _context.BooksAuthors.Add(new BookAuthor { BookId = bookId, AuthorId = author.Id });
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();  // 👈 commit everything
                return author;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();  // 👈 undo everything
                throw;  // bubble up the error
            }
        }
    }
}
