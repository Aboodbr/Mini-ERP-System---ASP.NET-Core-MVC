using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Services
{
    public class SalesService : ISalesService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SalesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CreateSalesInvoiceAsync(SaleInvoice invoice)
        {
            decimal totalAmount = 0;

            foreach (var item in invoice.InvoiceItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                // Only deduct stock if invoice is Approved
                if (invoice.Status == InvoiceStatus.Approved)
                {
                    // Check if stock is sufficient
                    if (product == null || product.StockQuantity < item.Quantity)
                        return false;

                    product.StockQuantity -= item.Quantity;
                    _unitOfWork.Products.Update(product);
                }

                item.LineTotal = item.Quantity * item.SellingPrice;
                totalAmount += item.LineTotal;
            }

            invoice.TotalAmount = totalAmount;
            invoice.InvoiceDate = DateTime.Now;

            // Save to memory
            await _unitOfWork.SaleInvoices.AddAsync(invoice);

            // Commit all changes to database
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}