using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Data;

namespace OrderManagementSystem.Controllers
{
    public class OrderManagementSysController : ControllerBase
    {
        public readonly OrderManagementContext _context;
        public OrderManagementSysController(OrderManagementContext context)
        {
            _context = context;
        }
    }
}
