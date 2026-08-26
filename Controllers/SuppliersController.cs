using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using System.Threading.Tasks;

namespace Mini_Erp_Usnig_asp.net.Controllers
{
    [Authorize(Roles = "Admin, Purchases")] // Restrict supplier management to users responsible for purchasing operations or administrative privileges.
    public class SuppliersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public SuppliersController(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

        public async Task<IActionResult> Index()
        {
            return View(await _unitOfWork.Suppliers.GetAllAsync());
        }

        [HttpGet]
        public IActionResult Create() => View(new Supplier());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier model)
        {
            if (ModelState.IsValid)
            {
                await _unitOfWork.Suppliers.AddAsync(model);
                await _unitOfWork.CompleteAsync();
                TempData["SuccessMessage"] = "تمت إضافة المورد بنجاح!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);
            return supplier == null ? NotFound() : View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Supplier model)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Suppliers.Update(model);
                await _unitOfWork.CompleteAsync();
                TempData["SuccessMessage"] = "تم تحديث بيانات المورد!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}