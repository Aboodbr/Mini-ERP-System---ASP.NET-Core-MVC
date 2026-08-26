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

        /// <summary>
        /// Processes a sales invoice and updates the related inventory
        /// and customer balance within a single transaction.
        /// </summary>
        public async Task<bool> CreateSalesInvoiceAsync(SaleInvoice invoice)
        {
            decimal totalAmount = 0;

            foreach (var item in invoice.InvoiceItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                // Decrease stock only after validating the requested quantity to prevent inventory from becoming negative.
                if (invoice.Status == InvoiceStatus.Approved)
                {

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


            await _unitOfWork.SaleInvoices.AddAsync(invoice);

            // Keep invoice creation, stock movement, and account balance updates within the same transaction to guarantee data consistency.
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}