using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Project.Entity;


    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.Book)
                .ThenInclude(b => b.Author)
                .Include(o => o.Book)
                .ThenInclude(b => b.Category)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Book)
                .ThenInclude(b => b.Author)
                .Include(o => o.Book)
                .ThenInclude(b => b.Category)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order> CreateAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> UpdateAsync(int id, Order order)
        {
            var existing = await _context.Orders.FindAsync(id);
            if (existing == null) return null;
            existing.Phone = order.Phone;
            existing.BookId = order.BookId;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Orders.FindAsync(id);
            if (existing == null) return false;
            _context.Orders.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }

