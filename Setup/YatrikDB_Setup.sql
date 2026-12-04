-- =========================================================================
-- DATABASE CREATION & SETUP SCRIPT FOR YATRIK HOTEL RESERVATION SYSTEM
-- Target RDBMS: Microsoft SQL Server (LocalDB / Express / Enterprise)
-- =========================================================================

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'YatrikDB')
BEGIN
    CREATE DATABASE YatrikDB;
END
GO

USE YatrikDB;
GO

-- 1. USERS TABLE
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) UNIQUE NOT NULL,
        Password NVARCHAR(255) NOT NULL,
        Mobile NVARCHAR(20) NULL,
        Location NVARCHAR(100) DEFAULT 'India',
        Status NVARCHAR(20) DEFAULT 'Active',
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END;

-- 2. ADMINS TABLE
IF OBJECT_ID('dbo.Admins', 'U') IS NULL
BEGIN
    CREATE TABLE Admins (
        AdminId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) UNIQUE NOT NULL,
        Password NVARCHAR(255) NOT NULL,
        Phone NVARCHAR(20) NULL,
        Location NVARCHAR(100) NULL,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END;

-- 3. HOTELS TABLE
IF OBJECT_ID('dbo.Hotels', 'U') IS NULL
BEGIN
    CREATE TABLE Hotels (
        HotelId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        City NVARCHAR(100) NOT NULL,
        State NVARCHAR(100) NULL,
        Location NVARCHAR(200) NULL,
        Description NVARCHAR(MAX) NULL,
        Price DECIMAL(18,2) NOT NULL,
        Rating DECIMAL(2,1) DEFAULT 4.5,
        ReviewsCount INT DEFAULT 0,
        ImageUrl NVARCHAR(500) NULL,
        IsFullyBooked BIT DEFAULT 0,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END;

-- 4. BOOKINGS TABLE
IF OBJECT_ID('dbo.Bookings', 'U') IS NULL
BEGIN
    CREATE TABLE Bookings (
        BookingId NVARCHAR(20) PRIMARY KEY,
        UserId INT NULL CONSTRAINT FK_Bookings_User FOREIGN KEY REFERENCES Users(UserId) ON DELETE SET NULL,
        HotelId INT NOT NULL CONSTRAINT FK_Bookings_Hotel FOREIGN KEY REFERENCES Hotels(HotelId) ON DELETE CASCADE,
        GuestName NVARCHAR(100) NOT NULL,
        GuestEmail NVARCHAR(150) NOT NULL,
        GuestPhone NVARCHAR(20) NULL,
        CheckInDate DATE NOT NULL,
        CheckOutDate DATE NOT NULL,
        Nights INT NOT NULL,
        Guests INT DEFAULT 1,
        Rooms INT DEFAULT 1,
        BaseRate DECIMAL(18,2) NOT NULL,
        SubTotal DECIMAL(18,2) NOT NULL,
        TaxAmount DECIMAL(18,2) NOT NULL,
        TotalAmount DECIMAL(18,2) NOT NULL,
        PaymentMethod NVARCHAR(50) DEFAULT 'Pay at hotel',
        Status NVARCHAR(30) DEFAULT 'Confirmed',
        BookingDate DATETIME DEFAULT GETDATE()
    );
END;

-- 5. REVIEWS TABLE
IF OBJECT_ID('dbo.Reviews', 'U') IS NULL
BEGIN
    CREATE TABLE Reviews (
        ReviewId INT IDENTITY(1,1) PRIMARY KEY,
        HotelId INT NOT NULL CONSTRAINT FK_Reviews_Hotel FOREIGN KEY REFERENCES Hotels(HotelId) ON DELETE CASCADE,
        UserId INT NULL CONSTRAINT FK_Reviews_User FOREIGN KEY REFERENCES Users(UserId) ON DELETE SET NULL,
        GuestName NVARCHAR(100) NOT NULL,
        GuestEmail NVARCHAR(150) NULL,
        Rating INT CHECK (Rating >= 1 AND Rating <= 5),
        Comment NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Published',
        HelpfulCount INT DEFAULT 0,
        ReviewDate DATETIME DEFAULT GETDATE()
    );
END;

-- 6. SAVED HOTELS (WISHLIST)
IF OBJECT_ID('dbo.SavedHotels', 'U') IS NULL
BEGIN
    CREATE TABLE SavedHotels (
        SavedId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL CONSTRAINT FK_Saved_User FOREIGN KEY REFERENCES Users(UserId) ON DELETE CASCADE,
        HotelId INT NOT NULL CONSTRAINT FK_Saved_Hotel FOREIGN KEY REFERENCES Hotels(HotelId) ON DELETE CASCADE,
        SavedAt DATETIME DEFAULT GETDATE(),
        CONSTRAINT UQ_Saved_User_Hotel UNIQUE(UserId, HotelId)
    );
END;

-- 7. CONTACT MESSAGES
IF OBJECT_ID('dbo.ContactMessages', 'U') IS NULL
BEGIN
    CREATE TABLE ContactMessages (
        MessageId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(20) NULL,
        Subject NVARCHAR(150) NULL,
        Message NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Unread',
        SubmittedAt DATETIME DEFAULT GETDATE()
    );
END;

-- INDEXES FOR FAST QUERYING
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Bookings_UserId')
    CREATE NONCLUSTERED INDEX IX_Bookings_UserId ON Bookings(UserId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Bookings_HotelId')
    CREATE NONCLUSTERED INDEX IX_Bookings_HotelId ON Bookings(HotelId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Reviews_HotelId')
    CREATE NONCLUSTERED INDEX IX_Reviews_HotelId ON Reviews(HotelId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SavedHotels_UserId')
    CREATE NONCLUSTERED INDEX IX_SavedHotels_UserId ON SavedHotels(UserId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Hotels_Category')
    CREATE NONCLUSTERED INDEX IX_Hotels_Category ON Hotels(Category);
GO

-- =========================================================================
-- INITIAL SEED DATA
-- =========================================================================

-- Demo Users & Admin
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'j@gmail.com')
BEGIN
    INSERT INTO Users (FullName, Email, Password, Mobile, Location, Status)
    VALUES ('Arjun Sharma', 'j@gmail.com', 'password123', '+91 98765 43210', 'India', 'Active');
END;

IF NOT EXISTS (SELECT 1 FROM Admins WHERE Email = 'admin@yatrik.in')
BEGIN
    INSERT INTO Admins (FullName, Email, Password, Phone, Location)
    VALUES ('Admin User', 'admin@yatrik.in', 'admin123', '+91 98000 00001', 'Mumbai, Maharashtra');
END;

-- Demo Hotels
IF NOT EXISTS (SELECT 1 FROM Hotels)
BEGIN
    SET IDENTITY_INSERT dbo.Hotels ON;
    INSERT INTO Hotels (HotelId, Name, Category, City, State, Location, Price, Rating, ReviewsCount, ImageUrl, IsFullyBooked)
    VALUES 
    (1, 'Haveli by the Lake', 'Heritage', 'Udaipur', 'Rajasthan', 'Udaipur, Rajasthan', 8500.00, 4.9, 204, 'https://images.unsplash.com/photo-1599661046289-e31897846e41?auto=format&fit=crop&w=600&q=80', 0),
    (2, 'Rann Desert Camp', 'Heritage', 'Bhuj', 'Gujarat', 'Bhuj, Gujarat', 12000.00, 4.9, 112, 'https://images.unsplash.com/photo-1509316975850-ff9c5deb0cd9?auto=format&fit=crop&w=600&q=80', 0),
    (3, 'Jaipur Palace View', 'Heritage', 'Jaipur', 'Rajasthan', 'Jaipur, Rajasthan', 7200.00, 4.8, 178, 'https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=600&q=80', 1),
    (4, 'Himalayan Nest', 'Mountain Lodge', 'Manali', 'Himachal Pradesh', 'Manali, Himachal Pradesh', 4500.00, 4.8, 143, 'https://images.unsplash.com/photo-1506744038136-46273834b3fb?auto=format&fit=crop&w=600&q=80', 0),
    (5, 'Backwater Villa', 'Resort', 'Alleppey', 'Kerala', 'Alleppey, Kerala', 7500.00, 4.8, 187, 'https://images.unsplash.com/photo-1540555700478-4be289fbecef?auto=format&fit=crop&w=600&q=80', 0),
    (6, 'Corbett Jungle Stay', 'Resort', 'Jim Corbett', 'Uttarakhand', 'Jim Corbett, Uttarakhand', 9500.00, 4.8, 98, 'https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=600&q=80', 1),
    (7, 'Spice Garden Resort', 'Resort', 'Munnar', 'Kerala', 'Munnar, Kerala', 5200.00, 4.7, 196, 'https://images.unsplash.com/photo-1514933651103-005eec06c04b?auto=format&fit=crop&w=600&q=80', 0),
    (8, 'Marina Heritage Mumbai', 'City Hotel', 'Colaba', 'Maharashtra', 'Colaba, Maharashtra', 9800.00, 4.7, 209, 'https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?auto=format&fit=crop&w=600&q=80', 0),
    (9, 'Rishikesh River Lodge', 'Resort', 'Rishikesh', 'Uttarakhand', 'Rishikesh, Uttarakhand', 4200.00, 4.7, 241, 'https://images.unsplash.com/photo-1544551763-46a013bb70d5?auto=format&fit=crop&w=600&q=80', 0),
    (10, 'Royal Sands Goa', 'Beach Resort', 'Calangute', 'Goa', 'Calangute, Goa', 6800.00, 4.6, 312, 'https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=600&q=80', 0),
    (11, 'Coorg Mist Retreat', 'Mountain Lodge', 'Madikeri', 'Karnataka', 'Madikeri, Karnataka', 5800.00, 4.6, 138, 'https://images.unsplash.com/photo-1618773928121-c32242e63f39?auto=format&fit=crop&w=600&q=80', 0),
    (12, 'Pondicherry French Quarter Inn', 'City Hotel', 'White Town', 'Puducherry', 'White Town, Puducherry', 5500.00, 4.5, 204, 'https://images.unsplash.com/photo-1566665797739-1674de7a421a?auto=format&fit=crop&w=600&q=80', 0);
    SET IDENTITY_INSERT dbo.Hotels OFF;
END;
GO

-- Demo Bookings & Reviews
DECLARE @DemoUserId INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'j@gmail.com');

IF NOT EXISTS (SELECT 1 FROM Bookings) AND @DemoUserId IS NOT NULL
BEGIN
    INSERT INTO Bookings (BookingId, UserId, HotelId, GuestName, GuestEmail, GuestPhone, CheckInDate, CheckOutDate, Nights, Guests, Rooms, BaseRate, SubTotal, TaxAmount, TotalAmount, PaymentMethod, Status, BookingDate)
    VALUES
    ('YT-6530', @DemoUserId, 1, 'Arjun Sharma', 'j@gmail.com', '+91 98765 43210', '2027-02-08', '2027-02-23', 15, 2, 1, 8500, 127500, 15300, 142800, 'Pay at hotel', 'Confirmed', GETDATE()),
    ('YT-7470', @DemoUserId, 2, 'Arjun Sharma', 'j@gmail.com', '+91 98765 43210', '2027-01-15', '2027-01-16', 1, 2, 1, 12000, 12000, 1440, 13440, 'Pay at hotel', 'Confirmed', GETDATE());
END;

IF NOT EXISTS (SELECT 1 FROM Reviews)
BEGIN
    INSERT INTO Reviews (HotelId, UserId, GuestName, GuestEmail, Rating, Comment, Status, HelpfulCount, ReviewDate)
    VALUES
    (1, @DemoUserId, 'Priya Sharma', 'priya.s@gmail.com', 5, 'Absolutely magical. The lake view, the staff, the heritage ambience — Yatrik made it all so easy to book. Will stay again!', 'Published', 0, '2026-07-10'),
    (10, @DemoUserId, 'Rahul Mehta', 'rahul.m@gmail.com', 4, 'Great beach resort. Clean rooms and fantastic seafood. The pool could be better maintained but overall a wonderful trip.', 'Published', 0, '2026-06-28'),
    (7, @DemoUserId, 'Anjali Nair', 'anjali.n@gmail.com', 5, 'Woke up to misty tea gardens every morning. The Ayurvedic massage was the highlight. Pure Kerala magic.', 'Published', 0, '2026-06-15');
END;
GO
