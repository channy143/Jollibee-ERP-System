-- Jollibee ERP System Database Initialization Script
-- Run this script in phpMyAdmin or MySQL Workbench

CREATE DATABASE IF NOT EXISTS jollibee_erp CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE jollibee_erp;

-- Drop existing tables if they exist
DROP TABLE IF EXISTS inventory_transactions;
DROP TABLE IF EXISTS order_items;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS menu_items;
DROP TABLE IF EXISTS recipe_ingredients;
DROP TABLE IF EXISTS recipes;
DROP TABLE IF EXISTS ingredients;
DROP TABLE IF EXISTS payroll;
DROP TABLE IF EXISTS schedules;
DROP TABLE IF EXISTS attendance;
DROP TABLE IF EXISTS employees;
DROP TABLE IF EXISTS customer_feedback;
DROP TABLE IF EXISTS loyalty_members;
DROP TABLE IF EXISTS users;

-- Users Table (Authentication)
CREATE TABLE users (
    user_id INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role ENUM('admin', 'manager', 'staff', 'customer') NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(100),
    phone VARCHAR(20),
    status ENUM('active', 'inactive') DEFAULT 'active',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    last_login TIMESTAMP NULL,
    INDEX idx_username (username),
    INDEX idx_role (role)
) ENGINE=InnoDB;

-- Employees Table
CREATE TABLE employees (
    employee_id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT,
    employee_code VARCHAR(20) UNIQUE NOT NULL,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    position VARCHAR(50) NOT NULL,
    department VARCHAR(50) NOT NULL,
    email VARCHAR(100),
    phone VARCHAR(20),
    salary DECIMAL(10,2) NOT NULL,
    hire_date DATE NOT NULL,
    status ENUM('active', 'inactive') DEFAULT 'active',
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- Ingredients Table
CREATE TABLE ingredients (
    ingredient_id INT PRIMARY KEY AUTO_INCREMENT,
    ingredient_code VARCHAR(20) UNIQUE NOT NULL,
    name VARCHAR(100) NOT NULL,
    unit VARCHAR(20) NOT NULL,
    stock_quantity DECIMAL(10,2) NOT NULL DEFAULT 0,
    cost_per_unit DECIMAL(10,2) NOT NULL,
    reorder_point DECIMAL(10,2) NOT NULL,
    status ENUM('in_stock', 'low_stock', 'out_of_stock') DEFAULT 'in_stock',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Recipes Table
CREATE TABLE recipes (
    recipe_id INT PRIMARY KEY AUTO_INCREMENT,
    recipe_code VARCHAR(20) UNIQUE NOT NULL,
    name VARCHAR(100) NOT NULL,
    description TEXT,
    preparation_time INT
) ENGINE=InnoDB;

-- Recipe Ingredients (Junction Table)
CREATE TABLE recipe_ingredients (
    recipe_ingredient_id INT PRIMARY KEY AUTO_INCREMENT,
    recipe_id INT NOT NULL,
    ingredient_id INT NOT NULL,
    quantity_needed DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (recipe_id) REFERENCES recipes(recipe_id) ON DELETE CASCADE,
    FOREIGN KEY (ingredient_id) REFERENCES ingredients(ingredient_id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Menu Items Table
CREATE TABLE menu_items (
    menu_item_id INT PRIMARY KEY AUTO_INCREMENT,
    item_code VARCHAR(20) UNIQUE NOT NULL,
    name VARCHAR(100) NOT NULL,
    category VARCHAR(50) NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    recipe_id INT,
    available BOOLEAN DEFAULT TRUE,
    image_url VARCHAR(255),
    description TEXT,
    FOREIGN KEY (recipe_id) REFERENCES recipes(recipe_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- Orders Table
CREATE TABLE orders (
    order_id INT PRIMARY KEY AUTO_INCREMENT,
    order_number VARCHAR(20) UNIQUE NOT NULL,
    customer_name VARCHAR(100) DEFAULT 'Walk-in',
    order_type ENUM('dine_in', 'takeout', 'delivery') NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    tax DECIMAL(10,2) NOT NULL,
    total DECIMAL(10,2) NOT NULL,
    payment_method ENUM('cash', 'card', 'gcash', 'ewallet') NOT NULL,
    status ENUM('pending', 'in_progress', 'completed', 'cancelled') DEFAULT 'pending',
    created_by INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (created_by) REFERENCES users(user_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- Order Items Table
CREATE TABLE order_items (
    order_item_id INT PRIMARY KEY AUTO_INCREMENT,
    order_id INT NOT NULL,
    menu_item_id INT NOT NULL,
    quantity INT NOT NULL,
    unit_price DECIMAL(10,2) NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (order_id) REFERENCES orders(order_id) ON DELETE CASCADE,
    FOREIGN KEY (menu_item_id) REFERENCES menu_items(menu_item_id)
) ENGINE=InnoDB;

-- Inventory Transactions (Audit Trail)
CREATE TABLE inventory_transactions (
    transaction_id INT PRIMARY KEY AUTO_INCREMENT,
    ingredient_id INT NOT NULL,
    transaction_type ENUM('purchase', 'usage', 'adjustment', 'waste') NOT NULL,
    quantity DECIMAL(10,2) NOT NULL,
    reference_type VARCHAR(50),
    reference_id INT,
    notes TEXT,
    created_by INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ingredient_id) REFERENCES ingredients(ingredient_id),
    FOREIGN KEY (created_by) REFERENCES users(user_id)
) ENGINE=InnoDB;

-- Attendance Table
CREATE TABLE attendance (
    attendance_id INT PRIMARY KEY AUTO_INCREMENT,
    employee_id INT NOT NULL,
    date DATE NOT NULL,
    time_in TIME,
    time_out TIME,
    hours_worked DECIMAL(5,2),
    status ENUM('present', 'late', 'absent', 'on_leave') NOT NULL,
    notes TEXT,
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id) ON DELETE CASCADE,
    UNIQUE KEY unique_employee_date (employee_id, date)
) ENGINE=InnoDB;

-- Schedules Table
CREATE TABLE schedules (
    schedule_id INT PRIMARY KEY AUTO_INCREMENT,
    employee_id INT NOT NULL,
    date DATE NOT NULL,
    shift_start TIME NOT NULL,
    shift_end TIME NOT NULL,
    branch VARCHAR(100) DEFAULT 'Main Branch',
    status ENUM('scheduled', 'completed', 'cancelled') DEFAULT 'scheduled',
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Payroll Table
CREATE TABLE payroll (
    payroll_id INT PRIMARY KEY AUTO_INCREMENT,
    employee_id INT NOT NULL,
    period_start DATE NOT NULL,
    period_end DATE NOT NULL,
    basic_salary DECIMAL(10,2) NOT NULL,
    benefits DECIMAL(10,2) DEFAULT 0,
    deductions DECIMAL(10,2) DEFAULT 0,
    net_pay DECIMAL(10,2) NOT NULL,
    payment_date DATE,
    status ENUM('pending', 'processed', 'paid') DEFAULT 'pending',
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id)
) ENGINE=InnoDB;

-- Customer Feedback Table
CREATE TABLE customer_feedback (
    feedback_id INT PRIMARY KEY AUTO_INCREMENT,
    customer_name VARCHAR(100),
    email VARCHAR(100),
    phone VARCHAR(20),
    feedback_type ENUM('complaint', 'suggestion', 'compliment') NOT NULL,
    category VARCHAR(50),
    message TEXT NOT NULL,
    rating INT CHECK (rating BETWEEN 1 AND 5),
    status ENUM('pending', 'reviewed', 'resolved') DEFAULT 'pending',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Loyalty Members Table
CREATE TABLE loyalty_members (
    member_id INT PRIMARY KEY AUTO_INCREMENT,
    member_code VARCHAR(20) UNIQUE NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(100),
    phone VARCHAR(20) NOT NULL,
    points INT DEFAULT 0,
    tier ENUM('bronze', 'silver', 'gold', 'platinum') DEFAULT 'bronze',
    joined_date DATE NOT NULL
) ENGINE=InnoDB;

-- Insert Sample Data

-- Admin User (password: admin123)
INSERT INTO users (username, password_hash, role, full_name, email, phone, status) VALUES
('admin', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIpKk6vppe', 'admin', 'System Administrator', 'admin@jollibee.com', '09171234567', 'active'),
('manager1', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIpKk6vppe', 'manager', 'John Manager', 'manager@jollibee.com', '09171234568', 'active'),
('staff1', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIpKk6vppe', 'staff', 'Jane Staff', 'staff@jollibee.com', '09171234569', 'active');

-- Sample Employees
INSERT INTO employees (user_id, employee_code, first_name, last_name, position, department, email, phone, salary, hire_date, status) VALUES
(1, 'EMP001', 'System', 'Administrator', 'Administrator', 'Management', 'admin@jollibee.com', '09171234567', 50000.00, '2024-01-01', 'active'),
(2, 'EMP002', 'John', 'Manager', 'Store Manager', 'Management', 'manager@jollibee.com', '09171234568', 35000.00, '2024-01-15', 'active'),
(3, 'EMP003', 'Jane', 'Staff', 'Cashier', 'Operations', 'staff@jollibee.com', '09171234569', 18000.00, '2024-02-01', 'active');

-- Sample Ingredients
INSERT INTO ingredients (ingredient_code, name, unit, stock_quantity, cost_per_unit, reorder_point, status) VALUES
('ING001', 'Chicken Breast', 'kg', 50.00, 180.00, 10.00, 'in_stock'),
('ING002', 'Rice', 'kg', 100.00, 45.00, 20.00, 'in_stock'),
('ING003', 'Cooking Oil', 'liters', 30.00, 120.00, 5.00, 'in_stock'),
('ING004', 'Flour', 'kg', 40.00, 35.00, 10.00, 'in_stock'),
('ING005', 'Tomato Sauce', 'liters', 25.00, 85.00, 5.00, 'in_stock'),
('ING006', 'Cheese', 'kg', 15.00, 250.00, 3.00, 'in_stock'),
('ING007', 'Lettuce', 'kg', 10.00, 60.00, 2.00, 'in_stock'),
('ING008', 'Buns', 'pcs', 200.00, 5.00, 50.00, 'in_stock');

-- Sample Recipes
INSERT INTO recipes (recipe_code, name, description, preparation_time) VALUES
('RCP001', 'Chickenjoy', 'Famous fried chicken', 15),
('RCP002', 'Jolly Spaghetti', 'Sweet-style spaghetti', 10),
('RCP003', 'Yumburger', 'Classic burger', 5),
('RCP004', 'Palabok', 'Filipino noodle dish', 12);

-- Sample Recipe Ingredients
INSERT INTO recipe_ingredients (recipe_id, ingredient_id, quantity_needed) VALUES
(1, 1, 0.25), -- Chickenjoy needs 0.25kg chicken
(1, 3, 0.05), -- Chickenjoy needs 0.05L oil
(1, 4, 0.10), -- Chickenjoy needs 0.10kg flour
(2, 5, 0.15), -- Spaghetti needs 0.15L sauce
(2, 6, 0.05), -- Spaghetti needs 0.05kg cheese
(3, 1, 0.10), -- Yumburger needs 0.10kg chicken
(3, 7, 0.02), -- Yumburger needs 0.02kg lettuce
(3, 8, 1.00); -- Yumburger needs 1 bun

-- Sample Menu Items
INSERT INTO menu_items (item_code, name, category, price, recipe_id, available, description) VALUES
('MENU001', 'Chickenjoy', 'Chicken', 89.00, 1, TRUE, 'Crispy fried chicken'),
('MENU002', 'Jolly Spaghetti', 'Pasta', 55.00, 2, TRUE, 'Sweet-style spaghetti'),
('MENU003', 'Yumburger', 'Burgers', 45.00, 3, TRUE, 'Classic burger'),
('MENU004', 'Palabok', 'Noodles', 65.00, 4, TRUE, 'Filipino noodle dish'),
('MENU005', 'Peach Mango Pie', 'Desserts', 35.00, NULL, TRUE, 'Sweet dessert'),
('MENU006', 'Coke', 'Drinks', 35.00, NULL, TRUE, 'Soft drink'),
('MENU007', 'Iced Tea', 'Drinks', 30.00, NULL, TRUE, 'Refreshing drink');

-- Sample Orders
INSERT INTO orders (order_number, customer_name, order_type, subtotal, tax, total, payment_method, status, created_by, created_at) VALUES
('ORD-20240101-1001', 'Juan Dela Cruz', 'dine_in', 178.00, 21.36, 199.36, 'cash', 'completed', 3, '2024-01-01 10:30:00'),
('ORD-20240101-1002', 'Maria Santos', 'takeout', 134.00, 16.08, 150.08, 'card', 'completed', 3, '2024-01-01 11:15:00'),
('ORD-20240101-1003', 'Pedro Garcia', 'delivery', 210.00, 25.20, 235.20, 'gcash', 'in_progress', 3, '2024-01-01 12:00:00');

-- Sample Order Items
INSERT INTO order_items (order_id, menu_item_id, quantity, unit_price, subtotal) VALUES
(1, 1, 2, 89.00, 178.00),
(2, 2, 1, 55.00, 55.00),
(2, 3, 1, 45.00, 45.00),
(2, 6, 1, 35.00, 35.00),
(3, 1, 1, 89.00, 89.00),
(3, 2, 1, 55.00, 55.00),
(3, 4, 1, 65.00, 65.00);

-- Sample Loyalty Members
INSERT INTO loyalty_members (member_code, full_name, email, phone, points, tier, joined_date) VALUES
('MEM001', 'Juan Dela Cruz', 'juan@email.com', '09171111111', 250, 'silver', '2024-01-01'),
('MEM002', 'Maria Santos', 'maria@email.com', '09172222222', 500, 'gold', '2024-01-15'),
('MEM003', 'Pedro Garcia', 'pedro@email.com', '09173333333', 100, 'bronze', '2024-02-01');

COMMIT;

-- Display success message
SELECT 'Database initialized successfully!' AS Status;
SELECT COUNT(*) AS UserCount FROM users;
SELECT COUNT(*) AS EmployeeCount FROM employees;
SELECT COUNT(*) AS IngredientCount FROM ingredients;
SELECT COUNT(*) AS MenuItemCount FROM menu_items;
