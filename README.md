# ☕ Cafe Management System

A comprehensive C# Windows Forms application designed to manage cafe operations. This system features dual interfaces for **Administrators** (inventory & user management) and **Cashiers** (POS & billing), backed by a MySQL database.

## 🚀 Features

### 🔐 Admin Module
* **Dashboard:** Real-time overview of business performance (`AdminDashboardForm`).
* **User Management:** Add and manage staff accounts (`AdminAddUsers`).
* **Inventory Control:** Add, update, and delete products with image support (`AdminAddProducts`).
* **Secure Login:** Role-based authentication.

### 🏪 Cashier Module
* **Point of Sale (POS):** efficient order processing interface (`cashierOrderForm`).
* **Customer Tracking:** Manage customer details during checkout (`cashierCustomerForm`).
* **Receipt Generation:** Automated billing calculation.
* **Order History:** View and track past transactions.

## 🛠️ Technology Stack
* **Language:** C# (.NET Framework)
* **GUI:** Windows Forms (WinForms)
* **Database:** MySQL
* **IDE:** Visual Studio

## 📂 Project Structure
* **SQL/**: Contains the database schema (e.g., `dbo.users`).
* **product_directory/**: Stores product images locally.
* **Resources/**: Application icons and assets.
* **Connection:** Uses `MysqlConnection.cs` for database connectivity.

## ⚙️ Setup & Installation

1. **Clone the Repository**
   ```bash
   git clone [https://github.com/maheladissanayaka/C--Cafe-Management-System-.git](https://github.com/maheladissanayaka/C--Cafe-Management-System-.git)