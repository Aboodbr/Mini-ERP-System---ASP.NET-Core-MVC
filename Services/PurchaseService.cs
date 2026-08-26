using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CreatePurchaseInvoiceAsync(PurchaseInvoice invoice)
        {
            decimal totalAmount = 0;

            foreach (var item in invoice.InvoiceItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                // Senior Business Rule: Only increase stock if invoice is Approved
                if (invoice.Status == InvoiceStatus.Approved)
                {
                    if (product != null)
                    {
                        // 1. Increase the stock quantity
                        product.StockQuantity += item.Quantity;

                        // 2. Update the product's cost price to the latest purchase price (Pro ERP trick)
                        product.CostPrice = item.CostPrice;

                        _unitOfWork.Products.Update(product);
                    }
                }

                // Calculate line total (Quantity * CostPrice)
                item.LineTotal = item.Quantity * item.CostPrice;
                totalAmount += item.LineTotal;
            }

            // Update header info
            invoice.TotalAmount = totalAmount;
            invoice.InvoiceDate = DateTime.Now;

            // Save to memory
            await _unitOfWork.PurchaseInvoices.AddAsync(invoice);

            // Commit all changes to database in a single transaction
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}