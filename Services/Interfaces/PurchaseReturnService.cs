using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Services
{
    public class PurchaseReturnService : IPurchaseReturnService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseReturnService(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

        public async Task<bool> CreatePurchaseReturnAsync(PurchaseReturn purchaseReturn)
        {
            decimal totalAmount = 0;
            foreach (var item in purchaseReturn.ReturnItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                // Returned quantities are deducted from inventory to reverse the stock movement created by the original purchase transaction.
                if (purchaseReturn.Status == InvoiceStatus.Approved && product != null)
                {
                    product.StockQuantity -= item.Quantity;
                    _unitOfWork.Products.Update(product);
                }
                item.LineTotal = item.Quantity * item.ReturnPrice;
                totalAmount += item.LineTotal;
            }
            purchaseReturn.TotalAmount = totalAmount;
            purchaseReturn.InvoiceDate = DateTime.Now;

            await _unitOfWork.PurchaseReturn.AddAsync(purchaseReturn);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}