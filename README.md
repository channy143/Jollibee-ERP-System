# 🍔 Jollibee ERP – End-to-End System Flow

This document gives a **single, detailed overview** of how the entire Jollibee ERP solution works across:

- **Customer-facing apps** (`JollibeeERP.Customer`, kiosk flows inside `JollibeeERP.WPF`)
- **Admin / back-office apps** (`JollibeeERP.Admin` and shared WPF views)
- **Shared services and database** (orders, inventory, HR, payroll, attendance, leave)

It focuses on **end-to-end flows**: what the user does on each screen, which services are called, and how data moves through the system.

---

## 1. High-Level Architecture

### 1.1 Projects / Solutions

The workspace contains three main projects:

- **`JollibeeERP.WPF`**  
  Core WPF application with shared models, services, and views for both Admin and Customer experiences.

- **`JollibeeERP.Admin`**  
  Standalone Admin/Staff desktop application that hosts admin dashboards, POS for cashiers, inventory management, HR, payroll, and staff self-service dashboard.

- **`JollibeeERP.Customer`**  
  Standalone Customer desktop application exposing a simplified customer-facing portal and kiosk-style ordering UI.

All three projects share the **same MySQL database** (`jollibee_erp`) and reuse the **same models and services** design (3-tier inventory, orders, HR, etc.).

### 1.2 Core Layers

- **Models (`JollibeeERP.Models`)**  
  Database entities such as `User`, `Employee`, `Ingredient`, `Recipe`, `MenuItem`, `Order`, `OrderItem`, `InventoryTransaction`, `LeaveRequest`, `LeaveBalance`, `Attendance`, etc.

- **Database Context (`DatabaseContext`)**  
  EF Core `DbContext` mapping models to MySQL tables. Connection string typically:

  ```csharp
  Server=localhost;Database=jollibee_erp;Uid=root;Pwd=;
  ```

- **Services (business logic)**
  - `AuthenticationService` – login, current user, role checks.
  - `OrderService` – order creation, status updates, transaction logging.
  - `InventoryService` – 3-tier inventory (ingredients → recipes → menu items), stock deduction, inventory transactions, low-stock checks.
  - `SalesService` – sales summaries and product/ingredient usage for dashboards.
  - `EmployeeService` – employees, attendance, schedules, clock in/out.
  - `LeaveService` – leave requests, balances, approvals, and leave statistics.

- **Views / Windows (WPF XAML)**  
  UI windows like `OrderWindow`, `KioskWindow`, `POSSystemView`, `DashboardView`, `StaffDashboardWindow`, HR and payroll dialogs, etc.

- **ViewModels** (in the WPF project)  
  For MVVM-based views such as `DashboardViewModel` used in admin dashboards.

---

## 2. Customer-Side Flow (Customer & Kiosk Apps)

### 2.1 Entry Points

Customer-facing experiences are primarily exposed through:

- **Customer Portal (`JollibeeERP.Customer`)**
  - `UserPortalWindow` – main launcher window with buttons to:
    - Open the **Customer POS** (`OrderWindow`)
    - Open the **self-service kiosk** (`KioskWindow`)
    - Access other customer features (feedback, etc., depending on configuration).

- **Kiosk Mode (inside WPF)**
  - `KioskWindow.xaml` / `.xaml.cs` – large-button, image-rich ordering interface designed for touch.

No login is required for customers; the system treats them as **walk-in** or kiosk users.

### 2.2 Customer POS Flow (`OrderWindow`)

**Window:** `JollibeeERP.Customer.Views.Customer.OrderWindow`

**High-level flow:**

1. **Open OrderWindow** from the Customer Portal.
2. **Menu loading**
   - On load, `OrderWindow` calls `InventoryService.GetAllMenuItemsAsync()`.
   - Menu items are grouped by category (e.g., Chicken, Burgers, Rice Meals, Desserts).
   - UI shows categories and clickable menu cards.

3. **Building the cart**
   - When the user clicks a menu item, it is added to an in-memory cart list.
   - Cart panel shows:
     - Item name
     - Quantity
     - Unit price
     - Line total (`Price × Quantity`)
   - The user can:
     - Increase/decrease quantity
     - Remove items
   - Totals are recalculated:
     - **Subtotal**: sum of all line totals
     - **Tax**: `subtotal × 0.12` (12% VAT)
     - **Grand Total**: `subtotal + tax`

4. **Order confirmation (`PlaceOrder_Click`)**
   - The handler verifies the cart is not empty.
   - Builds an order summary string for a confirmation message.
   - If the user confirms:
     - Generates an order number, e.g. `JB{yyyyMMddHHmmss}` for the customer POS.
     - Uses default values for:
       - **Customer name**: usually "Walk-in Customer"
       - **Order type**: e.g., `takeout`
       - **Payment method**: `cash` by default.

5. **Saving to the database (`SaveOrderToDatabase`)**
   - Collects cart line items and maps them to real `MenuItem` records from the database.
   - Calls `OrderService.CreateOrderAsync` with:
     - List of `(MenuItem, Quantity)` pairs
     - Customer display name
     - Order type (`dine_in`, `takeout`, etc.)
     - Payment method
     - Current user ID if applicable (for audit; in customer app this may be null).
   - `OrderService.CreateOrderAsync` will:
     - Insert a new `orders` row
     - Insert associated `order_items` rows
     - Call into `InventoryService.DeductIngredientsForRecipeAsync` to:
       - Deduct ingredient stock for each recipe-based menu item
       - Record `InventoryTransaction` entries of type `usage`

6. **Inventory deduction (3-tier)**

   `InventoryService.DeductIngredientsForRecipeAsync` flow:

   - For each menu item in the order:
     - Looks up the associated `Recipe` and its `RecipeIngredients`.
     - Computes `requiredQuantity = QuantityNeeded × orderedQuantity` for each ingredient.
     - Decrements `Ingredient.StockQuantity` **and** updates status (`in_stock`, `low_stock`, `out_of_stock`).
     - Inserts `InventoryTransaction` rows with `TransactionType = "usage"` and negative `Quantity`.
   - `SaveChangesAsync` persists both ingredient and transaction changes in a single unit of work.

7. **Receipt generation**
   - After a successful order save, `OrderWindow` builds a `ReceiptData` object:
     - `ReceiptNumber`, `Date`, `Cashier` ("Customer Service"), `OrderType`, `Items`, `Subtotal`, `Tax`, `Total`, `PaymentMethod`, `AmountPaid`, `Change`.
   - Opens `ReceiptDialog`, which shows:
     - Ordered items
     - Totals
     - Payment info
     - Buttons for closing / printing / saving.

8. **Clearing the cart**
   - Once the receipt dialog closes, the cart list is cleared and the cart summary is reset.

### 2.3 Self-Service Kiosk Flow (`KioskWindow`)

**Window:** `JollibeeERP.WPF.Views.Customer.KioskWindow`

The kiosk flow is similar to the customer POS but tuned for touch:

1. **Menu & Categories**
   - `KioskWindow` loads menu items from `InventoryService.GetAllMenuItemsAsync()`.
   - Categories are shown horizontally, often with **icons** via `GetCategoryIcon(string category)` to match Jollibee menu groups (Chicken, Burgers, Rice, Pasta, Desserts, Sides, etc.).
   - The UI uses big buttons, images, and minimal text.

2. **Order building**
   - Users tap items to add to a right-side or bottom cart.
   - Quantity can be adjusted via +/– buttons.
   - Totals (subtotal, tax, total) update in real time.

3. **Order details & options**
   - The kiosk typically assumes a generic customer, e.g. **"Kiosk Customer"**.
   - Order type is usually **Take Out**, but can support Dine In options if configured.

4. **Checkout**
   - Similar to `OrderWindow`:
     - Confirms the order summary
     - Generates an order number with a kiosk prefix (e.g., `K{timestamp}`)
     - Calls `SaveOrderToDatabase` which routes to `OrderService.CreateOrderAsync` and `InventoryService.DeductIngredientsForRecipeAsync`.

5. **Receipt display**
   - Shows a kiosk-friendly receipt dialog with order number and items.
   - Optionally auto-resets back to the initial screen after a timeout.

**Key point:** Customer and kiosk flows both use **the same backend services** and **the same database**; the primary differences are UI layout, default names/order types, and prefixes for order numbers.

---

## 3. Admin / Staff Flows (Admin App)

The Admin app (`JollibeeERP.Admin`) is used by admins, managers, and staff. It includes:

- **Admin Dashboard & modules** (top-level management views)
- **Admin POS** for cashiers
- **Inventory** (3-tier)
- **Sales & reporting**
- **HR / Payroll**
- **Staff self-service dashboard** (schedules, attendance, leaves)

### 3.1 Authentication & Role-Based Access

**Login Window:** `AdminLoginWindow` (in WPF project, hosted by Admin app)

1. The user enters username/password.
2. `AuthenticationService` validates credentials against the `users` table using BCrypt-hashed passwords.
3. Role-based decisions:
   - `admin`, `manager`, and `staff` roles are allowed into the Admin app.
   - Any **customer** role is rejected with a message: customer accounts must use the Customer Portal.
4. After successful login, `AuthenticationService.CurrentUser` is set and used throughout the app to:
   - Stamp `CreatedBy` / `UpdatedBy` fields
   - Filter staff-specific views (e.g., only a staff member's own attendance and leaves)
   - Enforce role-specific features if needed.

### 3.2 Main Admin Dashboard Flow

**Window/View:** `MainDashboardWindow` → hosts `DashboardView` and other admin views via a `ContentFrame` or similar.

1. **Navigation sidebar:**
   - Buttons for **Dashboard**, **Orders**, **Inventory**, **Sales**, **HR**, **Payroll**, **POS**, etc.
   - Clicking a button loads the appropriate view into a central content frame.

2. **DashboardView** (Admin overview):
   - Backed by `DashboardViewModel`.
   - On load, `DashboardViewModel`:
     - Creates its own `DatabaseContext` to avoid DataReader conflicts with other windows.
     - Uses `SalesService`, `OrderService`, `InventoryService`, `EmployeeService` to query:
       - Today’s total sales and number of orders
       - Low stock ingredients
       - Active employees count
       - Recent orders list
       - Top-selling menu items
     - Binds these to cards, charts, and DataGrids.

3. **Today’s Sales & Ingredient Usage Dialog** (`TodaySalesUsageDialog`):
   - Launched from the dashboard.
   - Uses `SalesService.GetProductSalesForDateAsync` for **product-level sales**.
   - Uses `InventoryService.GetIngredientUsageForDateAsync` for **ingredient-level usage**.
   - Displays two grids:
     - **Products Sold Today** – item, category, quantity sold, total sales.
     - **Ingredient Usage Today** – summarizes usage per ingredient with:
       - Ingredient name
       - Unit
       - `QuantityUsed` for the selected date
       - `CurrentStock` (latest remaining stock from the database after all deductions).

### 3.3 Admin POS Flow (`POSSystemView`)

**View:** `JollibeeERP.Admin.Views.Admin.POSSystemView`

This is essentially the **cashier-facing** POS in the Admin app.

1. **Menu loading**
   - On load, the view uses `InventoryService.GetAllMenuItemsAsync()` to fetch menu items.
   - Items are grouped by category and shown similarly to customer POS.

2. **Cart management**
   - Uses an in-memory list of cart line items (name, price, quantity, total).
   - UI shows running subtotal, tax, and grand total.

3. **Place Order** (`PlaceOrder_Click`)
   - Validates cart is not empty.
   - Shows a confirmation dialog with order summary.
   - Generates an admin/POS order number, e.g. `POS{yyyyMMddHHmmss}`.
   - Determines:
     - Customer name (defaults like "Walk-in")
     - Order type (`dine_in` or `takeout`)
     - Payment method display vs. normalized string for DB.

4. **Saving to DB (`SaveOrderToDatabase`)**
   - Similar to customer POS but additionally:
     - Returns the created `Order` object.
   - `OrderService.CreateOrderAsync` is called with the same structure as the customer POS.

5. **Recording financial transaction**
   - On success, `POSSystemView` can call a method like `RecordTransactionAsync(order)` to write to a **sales transactions** or financial table (implementation inside Admin app).

6. **Receipt**
   - Builds a `ReceiptData` object for the admin POS (cashier name from `AuthenticationService.CurrentUser.Username`, order type, etc.).
   - Opens `ReceiptDialog` for printing/exporting.

**Flow parity:** Admin POS and Customer POS share the same underlying service logic but differ in UI, default values, and which roles can access them.

### 3.4 Inventory Management Flow (3-Tier)

**View:** `InventoryManagementView` (Admin side, WPF project)

Tabs:

1. **Ingredients Tab**
   - Lists all ingredients with columns like:
     - Name, Unit, StockQuantity, ReorderPoint, Status, UnitCost, TotalValue.
   - Actions:
     - Add ingredient → opens `AddInventoryDialog`.
     - Edit ingredient → opens `EditInventoryDialog`.
     - Delete ingredient.
   - Uses `InventoryService` to:
     - Insert/update/delete `Ingredient` entities.
     - Keep `Status` in sync: `in_stock`, `low_stock`, `out_of_stock`.

2. **Recipes Tab**
   - For each `Recipe`:
     - Name, code, description.
     - Child collection of `RecipeIngredients` (ingredient + quantity needed).
   - `InventoryService.AddRecipeAsync` accepts a `Recipe` plus a list of `(IngredientId, Quantity)`.
   - Used by the POS to deduce ingredient requirements per menu item.

3. **Menu Items Tab**
   - Lists `MenuItem` entries with:
     - Name, code, category, price, linked `Recipe`, availability, image.
   - Add/Edit uses dialogs like `AddMenuItemDialog` / `EditMenuItemDialog` and `InventoryService.AddMenuItemAsync` / `UpdateMenuItemAsync`.
   - Syncs images via raw SQL update to `image_bytes` for more reliable BLOB storage.

4. **Inventory Transactions**
   - Throughout the app, stock changes are recorded via `InventoryService.RecordTransactionAsync`:
     - `transactionType` can be `purchase`, `usage`, `adjustment`, `waste`.
     - Updates ingredient stock and inserts an `InventoryTransaction` record.

5. **Ingredient usage reporting**
   - `GetIngredientUsageForDateAsync` groups `InventoryTransaction` records for the day by `IngredientId` and calculates:
     - `QuantityUsed`
     - `CurrentStock` (current DB stock value after all movements)
   - Used by `TodaySalesUsageDialog` on the admin dashboard.

### 3.5 Human Resources & Staff Self-Service Flows

#### 3.5.1 Employee & Attendance (Admin side)

- HR views in Admin allow:
  - Creating and managing `Employee` records.
  - Configuring base salary and roles.
  - Reviewing `Attendance` records.

- Attendance records can be created either:
  - **Manually** by HR.
  - **Automatically** via staff clock in/out from the Staff Dashboard.

#### 3.5.2 Staff Dashboard (`StaffDashboardWindow` in Admin project)

**Window:** `JollibeeERP.Admin.Views.Staff.StaffDashboardWindow`

This window is used when **staff users log in** through the Admin app.

1. **Header & Navigation (Tabs)**
   - Tabs on the left (navbar-style):
     - **Dashboard** – Admin dashboard embedded for staff view.
     - **Orders** – Admin `OrderManagementView` in a frame.
     - **Inventory** – Admin `InventoryManagementView` in a frame.
     - **Schedules** – Original staff-specific dashboard content.

2. **Schedules tab content** (staff-focused widgets):
   - **Time Clock widget**:
     - Shows current time, clocked-in/clocked-out status.
     - `Clock In` / `Clock Out` buttons call into `EmployeeService.ClockInAsync` / `ClockOutAsync`.
     - `CheckClockStatusAsync` loads today’s attendance and sets:
       - `_isClockedIn`
       - `_clockInTime`
       - UI labels for clock in time, hours worked.
   - **Today’s Schedule card** – Loads from `EmployeeService.GetTodayScheduleAsync`.
   - **Leave Balance card** – Uses `LeaveService.GetLeaveBalanceAsync` to show remaining days by type (Sick, Vacation, Emergency, Personal).
   - **Quick Actions:**
     - `Request Leave` → opens `RequestLeaveDialog`.
     - `View My Schedule` → opens `MyScheduleWindow`.
     - `My Attendance` → opens `MyAttendanceWindow`.
     - `My Leave Requests` → opens `MyLeaveRequestsWindow`.
   - **Recent Activity grid** – built from:
     - Last few attendance records (in/out times)
     - Last few leave requests (type + status)
     - Loaded by `LoadRecentActivityAsync` using both `EmployeeService` and `LeaveService`.

3. **Leave request flow** (staff perspective)

   - Staff clicks **Request Leave**:
     1. `RequestLeave_Click` opens `RequestLeaveDialog` with current employee ID.
     2. In the dialog, staff selects:
        - Leave type (Sick, Vacation, Emergency, Personal)
        - Date range (start/end)
        - Reason/notes.
     3. Dialog calls `LeaveService.SubmitLeaveRequestAsync` to:
        - Validate dates and balance
        - Check overlapping approved leaves
        - Insert `LeaveRequest` and initialize/adjust `LeaveBalance` if needed.
     4. On success, `RequestLeave_Click` sequentially refreshes:
        - Leave balance card (`LoadLeaveBalanceAsync`)
        - Recent activity grid (`LoadRecentActivityAsync`).

4. **Clock in/out flow** (staff perspective)

   - **Clock In**:
     - Button triggers `ClockIn_Click`.
     - Calls `EmployeeService.ClockInAsync(employeeId)`.
     - Service creates an attendance row for today with `TimeIn` and returns a result.
     - On success, dashboard refreshes clock status and recent activity.

   - **Clock Out**:
     - Button triggers `ClockOut_Click`.
     - Confirms with user.
     - Calls `EmployeeService.ClockOutAsync` to set `TimeOut` and update hours.

#### 3.5.3 HR & Admin Leave Management

From the Admin side (not staff self-service):

- HR can review pending `LeaveRequest` records.
- `LeaveService.ApproveLeaveRequestAsync` and `RejectLeaveRequestAsync` are used to:
  - Approve/reject requests.
  - Deduct used days from `LeaveBalance` on approval.

### 3.6 Payroll Flow

1. **Input data:**
   - Employee base salary and details from `Employee`.
   - Attendance records over a given period.
   - Approved leaves (affecting pay if configured to be unpaid or partially paid).

2. **Computation:**
   - Core formula used in the app (as documented):

     ```text
     Net Pay = Basic Salary + (Basic × 0.15) - (Basic × 0.12)
     ```

     - Benefits: `15%` of basic salary.
     - Deductions (tax and contributions): `12%` of basic salary.

3. **Payroll view** allows:
   - Selecting a payroll period.
   - Generating payroll entries.
   - Viewing/printing payslips.

---

## 4. Data & Order Lifecycle (Cross-Cutting View)

This section shows how a **single order** flows end-to-end through the system.

### 4.1 From Customer/Kiosk/Admin POS to Database

1. **User interaction**
   - Customer or cashier builds a cart via:
     - `OrderWindow` (Customer POS)
     - `KioskWindow` (Self-service)
     - `POSSystemView` (Admin POS)

2. **Order creation**
   - UI calls `OrderService.CreateOrderAsync` with:
     - Menu items + quantities
     - Order number
     - Customer name
     - Order type (dine-in / takeout / kiosk / etc.)
     - Payment method
     - User ID (admin/staff user for POS, optional for customer).

3. **Database writes**
   - `orders` row created with status (e.g., `pending` / `completed`).
   - `order_items` rows for each menu item with price and quantity.

4. **Inventory deduction**
   - For every menu item:
     - Look up `Recipe`.
     - For each `RecipeIngredient`:
       - Deduct `QuantityNeeded × OrderedQuantity` from `Ingredient.StockQuantity`.
       - Insert an `InventoryTransaction` entry representing `usage`.

5. **Post-order effects**
   - Low stock alerts appear on the **Dashboard** and `InventoryManagementView`.
   - Ingredient usage appears in **Today’s Sales & Ingredient Usage** dialog.
   - Sales totals/graphs update via `SalesService`.

### 4.2 From Attendance & Leave to Payroll

1. **Attendance**
   - Staff clocks in/out via `StaffDashboardWindow`.
   - `EmployeeService.ClockInAsync` and `ClockOutAsync` update `Attendance` records.

2. **Leave**
   - Staff submit requests via `RequestLeaveDialog`.
   - `LeaveService.SubmitLeaveRequestAsync` validates and saves.
   - Admin/HR approve via `ApproveLeaveRequestAsync` / `RejectLeaveRequestAsync`.
   - Approved leaves adjust the `LeaveBalance`.

3. **Payroll**
   - Payroll module pulls:
     - Employee records
     - Attendance within the payroll period
     - Approved leaves (which may be considered paid or unpaid)
   - Applies the formula for benefits and deductions to compute `Net Pay`.
   - Produces payslip views/exports.

---

## 5. How Customer & Admin Apps Relate

- **Shared Database**: All apps use the same `jollibee_erp` database.
  - A customer order created in `JollibeeERP.Customer` is immediately visible in the Admin **Order Management** and sales reports.
  - Inventory deduction from customer or kiosk orders is visible in **Inventory Management** and low-stock indicators.

- **Shared Business Logic**: `OrderService`, `InventoryService`, `SalesService`, `EmployeeService`, `LeaveService` behave consistently across:
  - Customer POS
  - Kiosk
  - Admin POS
  - Admin dashboards and HR views.

- **Different Entry Points / UX**:
  - **Customer app** – simplified flows, no login, customer-friendly UI.
  - **Admin app** – secure login, multiple modules for operations and management.
  - **WPF core project** – common codebase (models, services, and some shared views).

---

## 6. How to Run & Explore Flows

### 6.1 Database Preparation

1. Start **XAMPP** → enable **MySQL** (and Apache if you want phpMyAdmin).
2. Create database via `Database/InitializeDatabase.sql` (from the WPF project):
   - Creates `jollibee_erp`.
   - Seeds users (admin/manager/staff), employees, ingredients, recipes, menu items, sample orders, loyalty data.
3. Verify connection string in `DatabaseContext.cs` matches your MySQL setup.

### 6.2 Running the Customer App

1. Open `JollibeeERP.Customer.sln` or the corresponding project in Visual Studio.
2. Set it as the startup project and run.
3. In `UserPortalWindow`:
   - Open **Order** (Customer POS) and place an order.
   - Open **Kiosk** and place an order.
4. Confirm that:
   - Receipts show correct totals.
   - Ingredient stock decreases in the Admin Inventory view.

### 6.3 Running the Admin App

1. Open `JollibeeERP.Admin.sln` (or the main Admin solution).
2. Set the Admin app as startup and run.
3. Log in with:

   | Username | Password  | Role         |
   |---------|-----------|-------------|
   | admin   | admin123  | Administrator|
   | manager1| admin123  | Manager      |
   | staff1  | admin123  | Staff        |

4. Explore modules:
   - **Dashboard** – confirm metrics and recent orders.
   - **Orders** – see orders placed from customer/kiosk/admin.
   - **Inventory** – verify stock and transactions.
   - **POS** – place an order as a cashier.
   - **HR / Staff Dashboard** – clock in/out and submit a leave request as `staff1`.
   - **Payroll** – generate payroll for a period.

---

## 7. Summary

- **Customer apps** (portal + kiosk) provide frictionless ordering tied to the same backend services and database as the Admin app.
- **Admin app** covers operations, analytics, HR, payroll, and staff self-service, all using a shared data model.
- **Inventory** is managed via a robust 3-tier model (Ingredients → Recipes → Menu Items) with automatic deduction and transaction logging.
- **HR & Payroll** tie together attendance, leave, and employee records into automated salary computation.

This README should help you or any new developer quickly understand how data and actions flow across the entire Jollibee ERP system from both **customer** and **admin** perspectives.
