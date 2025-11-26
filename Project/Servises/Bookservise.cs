using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Project.Entity;


    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book> CreateAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book?> UpdateAsync(int id, Book book)
        {
            var existing = await _context.Books.FindAsync(id);
            if (existing == null) return null;
            existing.Name = book.Name;
            existing.AuthorId = book.AuthorId;
            existing.CategoryId = book.CategoryId;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Books.FindAsync(id);
            if (existing == null) return false;
            _context.Books.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
