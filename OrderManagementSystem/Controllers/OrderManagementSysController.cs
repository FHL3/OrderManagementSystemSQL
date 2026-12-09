using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrderManagementSystem.Data;

namespace OrderManagementSystem.Controllers
{
    public class OrderManagementSysController : ControllerBase
    {
        private readonly OrderManagementContext _context;
        public OrderManagementSysController(OrderManagementContext context)
        {
            _context = context;
        }
    }
}
