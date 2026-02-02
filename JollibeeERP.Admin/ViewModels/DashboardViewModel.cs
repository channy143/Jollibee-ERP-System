using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using JollibeeERP.Helpers;
using JollibeeERP.Models;
using JollibeeERP.Services;

namespace JollibeeERP.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly DatabaseContext _context;
        private readonly OrderService _orderService;
        private readonly InventoryService _inventoryService;
        private readonly EmployeeService _employeeService;

        // Statistics
        private decimal _todaySales;
        private int _totalOrders;
        private int _lowStockItems;
        private int _activeEmployees;

        // Collections
        private ObservableCollection<Order> _recentOrders;
        private ObservableCollection<MenuItem> _topSellingItems;
        private ObservableCollection<Ingredient> _lowStockIngredients;

        // Commands
        public ICommand RefreshCommand { get; }
        public ICommand ViewOrderDetailsCommand { get; }

        public DashboardViewModel()
        {
            // Use a dedicated DbContext for the dashboard to avoid sharing a single
            // connection with other windows (e.g. staff dashboard) which can cause
            // "There is already an open DataReader" errors when multiple queries
            // run in parallel.
            _context = new DatabaseContext();
            _inventoryService = new InventoryService(_context);
            _orderService = new OrderService(_context, _inventoryService);
            _employeeService = new EmployeeService(_context);

            _recentOrders = new ObservableCollection<Order>();
            _topSellingItems = new ObservableCollection<MenuItem>();
            _lowStockIngredients = new ObservableCollection<Ingredient>();

            RefreshCommand = new RelayCommand(async _ => await LoadDashboardDataAsync());
            ViewOrderDetailsCommand = new RelayCommand(ViewOrderDetails);

            _ = LoadDashboardDataAsync();
        }

        // Properties
        public decimal TodaySales
        {
            get => _todaySales;
            set => SetProperty(ref _todaySales, value);
        }

        public int TotalOrders
        {
            get => _totalOrders;
            set => SetProperty(ref _totalOrders, value);
        }

        public int LowStockItems
        {
            get => _lowStockItems;
            set => SetProperty(ref _lowStockItems, value);
        }

        public int ActiveEmployees
        {
            get => _activeEmployees;
            set => SetProperty(ref _activeEmployees, value);
        }

        public ObservableCollection<Order> RecentOrders
        {
            get => _recentOrders;
            set => SetProperty(ref _recentOrders, value);
        }

        public ObservableCollection<MenuItem> TopSellingItems
        {
            get => _topSellingItems;
            set => SetProperty(ref _topSellingItems, value);
        }

        public ObservableCollection<Ingredient> LowStockIngredients
        {
            get => _lowStockIngredients;
            set => SetProperty(ref _lowStockIngredients, value);
        }

        // Methods
        private async Task LoadDashboardDataAsync()
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                // Load statistics
                var stats = await _orderService.GetSalesStatisticsAsync(today, tomorrow);
                TodaySales = stats["TotalSales"];
                TotalOrders = (int)stats["TotalOrders"];

                // Load low stock items
                var lowStock = await _inventoryService.GetLowStockIngredientsAsync();
                LowStockItems = lowStock.Count;
                LowStockIngredients.Clear();
                foreach (var item in lowStock)
                {
                    LowStockIngredients.Add(item);
                }

                // Load active employees
                ActiveEmployees = await _employeeService.GetActiveEmployeeCountAsync();

                // Load recent orders
                var orders = await _orderService.GetOrdersAsync(today, tomorrow);
                RecentOrders.Clear();
                foreach (var order in orders)
                {
                    if (RecentOrders.Count < 5) // Limit to 5
                        RecentOrders.Add(order);
                }

                // Load top selling items (simplified - would need more complex query)
                var menuItems = await _inventoryService.GetAllMenuItemsAsync();
                TopSellingItems.Clear();
                foreach (var item in menuItems)
                {
                    if (TopSellingItems.Count < 5) // Limit to 5
                        TopSellingItems.Add(item);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ViewOrderDetails(object? parameter)
        {
            if (parameter is Order order)
            {
                System.Windows.MessageBox.Show(
                    $"Order: {order.OrderNumber}\nCustomer: {order.CustomerName}\nTotal: ₱{order.Total:N2}\nStatus: {order.Status}",
                    "Order Details",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
        }
    }
}
