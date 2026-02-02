# 🍔 Jollibee ERP - Admin Portal

This is the standalone Admin Portal application for the Jollibee ERP system. It provides secure access to administrative and management features.

## 📋 Table of Contents

- [Features](#features)
- [System Requirements](#system-requirements)
- [Installation](#installation)
- [Database Setup](#database-setup)
- [Running the Application](#running-the-application)
- [User Credentials](#user-credentials)
- [Application Structure](#application-structure)
- [Modules](#modules)
- [Technologies Used](#technologies-used)

## ✨ Features

### Admin Portal Features (Login Required)

- **Secure Authentication**: Admin, Manager, and Staff roles only
- **Session Management**: 30-minute timeout with activity tracking
- **Role-Based Access Control**: Different permissions for different roles
- **Dashboard Analytics**: Real-time statistics and charts
- **Order Management**: Create, track, and manage customer orders
- **Inventory Control**: 3-tier inventory system (Ingredients, Recipes, Menu Items)
- **Sales Reporting**: Comprehensive analytics and reports
- **Human Resources**: Employee management and scheduling
- **Payroll System**: Automated salary computation
- **POS System**: Point of sale for cashiers
- **Customer Engagement**: Feedback and loyalty program management

### 10 Main Modules

1. **Dashboard** - Real-time statistics and charts
2. **Order Management** - Create, track, and manage orders
3. **Inventory Management** - 3-tier system (Ingredients, Recipes, Menu Items)
4. **Sales & Reporting** - Analytics and reports
5. **Human Resources** - Employee management
6. **Payroll System** - Automated salary computation
7. **Customer Engagement** - Feedback and loyalty programs
8. **POS System** - Point of sale for cashiers
9. **Admin Kiosk** - Kiosk management and settings
10. **Scheduling & Attendance** - Employee time tracking

## 💻 System Requirements

- **Operating System**: Windows 10/11
- **Framework**: .NET 6.0 or later
- **Database**: MySQL 5.7+ (via XAMPP)
- **RAM**: 4GB minimum (8GB recommended)
- **Storage**: 500MB free space
- **Display**: 1366x768 minimum (1920x1080 recommended)

## 📦 Installation

### 1. Install Prerequisites

#### Install .NET 6.0 SDK
Download from: https://dotnet.microsoft.com/download/dotnet/6.0

#### Install XAMPP
Download from: https://www.apachefriends.org/download.html

### 2. Clone or Download the Project

```bash
git clone <repository-url>
cd JollibeeERP.WPF
```

### 3. Restore NuGet Packages

```bash
dotnet restore
```

## 🗄️ Database Setup

### Step 1: Start XAMPP

1. Open XAMPP Control Panel
2. Start **Apache** and **MySQL** services

### Step 2: Create Database

1. Open your browser and go to: `http://localhost/phpmyadmin`
2. Click on "SQL" tab
3. Copy the entire content from `Database/InitializeDatabase.sql`
4. Paste and click "Go"

The script will:
- Create `jollibee_erp` database
- Create all required tables
- Insert sample data including:
  - 3 users (admin, manager, staff)
  - 3 employees
  - 8 ingredients
  - 4 recipes
  - 7 menu items
  - 3 sample orders
  - 3 loyalty members

### Step 3: Verify Database Connection

The connection string is configured in `Services/DatabaseContext.cs`:

```csharp
Server=localhost;Database=jollibee_erp;Uid=root;Pwd=;
```

**Default XAMPP MySQL credentials:**
- Host: localhost
- Username: root
- Password: (empty)
- Port: 3306

If you changed MySQL credentials, update the connection string accordingly.

## 🚀 Running the Application

### Option 1: Visual Studio

1. Open `JollibeeERP.csproj` in Visual Studio 2022
2. Press `F5` or click "Start"

### Option 2: Command Line

```bash
dotnet build
dotnet run
```

### Option 3: Published Executable

```bash
dotnet publish -c Release -r win-x64 --self-contained
```

The executable will be in: `bin/Release/net6.0-windows/win-x64/publish/`

## 🔐 User Credentials

### Admin Portal Login

| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Administrator |
| manager1 | admin123 | Manager |
| staff1 | admin123 | Staff |

**Note:** Customer accounts CANNOT access the admin portal. They will receive an error message directing them to the customer portal.

### Password Hashing

All passwords are hashed using BCrypt with salt rounds of 12. The sample password `admin123` is pre-hashed in the database.

## 📁 Application Structure

```
JollibeeERP.WPF/
│
├── Models/                    # Entity classes
│   ├── User.cs
│   ├── Employee.cs
│   ├── Ingredient.cs
│   ├── Recipe.cs
│   ├── MenuItem.cs
│   ├── Order.cs
│   └── ...
│
├── ViewModels/                # MVVM ViewModels
│   ├── BaseViewModel.cs
│   ├── LoginViewModel.cs
│   ├── DashboardViewModel.cs
│   └── ...
│
├── Views/
│   ├── Admin/                 # Admin portal views
│   │   ├── AdminLoginWindow.xaml
│   │   ├── MainDashboardWindow.xaml
│   │   └── ...
│   │
│   └── Customer/              # Customer portal views
│       ├── UserPortalWindow.xaml
│       ├── POSView.xaml
│       └── ...
│
├── Services/                  # Business logic
│   ├── DatabaseContext.cs
│   ├── AuthenticationService.cs
│   ├── OrderService.cs
│   ├── InventoryService.cs
│   └── ...
│
├── Helpers/
│   ├── RelayCommand.cs
│   ├── PasswordHasher.cs
│   └── ...
│
├── Resources/Styles/          # XAML styling
│   ├── Colors.xaml
│   ├── Buttons.xaml
│   ├── TextBoxes.xaml
│   └── ...
│
└── Database/
    └── InitializeDatabase.sql
```

## 📊 Modules

### 1. Dashboard
- Today's sales statistics
- Total orders count
- Low stock alerts
- Active employees count
- Weekly sales chart
- Recent orders list
- Top selling items

### 2. Order Management
- Create new orders
- Update order status (Pending → In Progress → Completed)
- Search and filter orders
- View order details
- Print receipts
- Export to CSV/Excel
- **Automatic ingredient deduction** when order is placed

### 3. Inventory Management (3-Tier System)

#### Tab 1: Ingredients
- Add/edit/delete ingredients
- Stock quantity tracking
- Cost per unit management
- Reorder point alerts
- Low stock notifications
- Total inventory value calculation

#### Tab 2: Recipes
- Create recipes with ingredient lists
- Specify quantity needed per ingredient
- Recipe costing calculation
- Availability check based on ingredients

#### Tab 3: Menu Items
- Link menu items to recipes
- Set selling price and category
- Availability toggle
- Profit margin calculation

**Automatic Deduction Logic:**
- Check ingredient availability before order confirmation
- Deduct ingredients from stock based on recipe when order is placed
- Log all transactions in `inventory_transactions` table
- Alert when ingredients are insufficient

### 4. Sales & Reporting
- Sales summary (daily/weekly/monthly)
- Revenue trend charts (line, bar, pie)
- Category-wise sales breakdown
- Top selling items report
- Payment method analysis
- Date range filter
- Export to PDF/Excel

### 5. Human Resources

#### Tab 1: Employees
- Add/edit/delete employees
- Employee details management
- Search and filter
- Export employee list

#### Tab 2: Attendance
- Time in/out tracking
- Hours worked calculation
- Status (Present, Late, Absent, On Leave)
- Date filter
- Export attendance data

#### Tab 3: Scheduling
- Create employee schedules
- Shift management (start/end time)
- Branch assignment
- Conflict detection
- Calendar view

### 6. Payroll System
- Automated salary computation
- **Formula**: Net Pay = Basic Salary + (Basic × 0.15) - (Basic × 0.12)
  - Benefits: 15% of basic salary
  - Deductions: 12% of basic salary (SSS, PhilHealth, Pag-IBIG, Tax)
- Payroll period selection
- Payslip generation
- Print/export functionality

### 7. Customer Engagement
- **Feedback**: Submit complaints/suggestions/compliments with rating
- **Loyalty Program**: Member registration, points tracking, tier system
- **Promotions**: Create/edit promotions, discount management

### 8. POS (Point of Sale)
- Menu item grid with category filters
- Shopping cart management
- Quantity adjustment
- Customer name input
- Order type (Dine-in/Take-out/Delivery)
- Payment methods (Cash/Card/GCash/E-Wallet)
- Cash change calculation
- Receipt printing
- Real-time inventory update

### 9. Self-Service Kiosk
- Touch-optimized interface (large buttons min 60x60px)
- Category-based browsing
- Visual menu items with images
- Shopping cart with quantity controls
- Dining option selection
- Payment method selection
- Order number display
- Confirmation screen
- Auto-reset after completion

### 10. Scheduling & Attendance
- Employee schedule management
- Time tracking
- Attendance reports

## 🎨 Design System

### Color Scheme (Jollibee Brand)

- **Primary Red**: #DC2626
- **Primary Red Dark**: #B91C1C
- **Primary Red Darker**: #991B1B
- **Accent Orange**: #F97316
- **Accent Yellow**: #FACC15
- **Success Green**: #16A34A
- **Error Red**: #DC2626

### Typography

- **Font Family**: Segoe UI (fallback: Inter, Roboto)
- **Heading 1**: 42px Bold
- **Heading 2**: 32px Bold
- **Heading 3**: 24px Semibold
- **Body**: 14-16px Regular
- **Small**: 12px Regular

### UI Components

- **Border Radius**: 8-12px for cards, 4-8px for buttons
- **Shadows**: Subtle drop shadows (Opacity 0.1-0.2, BlurRadius 10-20)
- **Hover Effects**: Scale transform (1.02-1.05), shadow increase
- **Transitions**: 0.3s ease for all animations

## 🛠️ Technologies Used

- **Frontend**: WPF (Windows Presentation Foundation) with XAML
- **Backend**: C# .NET 6.0
- **Database**: MySQL 8.0
- **ORM**: Entity Framework Core 6.0
- **UI Framework**: Material Design In XAML
- **Charts**: LiveCharts.Wpf
- **Password Hashing**: BCrypt.Net-Next
- **Architecture**: MVVM (Model-View-ViewModel)

## 🔒 Security Features

- BCrypt password hashing with salt rounds of 12
- Parameterized queries (Entity Framework handles this)
- Role-based access control
- Session timeout (30 minutes)
- Audit trail for critical operations
- Customer role explicitly rejected from admin portal

## 📝 Key Implementation Notes

1. **Role Separation**: User portal has NO login requirement, Admin portal REJECTS customer role
2. **Ingredient Deduction**: Auto-check availability and deduct on order placement
3. **Payroll Formula**: Net Pay = Basic + (Basic × 0.15) - (Basic × 0.12)
4. **Session Management**: 30-minute timeout with activity tracking
5. **Async Operations**: All database operations use async/await
6. **Input Validation**: Comprehensive validation on all forms
7. **Error Handling**: User-friendly error messages

## 🐛 Troubleshooting

### Database Connection Error

**Error**: "Database connection failed"

**Solution**:
1. Ensure XAMPP MySQL is running
2. Verify database name is `jollibee_erp`
3. Check connection string in `DatabaseContext.cs`
4. Ensure port 3306 is not blocked

### Login Issues

**Error**: "Invalid username or password"

**Solution**:
1. Verify database has sample users
2. Use credentials: username=`admin`, password=`admin123`
3. Check if user status is 'active'

### Customer Role Access Denied

**Error**: "Customer accounts are not permitted to access the admin portal"

**Solution**:
This is intentional. Customer accounts should use the Customer Portal, not Admin Portal.

## 📞 Support

For issues or questions:
- Check the troubleshooting section
- Review the database initialization script
- Verify all prerequisites are installed

## 📄 License

© 2024 Jollibee Foods Corporation. All rights reserved.

## 🎯 Future Enhancements

- Multi-branch support
- Real-time notifications
- Mobile app integration
- Advanced analytics dashboard
- Supplier management
- Purchase order system
- Barcode scanning
- Kitchen display system
- Delivery tracking integration

---

**Built with ❤️ for Jollibee Foods Corporation**
