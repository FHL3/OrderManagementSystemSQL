using OrderManagementSystem.Data;

namespace OrderManagementSystem.Controllers
{
    public class OrderManagementSysController
    {
        public readonly OrderManagementContext _context;
        public OrderManagementSysController(OrderManagementContext context)
        {
            _context = context;
        }
    }
}
