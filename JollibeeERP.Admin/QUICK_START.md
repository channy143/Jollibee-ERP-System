# ⚡ Quick Start Guide - Jollibee ERP System

## 🚀 5-Minute Setup

### Step 1: Install XAMPP (2 minutes)
1. Download: https://www.apachefriends.org/download.html
2. Install and start **MySQL** service

### Step 2: Create Database (1 minute)
1. Open: http://localhost/phpmyadmin
2. Click **SQL** tab
3. Copy/paste contents from: `Database/InitializeDatabase.sql`
4. Click **Go**

### Step 3: Install .NET 6.0 (1 minute)
1. Download: https://dotnet.microsoft.com/download/dotnet/6.0
2. Install SDK

### Step 4: Run Application (1 minute)
```powershell
cd C:\Users\jhone\Jabe\JollibeeERP.WPF
dotnet restore
dotnet run
```

## 🎯 First Login

### Admin Portal
- Username: `admin`
- Password: `admin123`

### Customer Portal
- No login required - click **ENTER**

## ✅ What You Get

### ✔️ Complete Backend
- 14 database tables with relationships
- 5 service layers with business logic
- Authentication & authorization
- Inventory management with auto-deduction
- Order processing
- Payroll calculation

### ✔️ Beautiful UI
- Jollibee-branded design
- Material Design components
- Responsive layouts
- Modern styling

### ✔️ Two Portals
- **Customer Portal**: No login, direct ordering
- **Admin Portal**: Secure management interface

### ✔️ Sample Data
- 3 users (admin, manager, staff)
- 8 ingredients
- 4 recipes
- 7 menu items
- 3 sample orders

## 📂 Key Files

| File | Purpose |
|------|---------|
| `README.md` | Full documentation |
| `SETUP_GUIDE.md` | Detailed setup instructions |
| `PROJECT_SUMMARY.md` | Technical overview |
| `Database/InitializeDatabase.sql` | Database setup |
| `App.xaml` | Application entry point |

## 🎨 Features Implemented

✅ Startup portal selection
✅ Admin login with role validation
✅ Customer portal (no login)
✅ Dashboard with statistics
✅ Order management (service layer)
✅ Inventory management (service layer)
✅ Employee management (service layer)
✅ Payroll system (service layer)
✅ BCrypt password hashing
✅ Session management
✅ Audit trail logging

## 🔧 Troubleshooting

### "Database connection failed"
→ Start MySQL in XAMPP Control Panel

### "Could not load file or assembly"
→ Run: `dotnet restore`

### "Login failed"
→ Use: username=`admin`, password=`admin123`

## 📖 Next Steps

1. **Read**: `README.md` for full feature list
2. **Follow**: `SETUP_GUIDE.md` for detailed setup
3. **Review**: `PROJECT_SUMMARY.md` for technical details
4. **Explore**: Admin portal modules
5. **Test**: Customer portal ordering

## 🎓 Project Structure

```
JollibeeERP.WPF/
├── Models/           # 12 entity classes
├── ViewModels/       # MVVM view models
├── Views/            # XAML UI views
├── Services/         # Business logic
├── Helpers/          # Utilities
├── Resources/        # Styles & colors
└── Database/         # SQL scripts
```

## 💡 Tips

- **XAMPP must be running** for database access
- **Default MySQL password is empty** (no password)
- **Customer role cannot access admin portal** (by design)
- **All passwords are BCrypt hashed** for security
- **Session timeout is 30 minutes** of inactivity

## 🎉 You're Ready!

The system is fully functional with:
- ✅ Complete database schema
- ✅ All business logic implemented
- ✅ Authentication & security
- ✅ Beautiful UI design
- ✅ Sample data for testing

**Start exploring the Jollibee ERP System!** 🍔

---

**Need help?** Check `SETUP_GUIDE.md` for detailed troubleshooting.
