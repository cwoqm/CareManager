# 🏥 介護報告書管理システム (CareReportManager)

## 🎯 概要
地域の福祉事務所向けの高齢者介護報告書を管理するWebアプリケーションです。
ASP.NET MVC、Entity Framework、SQL Serverを使用して構築されています。

---

## 📐 主な機能
- **利用者管理**: 利用者の追加、編集、削除、閲覧
- **日次介護記録**: 各利用者に紐づく介護記録の作成
- **記録履歴確認**: 利用者ごとの記録履歴の表示
- **レスポンシブデザイン**: デスクトップ・モバイル対応
- **日本語UI**: 介護現場に適した日本語インターフェース

---

## 🧱 技術スタック
- **.NET 8** / ASP.NET MVC
- **Entity Framework Core** (データアクセス)
- **SQL Server** (LocalDB：開発用)
- **Bootstrap 5** (レスポンシブUI)
- **Font Awesome** (アイコン)
- **Noto Sans JP** (日本語フォント)

---

## 📦 Project Structure

```
CareReportManager/
│
├── Controllers/
│   ├── PatientController.cs      # Patient management operations
│   └── ReportController.cs       # Care report operations
│
├── Models/
│   ├── Patient.cs               # Patient entity model
│   ├── CareReport.cs            # Care report entity model
│   └── ApplicationDbContext.cs  # Entity Framework context
│
├── Views/
│   ├── Patient/
│   │   ├── Index.cshtml         # Patient list
│   │   ├── Create.cshtml        # Add new patient
│   │   ├── Edit.cshtml          # Edit patient
│   │   ├── Details.cshtml       # Patient details & recent reports
│   │   └── Delete.cshtml        # Delete confirmation
│   ├── Report/
│   │   ├── Create.cshtml        # Create care report
│   │   ├── Edit.cshtml          # Edit care report
│   │   ├── Details.cshtml       # Care report details
│   │   ├── Delete.cshtml        # Delete confirmation
│   │   └── PatientReports.cshtml # All reports for a patient
│   └── Shared/
│       └── _Layout.cshtml       # Main layout with navigation
│
├── Migrations/                  # Entity Framework migrations
├── wwwroot/                     # Static files (CSS, JS, images)
├── .github/
│   └── copilot-instructions.md  # GitHub Copilot instructions
├── appsettings.json             # Configuration including DB connection
├── Program.cs                   # Application startup
└── README.md                    # This file
```

---

## 🚀 Getting Started

### Prerequisites
- **.NET 8 SDK** or later
- **Visual Studio 2022** or **Visual Studio Code**
- **SQL Server LocalDB** (included with Visual Studio)

### Setup Instructions

1. **Clone or download** the project to your local machine

2. **Navigate to the project directory**:
   ```bash
   cd CareReportManager
   ```

3. **Restore NuGet packages**:
   ```bash
   dotnet restore
   ```

4. **Update the database** (creates the database and applies migrations):
   ```bash
   dotnet ef database update
   ```

5. **Run the application**:
   ```bash
   dotnet run
   ```

6. **Open your browser** and navigate to `https://localhost:5001` or the URL shown in the terminal

---

## 📋 Usage Guide

### Managing Patients
1. **View all patients**: The home page shows a list of all registered patients
2. **Add new patient**: Click "Add New Patient" and fill in the required information
3. **Edit patient**: Click the edit icon next to any patient
4. **View patient details**: Click the eye icon to see detailed information and recent reports
5. **Delete patient**: Click the delete icon (this will also delete all associated reports)

### Managing Care Reports
1. **Create new report**: From the patient list, click the "+" icon or go to patient details and click "Add Care Report"
2. **View all reports for a patient**: Click the file icon next to a patient or go to patient details
3. **Edit existing report**: From the reports list, click the edit icon
4. **View report details**: Click the eye icon to see the full report
5. **Delete report**: Click the delete icon with confirmation

### Care Report Sections
- **Morning/Afternoon/Evening Care**: Activities and care provided during each period
- **Medications Given**: Record of all medications administered
- **Meals Provided**: Information about meals and nutrition
- **Physical Condition**: Assessment of the patient's physical state
- **Mental State**: Observations about the patient's mental and emotional condition
- **Vital Signs**: Blood pressure, heart rate, temperature, etc.
- **Special Notes**: Any additional important observations
- **Incidents**: Record of falls, accidents, or unusual events

---

## 🗄️ Database Schema

### Patients Table
- `Id` (Primary Key)
- `FirstName`, `LastName`
- `DateOfBirth`, `Gender`
- `Address`, `PhoneNumber`
- `EmergencyContact`, `EmergencyContactPhone`
- `MedicalNotes`
- `RegistrationDate`

### CareReports Table
- `Id` (Primary Key)
- `PatientId` (Foreign Key)
- `ReportDate`, `CaregiverName`
- `MorningCare`, `AfternoonCare`, `EveningCare`
- `MedicationsGiven`, `MealsProvided`
- `PhysicalCondition`, `MentalState`
- `VitalSigns`, `SpecialNotes`, `Incidents`
- `CreatedAt`, `UpdatedAt`

---

## 🔧 Configuration

### Database Connection
The application uses SQL Server LocalDB by default. The connection string is in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CareReportManagerDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

To use a different SQL Server instance, update the connection string accordingly.

---

## 🎨 Customization

### Styling
- The application uses **Bootstrap 5** for responsive design
- **Font Awesome** icons are included via CDN
- Custom styles can be added to `wwwroot/css/site.css`

### Adding New Features
- Controllers follow standard MVC patterns
- Entity Framework handles data access
- Views use Razor syntax with Bootstrap components

---

## 🛠️ Development Commands

```bash
# Run the application
dotnet run

# Build the project
dotnet build

# Create a new migration
dotnet ef migrations add [MigrationName]

# Update database with migrations
dotnet ef database update

# Remove the last migration
dotnet ef migrations remove
```

---

## 📝 Contributing

1. Fork the project
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

---

## 📄 License

This project is intended for educational and demonstration purposes. Feel free to use and modify as needed for your specific requirements.

---

## 🤝 Support

If you encounter any issues or have questions about the project:
1. Check the terminal output for error messages
2. Ensure all NuGet packages are properly restored
3. Verify that the database connection string is correct
4. Make sure SQL Server LocalDB is installed and running

---

**Happy coding! 🚀**
