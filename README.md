# 🛢️ GasStation - Smart Fuel Management System

A modern ASP.NET Core MVC application for managing gas stations, fuel inventory, and customer orders with a professional, responsive frontend.

## ✨ Features

### Core Functionality
- **Station Management**: Register and manage multiple gas stations
- **Product Management**: Add and manage fuel products with pricing
- **Order Management**: Create and track fuel orders
- **Queue System**: View real-time queue density and order status
- **Role-Based Access Control**: Support for SuperAdmin, Manager, Pumper, and Customer roles

### Modern Frontend
- **Responsive Design**: Mobile-first approach using Bootstrap 5
- **Professional UI**: Modern gradient cards, smooth animations, and hover effects
- **Icon Integration**: Font Awesome icons throughout the application
- **Modern Forms**: Clean, accessible form styling with validation
- **Data Visualization**: Fuel level indicators with status colors
- **Status Indicators**: Real-time order and queue status display

### User Management
- **User Registration**: Separate registration flows for different user types
- **Authentication**: Secure login with role-based authorization
- **Password Management**: Secure password change functionality
- **User Profiles**: Manage user information and preferences

## 🏗️ Architecture

### Technology Stack
- **Framework**: ASP.NET Core 9.0
- **Language**: C#
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Frontend**: HTML5, CSS3, Bootstrap 5, JavaScript
- **Icons**: Font Awesome 6.4

### Project Structure
```
GasStation/
├── Controllers/          # MVC Controllers
├── Models/               # Data Models
├── Views/                # Razor Views
│   ├── Account/         # Authentication pages
│   ├── Station/         # Station management views
│   ├── Product/         # Product management views
│   ├── Order/           # Order management views
│   ├── Manager/         # Manager-specific views
│   └── SuperAdmin/      # Admin-specific views
├── Data/                # Database context
├── Migrations/          # EF Core migrations
├── ViewModels/          # View models
├── wwwroot/             # Static files (CSS, JS, images)
└── Program.cs           # Application entry point
```

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK or later
- SQL Server 2019 or later
- Visual Studio 2022 or Visual Studio Code
- Git

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/b-r-oo-k88/GasStation.git
cd GasStation
```

2. **Navigate to project directory**
```bash
cd GasStation
```

3. **Update connection string** (if needed)
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS; Database=GasMapDB;Trusted_Connection=True; TrustServerCertificate=True;"
  }
}
```

4. **Apply database migrations**
```bash
dotnet ef database update
```

5. **Run the application**
```bash
dotnet run
```

The application will start at `http://localhost:5093`

## 📝 Configuration

### Default Roles
- **SuperAdmin**: Full system access, can manage stations and users
- **Manager**: Manage a specific station and its pumpers
- **Pumper**: Operate fuel pumps and process orders
- **Customer**: Place and track fuel orders

### Database
The application uses SQL Server with Entity Framework Core. Initial roles and default data are seeded in `Program.cs`.

## 🎨 UI/UX Features

### Modern Design Elements
- **Gradient Headers**: Eye-catching gradient backgrounds on page headers
- **Card-Based Layout**: Clean card components with shadows and hover effects
- **Color Scheme**: Professional blue (#1e40af) primary with amber secondary
- **Responsive Grid**: Auto-adjusting layouts for all screen sizes
- **Form Validation**: Real-time validation with clear error messages
- **Status Badges**: Color-coded badges for quick status identification

### Pages Included
- ✅ Login & Register
- ✅ Change Password
- ✅ Station Listing & Details
- ✅ Product Management
- ✅ Order Creation & Tracking
- ✅ Queue Density Display
- ✅ Manager Registration
- ✅ Role-based Dashboards

## 🛠️ Development

### Build
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

### Watch Mode
```bash
dotnet watch run
```

## 📦 Dependencies

Key NuGet packages:
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Bootstrap (via CDN)
- Font Awesome (via CDN)

## 🔒 Security

- ASP.NET Core Identity for authentication
- Role-based authorization
- Password hashing
- CSRF protection
- SQL injection prevention (parameterized queries)
- HTTPS ready

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Author

**Henok7777**
- GitHub: [@b-r-oo-k88](https://github.com/b-r-oo-k88)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📞 Support

For support, open an issue on GitHub or contact the project maintainer.

## 🎯 Future Enhancements

- [ ] Real-time notifications using SignalR
- [ ] Mobile app (iOS/Android)
- [ ] Payment integration
- [ ] Advanced analytics dashboard
- [ ] Fuel price forecasting
- [ ] Multi-language support
- [ ] SMS alerts for orders
- [ ] Admin reports and statistics

---

⭐ If you like this project, please give it a star!
