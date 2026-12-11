# LodgeLink – Guesthouse Management System

A C# Windows Forms guesthouse management system designed to simplify guest registration, room management, bookings, payment processing and business reporting through an integrated SQL Server database.

## About the Project

LodgeLink is a desktop-based management application developed to help guesthouse administrators manage essential accommodation operations from one centralised system.

The application combines a user-friendly Windows Forms interface with a relational SQL Server database to support efficient record management, booking administration and financial tracking.

## Features

### Dashboard
- Overview of key guesthouse statistics.
- Recent bookings display.
- Database connectivity monitoring.
- Quick navigation between application modules.

### Guest Management
- Register new guests.
- View and search guest records.
- Validate guest information.
- Store guest information in SQL Server.

### Room Management
- Add and manage rooms.
- Define room types, capacity and pricing.
- Manage room availability and status.
- Search and filter room records.

### Booking Management
- Create guest bookings.
- Check room availability.
- Prevent overlapping confirmed bookings.
- Validate room capacity and booking dates.
- Calculate booking totals.

### Payment Management
- Record guest payments.
- Support partial and full payments.
- Track outstanding balances.
- Automatically update booking payment status.

### Reports
- View guesthouse performance statistics.
- Track revenue received.
- Monitor outstanding payments.
- View monthly revenue.
- Review recent bookings.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| Windows Forms | Desktop user interface |
| .NET Framework 4.7.2 | Application framework |
| Microsoft SQL Server | Relational database |
| Microsoft SQL Server Management Studio | Database management |
| Microsoft.Data.SqlClient | Database connectivity |
| Visual Studio | Development environment |

## Database Design

LodgeLink uses a relational database called `LodgeLinkDB`.

The database consists of four main tables:

- **Guests** – Stores guest information.
- **Rooms** – Stores room details, capacity, pricing and availability.
- **Bookings** – Stores booking information and links guests to rooms.
- **Payments** – Stores payment transactions associated with bookings.

The database uses primary keys, foreign keys, identity columns and constraints to maintain data integrity.

## Getting Started

### Prerequisites

Before running LodgeLink, ensure you have:

- Visual Studio with C# Windows Forms development support.
- .NET Framework 4.7.2.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

### Installation

1. Clone or download this repository.
2. Open the LodgeLink solution in Visual Studio.
3. Restore the required NuGet packages.
4. Open SQL Server Management Studio.
5. Create a database named `LodgeLinkDB`.
6. Execute the database schema script located in the `Database` folder.
7. Open `App.config` and verify that the SQL Server connection string matches your local SQL Server configuration.
8. Build and run the application from Visual Studio.

### Database Connection

The application uses Windows Authentication to connect to SQL Server.

The connection string is configured in `App.config`. Update the server name if your SQL Server instance uses a different configuration.
## Application Screenshots

## Application Screenshots

### Dashboard
![Dashboard](LodgeLink/Screenshots/Dashboard.png)

### Guest Management
![Guest Management](LodgeLink/Screenshots/Guest.png)

### Room Management
![Room Management](LodgeLink/Screenshots/Rooms.png)

### Booking Management
![Booking Management](LodgeLink/Screenshots/Bookings.png)

### Payments
![Payments](LodgeLink/Screenshots/Payments.png)

### Reports
![Reports](LodgeLink/Screenshots/Reports.png)

## Project Structure

```text
LodgeLink/
│
├── Forms/
│   ├── FrmDashboard.cs
│   ├── FrmGuests.cs
│   ├── FrmRooms.cs
│   ├── FrmBookings.cs
│   ├── FrmPayments.cs
│   └── FrmReports.cs
│
├── Models/
│   ├── Guest.cs
│   ├── Room.cs
│   ├── Booking.cs
│   └── Payment.cs
│
├── Repositories/
│   ├── GuestRepository.cs
│   ├── RoomRepository.cs
│   ├── BookingRepository.cs
│   ├── PaymentRepository.cs
│   └── ReportRepository.cs
│
├── Database/
│   └── LodgeLinkDB.sql
│
├── DatabaseHelper.cs
├── App.config
└── Program.cs
```

*The structure above describes the main project components; folder placement should match the actual repository.*

## Project Status

LodgeLink has implemented its core guesthouse management modules, including guest, room, booking, payment and reporting functionality.

Further improvements and enhancements may be introduced as development continues.

## Author

**Ntiyiso Mlambo**

- GitHub: [@buildwithntiyiso](https://github.com/buildwithntiyiso)
- LinkedIn: [Ntiyiso Mlambo](https://www.linkedin.com/in/ntiyiso-mlambo-76a302454/)

---

*Developed as a practical software development and information systems portfolio project.*
