# 🚀 Jollibee ERP System - Complete Setup Guide

## 📋 Prerequisites Checklist

Before starting, ensure you have:

- [ ] Windows 10 or Windows 11
- [ ] .NET 6.0 SDK or later
- [ ] XAMPP (for MySQL)
- [ ] Visual Studio 2022 (recommended) or VS Code
- [ ] At least 4GB RAM
- [ ] 500MB free disk space

## 🔧 Step-by-Step Installation

### Step 1: Install .NET 6.0 SDK

1. Visit: https://dotnet.microsoft.com/download/dotnet/6.0
2. Download the SDK (not just runtime)
3. Run the installer
4. Verify installation:
   ```powershell
   dotnet --version
   ```
   Should show: `6.0.x` or higher

### Step 2: Install XAMPP

1. Download XAMPP from: https://www.apachefriends.org/download.html
2. Run the installer
3. Select components:
   - ✅ Apache
   - ✅ MySQL
   - ✅ phpMyAdmin
4. Install to default location: `C:\xampp`
5. Complete installation

### Step 3: Start XAMPP Services

1. Open **XAMPP Control Panel** (Run as Administrator)
2. Click **Start** for:
   - Apache
   - MySQL
3. Verify both show **green** status
4. Keep XAMPP running

### Step 4: Create Database

#### Option A: Using phpMyAdmin (Recommended)

1. Open browser: `http://localhost/phpmyadmin`
2. Click **SQL** tab at the top
3. Open file: `JollibeeERP.WPF/Database/InitializeDatabase.sql`
4. Copy entire contents
5. Paste into SQL tab
6. Click **Go** button
7. Wait for success message

#### Option B: Using MySQL Command Line

```bash
cd C:\xampp\mysql\bin
mysql -u root -p
# Press Enter (no password by default)

source C:/Users/jhone/Jabe/JollibeeERP.WPF/Database/InitializeDatabase.sql
```

### Step 5: Verify Database

1. In phpMyAdmin, click **jollibee_erp** database
2. Verify tables exist:
   - users (3 rows)
   - employees (3 rows)
   - ingredients (8 rows)
   - menu_items (7 rows)
   - orders (3 rows)
   - And 9 more tables

### Step 6: Open Project

#### Using Visual Studio 2022

1. Open Visual Studio 2022
2. Click **Open a project or solution**
3. Navigate to: `C:/Users/jhone/Jabe/JollibeeERP.WPF`
4. Select: `JollibeeERP.csproj`
5. Click **Open**

#### Using VS Code

1. Open VS Code
2. File → Open Folder
3. Select: `C:/Users/jhone/Jabe/JollibeeERP.WPF`
4. Install C# extension if prompted

### Step 7: Restore NuGet Packages

#### Visual Studio
- Right-click solution → **Restore NuGet Packages**
- Or: Tools → NuGet Package Manager → Restore

#### Command Line
```powershell
cd C:\Users\jhone\Jabe\JollibeeERP.WPF
dotnet restore
```

Wait for all packages to download (~50MB).

### Step 8: Build Project

#### Visual Studio
- Press `Ctrl + Shift + B`
- Or: Build → Build Solution

#### Command Line
```powershell
dotnet build
```

Check for **0 errors**. Warnings are okay.

### Step 9: Run Application

#### Visual Studio
- Press `F5` (Debug mode)
- Or: `Ctrl + F5` (Without debugging)

#### Command Line
```powershell
dotnet run
```

## ✅ Verification Steps

### 1. Startup Window Should Appear

You should see:
- Jollibee logo and branding
- Two portal options:
  - **Customer Portal** (left)
  - **Admin Portal** (right)

### 2. Test Customer Portal

1. Click **Customer Portal** or **ENTER** button
2. Should open without login
3. Verify home page displays:
   - Welcome message
   - Feature cards (Order Food, Kiosk Mode, Feedback, etc.)
   - Navigation menu

### 3. Test Admin Portal

1. Go back to startup window
2. Click **Admin Portal** or **LOGIN** button
3. Enter credentials:
   - Username: `admin`
   - Password: `admin123`
4. Click **LOGIN**
5. Should redirect to Dashboard

### 4. Test Customer Role Rejection

1. Try to login with customer account (if you created one)
2. Should see error: "Customer accounts are not permitted to access the admin portal"

## 🔐 Default Login Credentials

| Username | Password | Role | Access |
|----------|----------|------|--------|
| admin | admin123 | Administrator | Full access |
| manager1 | admin123 | Manager | Management access |
| staff1 | admin123 | Staff | Limited access |

## 🐛 Troubleshooting

### Error: "Database connection failed"

**Cause**: MySQL not running or wrong credentials

**Solution**:
1. Open XAMPP Control Panel
2. Ensure MySQL is **green** (running)
3. Click **Admin** next to MySQL
4. Verify phpMyAdmin opens
5. Check connection string in `Services/DatabaseContext.cs`:
   ```csharp
   Server=localhost;Database=jollibee_erp;Uid=root;Pwd=;
   ```

### Error: "Could not load file or assembly"

**Cause**: Missing NuGet packages

**Solution**:
```powershell
dotnet clean
dotnet restore
dotnet build
```

### Error: "The type or namespace name 'MaterialDesign' could not be found"

**Cause**: MaterialDesignThemes package not installed

**Solution**:
```powershell
dotnet add package MaterialDesignThemes --version 4.9.0
```

### Error: Port 3306 already in use

**Cause**: Another MySQL instance running

**Solution**:
1. Stop other MySQL services
2. Or change port in XAMPP config
3. Update connection string accordingly

### Error: "Login failed" with correct credentials

**Cause**: Password hash mismatch

**Solution**:
1. Open phpMyAdmin
2. Go to `jollibee_erp` → `users` table
3. Click **Edit** for admin user
4. Update password_hash to:
   ```
   $2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIpKk6vppe
   ```
5. Save and try again

### Application crashes on startup

**Cause**: Database tables not created

**Solution**:
1. Re-run `InitializeDatabase.sql`
2. Verify all 14 tables exist
3. Check for SQL errors in phpMyAdmin

## 📊 Database Structure Verification

Run this query in phpMyAdmin to verify:

```sql
USE jollibee_erp;

SELECT 
    'users' AS table_name, COUNT(*) AS row_count FROM users
UNION ALL
SELECT 'employees', COUNT(*) FROM employees
UNION ALL
SELECT 'ingredients', COUNT(*) FROM ingredients
UNION ALL
SELECT 'recipes', COUNT(*) FROM recipes
UNION ALL
SELECT 'menu_items', COUNT(*) FROM menu_items
UNION ALL
SELECT 'orders', COUNT(*) FROM orders;
```

Expected results:
- users: 3
- employees: 3
- ingredients: 8
- recipes: 4
- menu_items: 7
- orders: 3

## 🎯 Next Steps After Setup

### 1. Explore Admin Portal

- Dashboard: View statistics
- Orders: Create and manage orders
- Inventory: Add ingredients, recipes, menu items
- Sales: View reports
- HR: Manage employees
- Payroll: Process salaries

### 2. Explore Customer Portal

- Order food through POS
- Try kiosk mode
- Submit feedback
- Check loyalty rewards

### 3. Test Key Features

#### Test Order Creation
1. Go to POS System
2. Add items to cart
3. Complete order
4. Verify inventory deduction

#### Test Inventory Management
1. Go to Inventory → Ingredients
2. Add new ingredient
3. Create recipe using ingredients
4. Add menu item linked to recipe

#### Test Payroll
1. Go to Payroll
2. Select employee
3. Generate payroll
4. Verify calculation: Net = Basic + (Basic × 0.15) - (Basic × 0.12)

## 📱 Development Tips

### Hot Reload (Visual Studio 2022)

Enable hot reload for faster development:
1. Debug → Options
2. Debugging → General
3. Enable: "Enable Hot Reload"

### Database Changes

After modifying models:
```powershell
# Update database schema
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Adding New Views

1. Create XAML file in `Views/` folder
2. Create code-behind `.cs` file
3. Add navigation in MainDashboardWindow
4. Update ContentFrame navigation

### Styling Changes

Modify resource dictionaries in `Resources/Styles/`:
- `Colors.xaml` - Color palette
- `Buttons.xaml` - Button styles
- `TextBoxes.xaml` - Input controls
- `DataGrids.xaml` - Table styles
- `Cards.xaml` - Card layouts

## 🔄 Updating the Application

### Pull Latest Changes
```bash
git pull origin main
dotnet restore
dotnet build
```

### Reset Database
```sql
DROP DATABASE jollibee_erp;
-- Then re-run InitializeDatabase.sql
```

## 📞 Support Resources

### Documentation
- README.md - Overview and features
- SETUP_GUIDE.md - This file
- Database/InitializeDatabase.sql - Database schema

### Common Issues
- Check XAMPP is running
- Verify .NET 6.0 is installed
- Ensure database exists
- Check connection string

## ✨ Success Indicators

You've successfully set up the system when:

✅ Startup window appears with both portals
✅ Customer portal opens without login
✅ Admin login works with provided credentials
✅ Customer role is rejected from admin portal
✅ Dashboard displays after admin login
✅ No database connection errors
✅ All navigation buttons work

## 🎉 Congratulations!

Your Jollibee ERP System is now ready to use!

**Happy Managing! 🍔**

---

**Need Help?**
- Review troubleshooting section
- Check database connection
- Verify all prerequisites installed
- Ensure XAMPP services are running
