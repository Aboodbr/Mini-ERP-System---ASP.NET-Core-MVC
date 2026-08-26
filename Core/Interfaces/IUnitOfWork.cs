using Mini_Erp_Usnig_asp.net.Models;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using System.Security.AccessControl;

namespace Mini_Erp_Usnig_asp.net.Core.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Customer> Customers { get; }
        IGenericRepository<SaleInvoice> SaleInvoices { get; }
        IGenericRepository<SalesInvoiceItem> SalesInvoicesItem { get; }
        IGenericRepository<SalesReturn> SalesReturns { get; }
        IGenericRepository<SalesReturnItem> SalesReturnsItem { get; }
        IGenericRepository<PurchaseInvoice> PurchaseInvoices { get; }
        IGenericRepository<PurchaseInvoiceItem> PurchaseInvoicesItem { get; }
        IGenericRepository<Supplier> Suppliers { get; }
        IGenericRepository<PurchaseReturn> PurchaseReturn { get; }
        IGenericRepository<PurchaseReturnItem> PurchaseReturnItem { get; }
        IGenericRepository<AuditLog> AuditLogs { get; }
        Task<int> CompleteAsync();
    }
}
