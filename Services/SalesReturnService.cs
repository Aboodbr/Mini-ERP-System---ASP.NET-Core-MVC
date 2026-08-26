using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Services.Interfaces;
using System;
using System.Threading.Tasks;
namespace Mini_Erp_Usnig_asp.net.Services
{
    public class SalesReturnService:ISalesReturnService
    {
        private readonly IUnitOfWork _unitOfWork;
        public SalesReturnService(IUnitOfWork unitOfWork)
        {
            _unitOfWork= unitOfWork;
        }
        public async Task<bool> CreateSalesRetrunAsync(SalesReturn salesReturn)
        {
            decimal TotalAmount = 0;
            foreach (var item in salesReturn.ReturnItems)
            {
                var Product =await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (salesReturn.Status == InvoiceStatus.Approved)
                {
                    if(Product != null)
                    {
                        Product.StockQuantity += item.Quantity;
                        _unitOfWork.Products.Update(Product);
                    }
                }
                item.LineTotal = item.Quantity * item.ReturnPrice;
                TotalAmount += item.LineTotal;
            }
            salesReturn.TotalAmount = TotalAmount;
            salesReturn.InvoiceDate = DateTime.Now;
            await _unitOfWork.SalesReturns.AddAsync(salesReturn);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}
