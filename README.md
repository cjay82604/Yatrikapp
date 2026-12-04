# Yatrik

Yatrik is an ASP.NET Web Forms (.NET Framework 4.7.2) hotel reservation system backed by Microsoft SQL Server (`YatrikDB`) via ADO.NET.

## Database Setup
1. Open `Setup/YatrikDB_Setup.sql` in SQL Server Management Studio (SSMS) or Visual Studio SQL Server Object Explorer (`(localdb)\MSSQLLocalDB`).
2. Execute the script to create the `YatrikDB` database, tables (`Users`, `Admins`, `Hotels`, `Bookings`, `Reviews`, `SavedHotels`, `ContactMessages`), and initial seed data.
3. Verify the `YatrikDB` connection string in `Yatrikapp/Web.config`:
   ```xml
   <add name="YatrikDB"
        connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YatrikDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;"
        providerName="System.Data.SqlClient" />
   ```

## Demo Credentials
- **Customer:** `j@gmail.com` / `password123`
- **Admin (`/Admin.aspx`):** `admin@yatrik.in` / `admin123`
