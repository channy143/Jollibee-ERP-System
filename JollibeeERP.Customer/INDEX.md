# 📚 Jollibee ERP System - Complete Index

## 🎯 Start Here

| Document | Purpose | Time to Read |
|----------|---------|--------------|
| **QUICK_START.md** | Get running in 5 minutes | 5 min |
| **README.md** | Full feature overview | 15 min |
| **SETUP_GUIDE.md** | Detailed installation | 20 min |
| **PROJECT_SUMMARY.md** | Technical deep dive | 10 min |

## 📁 Project Files

### 🔧 Configuration
- `JollibeeERP.csproj` - Project configuration & NuGet packages
- `App.xaml` - Application resources & startup
- `App.xaml.cs` - Application initialization

### 🗄️ Database
- `Database/InitializeDatabase.sql` - Complete schema + sample data

### 📦 Models (Entity Classes)
```
Models/
├── User.cs                    # Authentication & users
├── Employee.cs                # Employee information
├── Ingredient.cs              # Inventory ingredients
├── Recipe.cs                  # Recipe definitions
├── MenuItem.cs                # Menu items
├── Order.cs                   # Customer orders
├── OrderItem.cs               # Order line items
├── InventoryTransaction.cs    # Audit trail
├── Attendance.cs              # Employee attendance
├── Schedule.cs                # Employee schedules
├── Payroll.cs                 # Salary processing
├── CustomerFeedback.cs        # Customer feedback
└── LoyaltyMember.cs           # Loyalty program
```

### 🎯 ViewModels (MVVM)
```
ViewModels/
├── BaseViewModel.cs           # Base class with INotifyPropertyChanged
└── DashboardViewModel.cs      # Dashboard statistics & data
```

### 🖼️ Views (UI)
```
Views/
├── StartupWindow.xaml         # Portal selection screen
├── Admin/
│   ├── AdminLoginWindow.xaml  # Secure login
│   ├── MainDashboardWindow.xaml # Main admin interface
│   └── DashboardView.xaml     # Dashboard content
└── Customer/
    └── UserPortalWindow.xaml  # Customer interface
```

### ⚙️ Services (Business Logic)
```
Services/
├── DatabaseContext.cs         # EF Core database context
├── AuthenticationService.cs   # Login, logout, sessions
├── OrderService.cs            # Order processing
├── InventoryService.cs        # Inventory management
├── EmployeeService.cs         # HR management
└── PayrollService.cs          # Salary computation
```

### 🛠️ Helpers (Utilities)
```
Helpers/
├── RelayCommand.cs            # ICommand implementation
├── PasswordHasher.cs          # BCrypt hashing
├── CurrencyConverter.cs       # ₱ formatting
└── DateTimeConverter.cs       # Date formatting
```

### 🎨 Resources (Styling)
```
Resources/Styles/
├── Colors.xaml                # Jollibee color palette
├── Buttons.xaml               # Button styles
├── TextBoxes.xaml             # Input controls
├── DataGrids.xaml             # Table styling
└── Cards.xaml                 # Card layouts
```

## 🔑 Key Concepts

### Authentication Flow
```
StartupWindow
    ↓
AdminLoginWindow (Admin Portal)
    ↓
AuthenticationService.LoginAsync()
    ↓
Role Validation (Reject customer)
    ↓
MainDashboardWindow
```

### Customer Flow
```
StartupWindow
    ↓
UserPortalWindow (No Login)
    ↓
Direct Access to Features
```

### Order Processing Flow
```
POS/Kiosk
    ↓
OrderService.CreateOrderAsync()
    ↓
Check Ingredient Availability
    ↓
Create Order + Order Items
    ↓
Deduct Ingredients (InventoryService)
    ↓
Log Transaction (InventoryTransaction)
```

### Inventory Management (3-Tier)
```
Tier 1: Ingredients
    ↓
Tier 2: Recipes (Ingredient combinations)
    ↓
Tier 3: Menu Items (Linked to recipes)
```

## 📊 Database Schema

### Core Tables
1. **users** - Authentication (4 roles)
2. **employees** - Staff information
3. **ingredients** - Inventory items
4. **recipes** - Food recipes
5. **recipe_ingredients** - Recipe composition
6. **menu_items** - Sellable items
7. **orders** - Customer orders
8. **order_items** - Order details
9. **inventory_transactions** - Audit log
10. **attendance** - Time tracking
11. **schedules** - Shift planning
12. **payroll** - Salary records
13. **customer_feedback** - Reviews
14. **loyalty_members** - Rewards program

### Relationships
- User → Employee (1:1)
- Recipe → RecipeIngredients → Ingredients (M:N)
- MenuItem → Recipe (M:1)
- Order → OrderItems → MenuItems (1:M:M)
- Employee → Attendance (1:M)
- Employee → Schedules (1:M)
- Employee → Payroll (1:M)

## 🎨 Design System

### Colors
- **Primary**: #DC2626 (Jollibee Red)
- **Accent**: #F97316 (Orange), #FACC15 (Yellow)
- **Status**: Green (success), Orange (warning), Red (error)

### Typography
- **Font**: Segoe UI
- **Sizes**: 12-48px
- **Weights**: Regular, SemiBold, Bold

### Components
- Cards with shadows
- Rounded corners (8-12px)
- Hover effects (scale 1.02-1.05)
- Smooth transitions (0.3s)

## 🔐 Security

### Password Hashing
```csharp
PasswordHasher.HashPassword("admin123")
// Returns: $2a$12$LQv3c1yqBWVHxkd0LHAkCO...
```

### Role Validation
```csharp
if (user.Role == "customer") {
    // REJECT from admin portal
    ShowError("Customer accounts not permitted");
}
```

### Session Management
```csharp
// 30-minute timeout
if (DateTime.Now - _lastActivity > TimeSpan.FromMinutes(30)) {
    Logout();
}
```

## 📦 NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| BCrypt.Net-Next | 4.0.3 | Password hashing |
| LiveCharts.Wpf | 0.9.7 | Charts |
| MaterialDesignThemes | 4.9.0 | UI framework |
| EntityFrameworkCore | 6.0.25 | ORM |
| MySql.EntityFrameworkCore | 6.0.16 | MySQL provider |
| Newtonsoft.Json | 13.0.3 | JSON |

## 🎯 Module Status

| Module | Backend | UI | Status |
|--------|---------|----|----|
| Authentication | ✅ | ✅ | Complete |
| Dashboard | ✅ | ✅ | Complete |
| Order Management | ✅ | ⚠️ | Service ready |
| Inventory | ✅ | ⚠️ | Service ready |
| Sales & Reports | ✅ | ⚠️ | Service ready |
| HR Management | ✅ | ⚠️ | Service ready |
| Payroll | ✅ | ⚠️ | Service ready |
| Customer Feedback | ✅ | ⚠️ | Service ready |
| POS System | ✅ | ⚠️ | Service ready |
| Kiosk | ✅ | ⚠️ | Service ready |

**Legend**: ✅ Complete | ⚠️ Framework ready, UI needed

## 🔧 Common Tasks

### Add New View
1. Create XAML in `Views/Admin/`
2. Create ViewModel in `ViewModels/`
3. Add navigation in `MainDashboardWindow.xaml.cs`

### Add New Model
1. Create class in `Models/`
2. Add DbSet in `DatabaseContext.cs`
3. Add to SQL schema
4. Run migration

### Add New Service
1. Create class in `Services/`
2. Inject `DatabaseContext`
3. Implement business logic
4. Use in ViewModel

### Modify Styling
1. Edit `Resources/Styles/*.xaml`
2. Changes apply application-wide

## 📞 Troubleshooting Index

| Issue | Solution | Document |
|-------|----------|----------|
| Database connection | Start XAMPP MySQL | SETUP_GUIDE.md |
| Login fails | Check credentials | QUICK_START.md |
| Build errors | Run `dotnet restore` | SETUP_GUIDE.md |
| Missing packages | Restore NuGet | SETUP_GUIDE.md |
| Port conflicts | Change MySQL port | SETUP_GUIDE.md |

## 🎓 Learning Path

### Beginner
1. Read QUICK_START.md
2. Run the application
3. Test both portals
4. Explore dashboard

### Intermediate
1. Read README.md
2. Review database schema
3. Understand MVVM pattern
4. Explore service layer

### Advanced
1. Read PROJECT_SUMMARY.md
2. Study architecture
3. Review all code files
4. Implement new modules

## 📈 Development Roadmap

### Phase 1: Foundation ✅
- Project structure
- Database schema
- Services layer
- Authentication
- Basic UI

### Phase 2: Core Modules (Next)
- Order management UI
- Inventory management UI
- Sales reports UI
- HR management UI

### Phase 3: Advanced Features
- Charts & analytics
- Printing functionality
- Export capabilities
- Advanced reporting

### Phase 4: Polish
- Error handling
- Validation
- Testing
- Documentation

## 🎉 Quick Reference

### Default Credentials
```
Username: admin
Password: admin123
```

### Database Connection
```
Server: localhost
Database: jollibee_erp
Username: root
Password: (empty)
```

### Run Commands
```powershell
dotnet restore    # Restore packages
dotnet build      # Build project
dotnet run        # Run application
```

### File Locations
```
Database: Database/InitializeDatabase.sql
Docs: *.md files in root
Code: Models/, Services/, Views/
Styles: Resources/Styles/
```

## 📚 Documentation Map

```
📄 INDEX.md (You are here)
    ├── 📄 QUICK_START.md → Fast setup
    ├── 📄 README.md → Features & overview
    ├── 📄 SETUP_GUIDE.md → Detailed installation
    └── 📄 PROJECT_SUMMARY.md → Technical details
```

## 🎯 Next Actions

1. ✅ Read QUICK_START.md
2. ✅ Setup database
3. ✅ Run application
4. ✅ Test login
5. ✅ Explore features
6. 📝 Implement remaining UI views
7. 🧪 Add tests
8. 🚀 Deploy

---

**Welcome to the Jollibee ERP System!** 🍔

*Choose your path:*
- **New user?** → Start with QUICK_START.md
- **Developer?** → Read PROJECT_SUMMARY.md
- **Installing?** → Follow SETUP_GUIDE.md
- **Exploring?** → Check README.md

**Happy coding!** 🎉
