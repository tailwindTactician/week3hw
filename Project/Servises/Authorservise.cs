using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Project.Entity;


    public class AuthorService : IAuthorService
    {
        private readonly ApplicationDbContext _context;

        public AuthorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }

        public async Task<Author> CreateAsync(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<Author?> UpdateAsync(int id, Author author)
        {
            var existing = await _context.Authors.FindAsync(id);
            if (existing == null) return null;
            existing.FirstName = author.FirstName;
            existing.LastName = author.LastName;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Authors.FindAsync(id);
            if (existing == null) return false;
            _context.Authors.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
