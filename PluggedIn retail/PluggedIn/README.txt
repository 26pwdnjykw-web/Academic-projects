# PLUGGED IN – Retail Management System

**Course:** IFS222E | **Group:** 12

PLUGGED IN is a retail system built in Visual Studio with C# and SQL. It has separate logins for an admin, a cashier and inventory staff.

## Tools used
- C# (Visual Studio)
- SQL (database in .mdf format, with a .sql backup script)

## How to run
1. Download or clone this repository.
2. Open the solution file (.sln) in Visual Studio.
3. Press **Start** (F5) to run the system.

No extra installations or packages are needed.

## Database
The system uses the included .mdf database file. If it fails to load, run the included .sql script to recreate the database.

## Demo logins
These accounts are for testing this project only.

| Role | Username | Password |
|------|----------|----------|
| Admin | admin | admin123 |
| Cashier | cashier | cashier123 |
| Inventory | inventory | inventory123 (or stock123) |

## Features
- **Staff login:** Role-based access for admin, cashier and inventory staff, each with their own username and password.
- **Product management:** Add, view and update the products the store sells.
- **Stock management:** Inventory staff can manage retail stock, such as checking quantities and updating stock levels.
- **Sales:** Cashiers can process sales and record them in the database.
