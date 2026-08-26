using Mini_Erp_Usnig_asp.net.Models;

namespace Mini_Erp_Usnig_asp.net.Services.Interfaces
{
    public interface ISalesReturnService
    {
        Task<bool> CreateSalesRetrunAsync(SalesReturn salesReturn);
    }
}
