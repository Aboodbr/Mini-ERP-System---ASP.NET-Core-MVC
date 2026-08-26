using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore; 
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mini_Erp_Usnig_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Storekeeper")]
    public class AuditLogsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager; // إضافة مدير المستخدمين

        public AuditLogsController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? productId, int page = 1)
        {
            int pageSize = 5;

          
            ViewBag.UsersDict = await _userManager.Users.ToDictionaryAsync(u => u.Id, u => u.UserName);

            var products = await _unitOfWork.Products.GetAllAsync();
            ViewBag.Products = new SelectList(products, "Id", "Name");
            ViewBag.CurrentProductId = productId;

            var logs = await _unitOfWork.AuditLogs.GetAllAsync();
            var query = logs.AsQueryable();

            if (productId.HasValue)
            {
                query = query.Where(l => l.TableName == "Products" &&
                                        (l.PrimaryKey.Contains($"\"Id\":{productId}") ||
                                         l.PrimaryKey.Contains($"\"Id\": {productId}")));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            ViewBag.TotalPages = totalPages == 0 ? 1 : totalPages;
            ViewBag.CurrentPage = page;

            var pagedLogs = query.OrderByDescending(l => l.DateTime)
                                 .Skip((page - 1) * pageSize)
                                 .Take(pageSize)
                                 .ToList();

            return View(pagedLogs);
        }
    }
}