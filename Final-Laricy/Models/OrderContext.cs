using Microsoft.EntityFrameworkCore;

namespace Final_Laricy.Models
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options) : base(options)
        {
        }

        public DbSet<ComputerOrder> ComputerOrders { get; set; }
    }
}
