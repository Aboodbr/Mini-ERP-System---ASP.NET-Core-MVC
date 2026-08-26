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

        /// <summary>
        /// Processes a purchase invoice and updates the related inventory
        /// and product cost within a single transaction.
        /// </summary>
        public async Task<bool> CreatePurchaseInvoiceAsync(PurchaseInvoice invoice)
        {
            decimal totalAmount = 0;

            foreach (var item in invoice.InvoiceItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                // A completed purchase increases inventory quantity. These operations must remain atomic.
                if (invoice.Status == InvoiceStatus.Approved)
                {
                    if (product != null)
                    {

                        product.StockQuantity += item.Quantity;

                        // Update the product cost to reflect the latest acquisition price.
                        product.CostPrice = item.CostPrice;

                        _unitOfWork.Products.Update(product);
                    }
                }


                item.LineTotal = item.Quantity * item.CostPrice;
                totalAmount += item.LineTotal;
            }


            invoice.TotalAmount = totalAmount;
            invoice.InvoiceDate = DateTime.Now;


            await _unitOfWork.PurchaseInvoices.AddAsync(invoice);

            // Execute the inventory update and invoice creation within the same transaction to prevent partial business operations.
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}