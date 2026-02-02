-- FILE: add_employee_id_to_users.sql
-- Add employee_id column to users table for staff role linking
-- Run this migration to fix the "Unknown column 'u.employee_id'" error

USE jollibee_erp;

-- Add employee_id column to users table
ALTER TABLE users 
ADD COLUMN employee_id INT NULL AFTER status,
ADD CONSTRAINT fk_users_employee 
    FOREIGN KEY (employee_id) 
    REFERENCES employees(employee_id) 
    ON DELETE SET NULL;

-- Add index for better performance
CREATE INDEX idx_users_employee_id ON users(employee_id);

-- Update existing staff users to link with employees (optional - for testing)
-- You can manually link users to employees after running this migration

SELECT 'Migration completed successfully!' as Status;


-- FILE: COMPLETE_SETUP_FIX.sql
-- COMPLETE SETUP FIX FOR STAFF DASHBOARD
-- Run this entire script in phpMyAdmin to fix all issues

USE jollibee_erp;

-- ========================================
-- STEP 1: Link Users to Employees
-- ========================================

-- Link admin to System Administrator (EMP001)
UPDATE users 
SET employee_id = 1 
WHERE username = 'admin';

-- Link staff1 to Jane Staff (EMP003)
UPDATE users 
SET employee_id = 3 
WHERE username = 'staff1';

-- Link manager1 to John Manager (EMP002)
UPDATE users 
SET employee_id = 2 
WHERE username = 'manager1';

-- Verify user-employee links
SELECT 
    u.user_id,
    u.username,
    u.role,
    u.employee_id,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    e.position
FROM users u
LEFT JOIN employees e ON u.employee_id = e.employee_id
WHERE u.username IN ('admin', 'staff1', 'manager1');

-- ========================================
-- STEP 2: Create Today's Schedule for Jane Staff
-- ========================================

-- Delete any existing schedule for today to avoid duplicates
DELETE FROM schedules 
WHERE employee_id = 3 AND date = CURDATE();

-- Create new schedule for Jane Staff (EMP003) for TODAY
INSERT INTO schedules (employee_id, date, shift_start, shift_end, branch, role, status, notes)
VALUES (
    3,                          -- Jane Staff
    CURDATE(),                  -- TODAY
    '08:00:00',                 -- 8:00 AM
    '17:00:00',                 -- 5:00 PM
    'Main Branch',
    'Cashier',
    'scheduled',
    'Test shift for time clock system'
);

-- Verify schedule was created
SELECT 
    s.schedule_id,
    s.employee_id,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    s.date,
    s.shift_start,
    s.shift_end,
    s.branch,
    s.role,
    s.status
FROM schedules s
JOIN employees e ON s.employee_id = e.employee_id
WHERE s.date = CURDATE() AND s.employee_id = 3;

-- ========================================
-- STEP 3: Create Leave Balances
-- ========================================

-- Delete existing balances for this year to avoid duplicates
DELETE FROM leave_balances 
WHERE employee_id IN (1, 2, 3) AND year = YEAR(CURDATE());

-- Create leave balance for System Administrator (EMP001)
INSERT INTO leave_balances (employee_id, year, 
    sick_leave_total, sick_leave_used,
    vacation_leave_total, vacation_leave_used,
    emergency_leave_total, emergency_leave_used,
    personal_leave_total, personal_leave_used)
VALUES (
    1,                  -- System Administrator
    YEAR(CURDATE()),    -- Current year
    15.0, 0.0,         -- Sick leave: 15 days total, 0 used
    15.0, 0.0,         -- Vacation: 15 days total, 0 used
    5.0, 0.0,          -- Emergency: 5 days total, 0 used
    5.0, 0.0           -- Personal: 5 days total, 0 used
);

-- Create leave balance for John Manager (EMP002)
INSERT INTO leave_balances (employee_id, year, 
    sick_leave_total, sick_leave_used,
    vacation_leave_total, vacation_leave_used,
    emergency_leave_total, emergency_leave_used,
    personal_leave_total, personal_leave_used)
VALUES (
    2,                  -- John Manager
    YEAR(CURDATE()),
    15.0, 0.0,
    15.0, 0.0,
    5.0, 0.0,
    5.0, 0.0
);

-- Create leave balance for Jane Staff (EMP003)
INSERT INTO leave_balances (employee_id, year, 
    sick_leave_total, sick_leave_used,
    vacation_leave_total, vacation_leave_used,
    emergency_leave_total, emergency_leave_used,
    personal_leave_total, personal_leave_used)
VALUES (
    3,                  -- Jane Staff
    YEAR(CURDATE()),
    15.0, 0.0,
    15.0, 0.0,
    5.0, 0.0,
    5.0, 0.0
);

-- Verify leave balances
SELECT 
    lb.balance_id,
    lb.employee_id,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    lb.year,
    lb.sick_leave_total - lb.sick_leave_used as sick_leave_remaining,
    lb.vacation_leave_total - lb.vacation_leave_used as vacation_leave_remaining,
    lb.emergency_leave_total - lb.emergency_leave_used as emergency_leave_remaining,
    lb.personal_leave_total - lb.personal_leave_used as personal_leave_remaining
FROM leave_balances lb
JOIN employees e ON lb.employee_id = e.employee_id
WHERE lb.year = YEAR(CURDATE());

-- ========================================
-- STEP 4: Final Verification
-- ========================================

-- Show complete setup for all users
SELECT 
    '=== USER-EMPLOYEE LINKS ===' as info;

SELECT 
    u.username,
    u.role,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    e.position,
    e.department
FROM users u
LEFT JOIN employees e ON u.employee_id = e.employee_id
WHERE u.username IN ('admin', 'staff1', 'manager1');

SELECT 
    '=== TODAY\'S SCHEDULES ===' as info;

SELECT 
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    s.date,
    s.shift_start,
    s.shift_end,
    s.branch,
    s.role,
    s.status
FROM schedules s
JOIN employees e ON s.employee_id = e.employee_id
WHERE s.date = CURDATE();

SELECT 
    '=== LEAVE BALANCES ===' as info;

SELECT 
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    CONCAT(lb.sick_leave_total - lb.sick_leave_used, ' days') as sick_leave,
    CONCAT(lb.vacation_leave_total - lb.vacation_leave_used, ' days') as vacation_leave,
    CONCAT(lb.emergency_leave_total - lb.emergency_leave_used, ' days') as emergency_leave,
    CONCAT(lb.personal_leave_total - lb.personal_leave_used, ' days') as personal_leave
FROM leave_balances lb
JOIN employees e ON lb.employee_id = e.employee_id
WHERE lb.year = YEAR(CURDATE());

SELECT 'âœ… SETUP COMPLETE! Now logout and login as staff1 to test.' as status;


-- FILE: create_leave_management_tables.sql
-- Leave Management System Database Migration
-- Run this script to add leave request and balance tracking tables

-- Create leave_requests table
CREATE TABLE IF NOT EXISTS leave_requests (
    leave_request_id INT PRIMARY KEY AUTO_INCREMENT,
    employee_id INT NOT NULL,
    leave_type VARCHAR(50) NOT NULL COMMENT 'sick, vacation, emergency, personal',
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    days_count DECIMAL(4,1) NOT NULL,
    reason TEXT NOT NULL,
    attachment_path VARCHAR(255),
    status VARCHAR(20) DEFAULT 'pending' COMMENT 'pending, approved, rejected',
    reviewed_by INT,
    review_notes TEXT,
    reviewed_at DATETIME,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id) ON DELETE CASCADE,
    FOREIGN KEY (reviewed_by) REFERENCES users(user_id) ON DELETE SET NULL,
    INDEX idx_employee_status (employee_id, status),
    INDEX idx_dates (start_date, end_date),
    INDEX idx_status (status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Create leave_balances table
CREATE TABLE IF NOT EXISTS leave_balances (
    balance_id INT PRIMARY KEY AUTO_INCREMENT,
    employee_id INT NOT NULL,
    year INT NOT NULL,
    sick_leave_total INT DEFAULT 15,
    sick_leave_used DECIMAL(4,1) DEFAULT 0,
    vacation_leave_total INT DEFAULT 15,
    vacation_leave_used DECIMAL(4,1) DEFAULT 0,
    emergency_leave_total INT DEFAULT 5,
    emergency_leave_used DECIMAL(4,1) DEFAULT 0,
    personal_leave_total INT DEFAULT 5,
    personal_leave_used DECIMAL(4,1) DEFAULT 0,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id) ON DELETE CASCADE,
    UNIQUE KEY unique_employee_year (employee_id, year),
    INDEX idx_employee_year (employee_id, year)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Add time_in_method and time_out_method to attendance table
ALTER TABLE attendance 
ADD COLUMN IF NOT EXISTS time_in_method VARCHAR(20) DEFAULT 'manual' COMMENT 'manual, time_clock, biometric',
ADD COLUMN IF NOT EXISTS time_out_method VARCHAR(20) DEFAULT 'manual' COMMENT 'manual, time_clock, biometric',
ADD COLUMN IF NOT EXISTS is_late BOOLEAN DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS is_early_out BOOLEAN DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS overtime_hours DECIMAL(4,2) DEFAULT 0;

-- Initialize leave balances for current year for all active employees
INSERT INTO leave_balances (employee_id, year, sick_leave_total, vacation_leave_total, emergency_leave_total, personal_leave_total)
SELECT 
    employee_id,
    YEAR(CURDATE()) as year,
    15 as sick_leave_total,
    15 as vacation_leave_total,
    5 as emergency_leave_total,
    5 as personal_leave_total
FROM employees 
WHERE status = 'active'
AND employee_id NOT IN (
    SELECT employee_id FROM leave_balances WHERE year = YEAR(CURDATE())
);

-- Create view for leave balance summary
CREATE OR REPLACE VIEW leave_balance_summary AS
SELECT 
    lb.balance_id,
    lb.employee_id,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    e.position,
    e.department,
    lb.year,
    lb.sick_leave_total,
    lb.sick_leave_used,
    (lb.sick_leave_total - lb.sick_leave_used) as sick_leave_remaining,
    lb.vacation_leave_total,
    lb.vacation_leave_used,
    (lb.vacation_leave_total - lb.vacation_leave_used) as vacation_leave_remaining,
    lb.emergency_leave_total,
    lb.emergency_leave_used,
    (lb.emergency_leave_total - lb.emergency_leave_used) as emergency_leave_remaining,
    lb.personal_leave_total,
    lb.personal_leave_used,
    (lb.personal_leave_total - lb.personal_leave_used) as personal_leave_remaining
FROM leave_balances lb
INNER JOIN employees e ON lb.employee_id = e.employee_id;

-- Create view for pending leave requests
CREATE OR REPLACE VIEW pending_leave_requests AS
SELECT 
    lr.leave_request_id,
    lr.employee_id,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    e.position,
    e.department,
    lr.leave_type,
    lr.start_date,
    lr.end_date,
    lr.days_count,
    lr.reason,
    lr.status,
    lr.created_at,
    DATEDIFF(lr.start_date, CURDATE()) as days_until_start
FROM leave_requests lr
INNER JOIN employees e ON lr.employee_id = e.employee_id
WHERE lr.status = 'pending'
ORDER BY lr.created_at ASC;

-- Sample data for testing (optional - comment out if not needed)
-- INSERT INTO leave_requests (employee_id, leave_type, start_date, end_date, days_count, reason, status)
-- VALUES 
-- (1, 'sick', '2025-11-15', '2025-11-16', 2, 'Flu symptoms, need rest', 'pending'),
-- (2, 'vacation', '2025-12-20', '2025-12-25', 6, 'Family vacation', 'pending');

SELECT 'Leave management tables created successfully!' as message;


-- FILE: create_new_tables.sql
-- Create new tables for Jollibee ERP
-- Run this SQL script in your MySQL database

USE jollibee_erp;

-- 1. Create promotions table
CREATE TABLE IF NOT EXISTS `promotions` (
    `promotion_id` int NOT NULL AUTO_INCREMENT,
    `promotion_code` varchar(50) NOT NULL,
    `name` varchar(200) NOT NULL,
    `description` longtext NULL,
    `discount_type` varchar(20) NOT NULL DEFAULT 'percentage',
    `discount_value` decimal(18,2) NOT NULL,
    `min_purchase` decimal(18,2) NULL,
    `max_discount` decimal(18,2) NULL,
    `start_date` datetime(6) NOT NULL,
    `end_date` datetime(6) NOT NULL,
    `status` varchar(20) NOT NULL DEFAULT 'active',
    `usage_limit` int NULL,
    `usage_count` int NOT NULL DEFAULT 0,
    `created_by` int NULL,
    `created_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_promotions` PRIMARY KEY (`promotion_id`),
    UNIQUE INDEX `IX_promotions_promotion_code` (`promotion_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 2. Create kiosk_terminals table
CREATE TABLE IF NOT EXISTS `kiosk_terminals` (
    `kiosk_id` int NOT NULL AUTO_INCREMENT,
    `kiosk_code` varchar(50) NOT NULL,
    `location` varchar(200) NOT NULL,
    `status` varchar(20) NOT NULL DEFAULT 'offline',
    `ip_address` varchar(50) NULL,
    `last_heartbeat` datetime(6) NULL,
    `total_orders_today` int NOT NULL DEFAULT 0,
    `total_revenue_today` decimal(18,2) NOT NULL DEFAULT 0,
    `uptime_percentage` decimal(18,2) NOT NULL DEFAULT 100,
    `avg_order_time` decimal(18,2) NOT NULL DEFAULT 0,
    `created_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_kiosk_terminals` PRIMARY KEY (`kiosk_id`),
    UNIQUE INDEX `IX_kiosk_terminals_kiosk_code` (`kiosk_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 3. Create transactions table
CREATE TABLE IF NOT EXISTS `transactions` (
    `transaction_id` int NOT NULL AUTO_INCREMENT,
    `transaction_number` varchar(50) NOT NULL,
    `order_id` int NOT NULL,
    `kiosk_id` int NULL,
    `terminal` varchar(50) NOT NULL,
    `cashier` varchar(100) NOT NULL,
    `payment_method` varchar(50) NOT NULL,
    `amount` decimal(18,2) NOT NULL,
    `amount_tendered` decimal(18,2) NULL,
    `change_amount` decimal(18,2) NULL,
    `reference_number` varchar(100) NULL,
    `status` varchar(20) NOT NULL DEFAULT 'completed',
    `transaction_date` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `created_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_transactions` PRIMARY KEY (`transaction_id`),
    UNIQUE INDEX `IX_transactions_transaction_number` (`transaction_number`),
    INDEX `IX_transactions_order_id` (`order_id`),
    INDEX `IX_transactions_kiosk_id` (`kiosk_id`),
    CONSTRAINT `FK_transactions_orders_order_id` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE,
    CONSTRAINT `FK_transactions_kiosk_terminals_kiosk_id` FOREIGN KEY (`kiosk_id`) REFERENCES `kiosk_terminals` (`kiosk_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 4. Update loyalty_members table to add new columns
ALTER TABLE `loyalty_members` 
ADD COLUMN IF NOT EXISTS `lifetime_points` int NOT NULL DEFAULT 0 AFTER `points`,
ADD COLUMN IF NOT EXISTS `status` varchar(20) NOT NULL DEFAULT 'active' AFTER `tier`,
ADD COLUMN IF NOT EXISTS `join_date` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) AFTER `status`;

-- Verify tables created
SELECT 'Tables created successfully!' AS Status;
SHOW TABLES LIKE '%promotions%';
SHOW TABLES LIKE '%kiosk%';
SHOW TABLES LIKE '%transactions%';


-- FILE: create_recipe_tables.sql
-- Create Recipe and Recipe Ingredients tables for 3-tier inventory system
-- Run this SQL script in your MySQL database

USE jollibee_erp;

-- 1. Create recipes table
CREATE TABLE IF NOT EXISTS `recipes` (
    `recipe_id` int NOT NULL AUTO_INCREMENT,
    `recipe_code` varchar(20) NOT NULL,
    `name` varchar(100) NOT NULL,
    `description` longtext NULL,
    `preparation_time` int NULL COMMENT 'Preparation time in minutes',
    `created_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `updated_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_recipes` PRIMARY KEY (`recipe_id`),
    UNIQUE INDEX `IX_recipes_recipe_code` (`recipe_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 2. Create recipe_ingredients junction table
CREATE TABLE IF NOT EXISTS `recipe_ingredients` (
    `recipe_ingredient_id` int NOT NULL AUTO_INCREMENT,
    `recipe_id` int NOT NULL,
    `ingredient_id` int NOT NULL,
    `quantity_needed` decimal(18,2) NOT NULL COMMENT 'Quantity of ingredient needed for this recipe',
    `created_at` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_recipe_ingredients` PRIMARY KEY (`recipe_ingredient_id`),
    INDEX `IX_recipe_ingredients_recipe_id` (`recipe_id`),
    INDEX `IX_recipe_ingredients_ingredient_id` (`ingredient_id`),
    CONSTRAINT `FK_recipe_ingredients_recipes_recipe_id` FOREIGN KEY (`recipe_id`) REFERENCES `recipes` (`recipe_id`) ON DELETE CASCADE,
    CONSTRAINT `FK_recipe_ingredients_ingredients_ingredient_id` FOREIGN KEY (`ingredient_id`) REFERENCES `ingredients` (`ingredient_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 3. Add recipe_id to menu_items if not exists
ALTER TABLE `menu_items` 
ADD COLUMN IF NOT EXISTS `recipe_id` int NULL AFTER `price`,
ADD INDEX IF NOT EXISTS `IX_menu_items_recipe_id` (`recipe_id`),
ADD CONSTRAINT `FK_menu_items_recipes_recipe_id` FOREIGN KEY (`recipe_id`) REFERENCES `recipes` (`recipe_id`) ON DELETE SET NULL;

-- 4. Insert sample recipes
INSERT INTO `recipes` (`recipe_code`, `name`, `description`, `preparation_time`) VALUES
('RCP001', 'Chickenjoy Recipe', 'Classic Jollibee fried chicken recipe', 30),
('RCP002', 'Jolly Spaghetti Recipe', 'Sweet-style spaghetti with hotdog slices', 20),
('RCP003', 'Burger Steak Recipe', 'Beef patty with mushroom gravy', 25),
('RCP004', 'Palabok Recipe', 'Filipino-style noodles with shrimp sauce', 30),
('RCP005', 'Yumburger Recipe', 'Classic Jollibee burger', 15)
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

-- 5. Insert sample recipe ingredients (assuming ingredients exist)
-- Note: Adjust ingredient_id based on your actual ingredients table
INSERT INTO `recipe_ingredients` (`recipe_id`, `ingredient_id`, `quantity_needed`) 
SELECT r.recipe_id, i.ingredient_id, 0.5
FROM `recipes` r
CROSS JOIN `ingredients` i
WHERE r.recipe_code = 'RCP001' AND i.ingredient_code = 'ING001'
LIMIT 1
ON DUPLICATE KEY UPDATE `quantity_needed` = VALUES(`quantity_needed`);

-- Verify tables created
SELECT 'Recipe tables created successfully!' AS Status;
SHOW TABLES LIKE '%recipe%';
SELECT COUNT(*) as recipe_count FROM `recipes`;


-- FILE: CREATE_SCHEDULE_AND_BALANCE.sql
-- CREATE SCHEDULE AND LEAVE BALANCE FOR JANE STAFF
-- Run this in phpMyAdmin to fix the "0 days" leave balance issue

USE jollibee_erp;

-- ========================================
-- STEP 1: Create Today's Schedule
-- ========================================

-- Delete existing schedule for today (avoid duplicates)
DELETE FROM schedules 
WHERE employee_id = 3 AND date = CURDATE();

-- Create new schedule for Jane Staff (EMP003) for TODAY
INSERT INTO schedules (employee_id, date, shift_start, shift_end, branch, role, status, notes)
VALUES (
    3,                          -- Jane Staff
    CURDATE(),                  -- TODAY
    '08:00:00',                 -- 8:00 AM
    '17:00:00',                 -- 5:00 PM
    'Main Branch',
    'Cashier',
    'scheduled',
    'Test shift for time clock system'
);

-- Verify schedule
SELECT 
    'SCHEDULE CREATED:' as status,
    s.schedule_id,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    s.date,
    s.shift_start,
    s.shift_end,
    s.branch,
    s.role
FROM schedules s
JOIN employees e ON s.employee_id = e.employee_id
WHERE s.employee_id = 3 AND s.date = CURDATE();

-- ========================================
-- STEP 2: Create Leave Balance
-- ========================================

-- Delete existing balance for this year (avoid duplicates)
DELETE FROM leave_balances 
WHERE employee_id = 3 AND year = YEAR(CURDATE());

-- Create leave balance for Jane Staff (EMP003)
INSERT INTO leave_balances (
    employee_id, 
    year, 
    sick_leave_total, 
    sick_leave_used,
    vacation_leave_total, 
    vacation_leave_used,
    emergency_leave_total, 
    emergency_leave_used,
    personal_leave_total, 
    personal_leave_used
)
VALUES (
    3,                      -- Jane Staff
    YEAR(CURDATE()),        -- Current year (2025)
    15.0,                   -- Sick leave total
    0.0,                    -- Sick leave used
    15.0,                   -- Vacation total
    0.0,                    -- Vacation used
    5.0,                    -- Emergency total
    0.0,                    -- Emergency used
    5.0,                    -- Personal total
    0.0                     -- Personal used
);

-- Verify leave balance
SELECT 
    'LEAVE BALANCE CREATED:' as status,
    lb.balance_id,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    lb.year,
    CONCAT(lb.sick_leave_total - lb.sick_leave_used, ' days') as sick_leave_remaining,
    CONCAT(lb.vacation_leave_total - lb.vacation_leave_used, ' days') as vacation_leave_remaining,
    CONCAT(lb.emergency_leave_total - lb.emergency_leave_used, ' days') as emergency_leave_remaining,
    CONCAT(lb.personal_leave_total - lb.personal_leave_used, ' days') as personal_leave_remaining
FROM leave_balances lb
JOIN employees e ON lb.employee_id = e.employee_id
WHERE lb.employee_id = 3 AND lb.year = YEAR(CURDATE());

-- ========================================
-- STEP 3: Final Verification
-- ========================================

SELECT 'âœ… SETUP COMPLETE!' as status;

SELECT 
    'Jane Staff should now have:' as info,
    '- Schedule for today (08:00 AM - 05:00 PM)' as detail1,
    '- Sick Leave: 15.0 days' as detail2,
    '- Vacation Leave: 15.0 days' as detail3,
    '- Emergency Leave: 5.0 days' as detail4,
    '- Personal Leave: 5.0 days' as detail5;

SELECT 'Now logout and login as staff1 again to see the changes!' as next_step;


-- FILE: DIAGNOSE_STAFF_ISSUE.sql
-- DIAGNOSTIC QUERY - Check what's wrong with staff1 user
USE jollibee_erp;

-- Check current user-employee links
SELECT 
    '=== CURRENT USER-EMPLOYEE LINKS ===' as info;

SELECT 
    u.user_id,
    u.username,
    u.role,
    u.employee_id,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    e.position,
    e.department
FROM users u
LEFT JOIN employees e ON u.employee_id = e.employee_id
ORDER BY u.user_id;

-- Check if staff1 exists and what it's linked to
SELECT 
    '=== STAFF1 USER DETAILS ===' as info;

SELECT 
    u.user_id,
    u.username,
    u.role,
    u.employee_id,
    u.full_name,
    u.email,
    u.status
FROM users
WHERE username = 'staff1';

-- Check all employees
SELECT 
    '=== ALL EMPLOYEES ===' as info;

SELECT 
    employee_id,
    employee_code,
    CONCAT(first_name, ' ', last_name) as full_name,
    position,
    department,
    status
FROM employees
ORDER BY employee_id;

-- Check if employee_id column exists in users table
SELECT 
    '=== USERS TABLE STRUCTURE ===' as info;

DESCRIBE users;


-- FILE: FIX_STAFF1_USER.sql
-- DEFINITIVE FIX FOR STAFF1 USER
-- This will fix the staff1 user to show Jane Staff instead of System Administrator

USE jollibee_erp;

-- First, let's see what we have
SELECT 'BEFORE FIX - Current staff1 user:' as status;
SELECT user_id, username, role, employee_id, full_name 
FROM users 
WHERE username = 'staff1';

-- Fix 1: Update staff1 to link to Jane Staff (employee_id = 3)
UPDATE users 
SET employee_id = 3 
WHERE username = 'staff1';

-- Fix 2: Also update the full_name to match (optional but helps)
UPDATE users 
SET full_name = 'Jane Staff'
WHERE username = 'staff1';

-- Verify the fix
SELECT 'AFTER FIX - Updated staff1 user:' as status;
SELECT 
    u.user_id,
    u.username,
    u.role,
    u.employee_id,
    u.full_name as user_full_name,
    e.employee_code,
    CONCAT(e.first_name, ' ', e.last_name) as employee_full_name,
    e.position,
    e.department
FROM users u
LEFT JOIN employees e ON u.employee_id = e.employee_id
WHERE u.username = 'staff1';

-- Show all user-employee links for verification
SELECT 'ALL USER-EMPLOYEE LINKS:' as status;
SELECT 
    u.username,
    u.role,
    u.employee_id,
    CONCAT(e.first_name, ' ', e.last_name) as employee_name,
    e.position
FROM users u
LEFT JOIN employees e ON u.employee_id = e.employee_id
WHERE u.username IN ('admin', 'staff1', 'manager1')
ORDER BY u.username;

SELECT 'âœ… FIX COMPLETE! Now logout and login as staff1 again.' as status;


-- FILE: reset_database.sql
-- Reset Jollibee ERP Database
-- This will DROP the existing database and create a fresh one

-- Drop existing database (WARNING: This deletes all data!)
DROP DATABASE IF EXISTS jollibee_erp;

-- Create fresh database
CREATE DATABASE jollibee_erp CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Verify database created
SHOW DATABASES LIKE 'jollibee_erp';

SELECT 'Database reset successfully! Now run: dotnet ef migrations add InitialCreate' AS NextStep;


-- FILE: update_schedules_table.sql
-- Add role and notes columns to schedules table
-- Run this migration to add missing columns

USE jollibee_erp;

-- Add role column
ALTER TABLE schedules 
ADD COLUMN role VARCHAR(50) NULL AFTER branch;

-- Add notes column
ALTER TABLE schedules 
ADD COLUMN notes TEXT NULL AFTER role;

SELECT 'Schedules table updated successfully!' as Status;


-- FILE: URGENT_FIX_DATABASE.sql
-- URGENT FIX: Run this in phpMyAdmin or MySQL Workbench
-- This fixes the "Unknown column 'u.employee_id'" error

USE jollibee_erp;

-- 1. Add employee_id column to users table
ALTER TABLE users 
ADD COLUMN IF NOT EXISTS employee_id INT NULL AFTER status;

-- 2. Add foreign key constraint
ALTER TABLE users 
ADD CONSTRAINT fk_users_employee 
    FOREIGN KEY (employee_id) 
    REFERENCES employees(employee_id) 
    ON DELETE SET NULL;

-- 3. Add index for performance
CREATE INDEX idx_users_employee_id ON users(employee_id);

-- 4. Add role and notes columns to schedules table
ALTER TABLE schedules 
ADD COLUMN IF NOT EXISTS role VARCHAR(50) NULL AFTER branch;

ALTER TABLE schedules 
ADD COLUMN IF NOT EXISTS notes TEXT NULL AFTER role;

-- Verify the changes
DESCRIBE users;
DESCRIBE schedules;

SELECT 'Database migration completed successfully!' as Status;


