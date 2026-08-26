using Mini_Erp_Usnig_asp.net.Data;
using Mini_Erp_Using_asp.net.Repositories;
using Mini_Erp_Usnig_asp.net.Core.Interfaces;
using Mini_Erp_Usnig_asp.net.Models;
using System.Security.AccessControl;

namespace Mini_Erp_Usnig_asp.net.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IGenericRepository<Category> Categories { get; private set; }
        public IGenericRepository<Product> Products { get; private set; }
        public IGenericRepository<Customer> Customers { get; private set; }
        public  IGenericRepository<SaleInvoice> SaleInvoices { get; private set; }
        public IGenericRepository<SalesInvoiceItem> SalesInvoicesItem { get; private set; }
        public IGenericRepository<SalesReturn> SalesReturns { get; private set; }
        public IGenericRepository<SalesReturnItem> SalesReturnsItem { get; private set; }
        public IGenericRepository<PurchaseInvoice> PurchaseInvoices { get; private set; }
        public IGenericRepository<PurchaseInvoiceItem> PurchaseInvoicesItem { get; private set; }
        public IGenericRepository<Supplier> Suppliers { get; private set; }
        public IGenericRepository<PurchaseReturn> PurchaseReturn { get; private set; }
        public IGenericRepository<PurchaseReturnItem> PurchaseReturnItem { get; private set; }
        public IGenericRepository<AuditLog> AuditLogs {  get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Categories = new GenericRepository<Category>(_context);
            Products = new GenericRepository<Product>(_context);
            Customers = new GenericRepository<Customer>(_context);
            SaleInvoices = new GenericRepository<SaleInvoice>(_context);
            SalesInvoicesItem= new GenericRepository<SalesInvoiceItem>(_context);
            SalesReturns = new GenericRepository<SalesReturn>(_context);
            SalesReturnsItem = new GenericRepository<SalesReturnItem>(_context);
            PurchaseInvoices= new GenericRepository<PurchaseInvoice>(_context);
            PurchaseInvoicesItem = new GenericRepository<PurchaseInvoiceItem>(_context);
            PurchaseReturn=new GenericRepository<PurchaseReturn>(_context);
            PurchaseReturnItem=new GenericRepository<PurchaseReturnItem>(_context);
            Suppliers=new GenericRepository<Supplier>(_context);
            AuditLogs = new GenericRepository<AuditLog>(_context);




        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
        
    }
}
