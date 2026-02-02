using JollibeeERP.Services;

namespace JollibeeERP
{
    /// <summary>
    /// Centralized service provider for dependency management
    /// </summary>
    public static class ServiceProvider
    {
        private static DatabaseContext? _context;
        
        /// <summary>
        /// Get or create the database context (singleton)
        /// </summary>
        public static DatabaseContext GetContext()
        {
            if (_context == null)
                _context = new DatabaseContext();
            return _context;
        }
        
        /// <summary>
        /// Get OrderService instance
        /// </summary>
        public static OrderService GetOrderService()
        {
            var context = GetContext();
            var inventoryService = new InventoryService(context);
            return new OrderService(context, inventoryService);
        }
        
        /// <summary>
        /// Get InventoryService instance
        /// </summary>
        public static InventoryService GetInventoryService()
        {
            return new InventoryService(GetContext());
        }
        
        /// <summary>
        /// Get EmployeeService instance
        /// </summary>
        public static EmployeeService GetEmployeeService()
        {
            return new EmployeeService(GetContext());
        }
        
        /// <summary>
        /// Get PayrollService instance
        /// </summary>
        public static PayrollService GetPayrollService()
        {
            return new PayrollService(GetContext());
        }
        
        /// <summary>
        /// Get SalesService instance
        /// </summary>
        public static SalesService GetSalesService()
        {
            return new SalesService(GetContext());
        }
        
        /// <summary>
        /// Get CustomerService instance
        /// </summary>
        public static CustomerService GetCustomerService()
        {
            return new CustomerService(GetContext());
        }
        
        /// <summary>
        /// Get KioskService instance
        /// </summary>
        public static KioskService GetKioskService()
        {
            return new KioskService(GetContext());
        }
        
        /// <summary>
        /// Get RecipeService instance
        /// </summary>
        public static RecipeService GetRecipeService()
        {
            return new RecipeService(GetContext());
        }
        
        /// <summary>
        /// Get AuthenticationService instance
        /// </summary>
        public static AuthenticationService GetAuthenticationService()
        {
            return new AuthenticationService(GetContext());
        }
        
        /// <summary>
        /// Get LeaveService instance
        /// </summary>
        public static LeaveService GetLeaveService()
        {
            return new LeaveService(GetContext());
        }
        
        /// <summary>
        /// Dispose the database context (call on application exit)
        /// </summary>
        public static void Dispose()
        {
            _context?.Dispose();
            _context = null;
        }
    }
}
