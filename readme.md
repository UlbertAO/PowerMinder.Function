# PowerMinder

A serverless reminder scheduling system built with Azure Functions and .NET 8. PowerMinder allows users to create and manage recurring reminders with email notifications, supporting multiple recurrence patterns including one-time, daily, weekly, monthly, and yearly schedules.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Project Structure](#project-structure)
- [Reminder Types](#reminder-types)
- [API & Usage](#api--usage)
- [Deployment](#deployment)
- [Development](#development)
- [License](#license)

## 🎯 Overview

PowerMinder is a background reminder service that runs as an Azure Function on a timer trigger (every 5 minutes). It checks for due reminders, sends email notifications to users, and automatically calculates the next trigger time for recurring reminders.

The system consists of two main components:
- **PowerMinder.Core** - Class library containing business logic, data models, and email services
- **PowerMinder.Function** - Azure Functions project hosting the timer-triggered reminder processor

## ✨ Features

### Reminder Scheduling
- **One-Time Reminders** - Single occurrence at a specific date/time
- **Daily Reminders** - Recur on selected days of the week at a specific time
- **Weekly Reminders** - Recur on a specific day of the week
- **Every N Weeks** - Recur at a specified interval (e.g., every 2 weeks)
- **Monthly Reminders** - Recur on a specific day of the month (supports "last day")
- **Yearly Reminders** - Recur on a specific month/day each year

### Notification System
- Email delivery via **SMTP** or **SendGrid**
- HTML email templates with placeholder substitution
- Test email mode for development
- Automatic retry and error logging

### Data Management
- Entity Framework Core with SQL Server
- Encrypted storage for sensitive user data (email, passwords)
- Two database contexts: reminders and user accounts
- Automatic next-trigger calculation after each execution

### Technical Highlights
- ⚡ Serverless Azure Functions (v4, isolated worker model)
- 🔒 Data encryption at rest for PII
- 🌍 Time zone-aware scheduling
- 📧 Dual email provider support (SMTP + SendGrid)
- 🔧 Dependency injection with scoped services
- 📊 Application Insights integration

## 🏗 Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        Azure Functions                          │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │              Timer Trigger (Every 5 min)                │   │
│  └─────────────────────────────────────────────────────────┘   │
│                            │                                    │
│                            ▼                                    │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │                    ReminderCore                         │   │
│  │  • GetTriggeredReminders()                              │   │
│  │  • Execute() → SendEmail() + SetNextTriggerOn()         │   │
│  │  • Save()                                               │   │
│  └─────────────────────────────────────────────────────────┘   │
│           │                              │                      │
│           ▼                              ▼                      │
│  ┌──────────────────┐          ┌──────────────────┐            │
│  │  EntityContext   │          │  AccountContext  │            │
│  │  (Reminders DB)  │          │  (Users DB)      │            │
│  └──────────────────┘          └──────────────────┘            │
│           │                              │                      │
│           ▼                              ▼                      │
│  ┌──────────────────┐          ┌──────────────────┐            │
│  │   SQL Server     │          │   SQL Server     │            │
│  │  PowerMinder DB  │          │   Account DB     │            │
│  └──────────────────┘          └──────────────────┘            │
│                            │                                    │
│                            ▼                                    │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │                    Email Service                        │   │
│  │  • SMTP (MailKit)                                       │   │
│  │  • SendGrid                                             │   │
│  └─────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
```

### Key Components

| Component | Responsibility |
|-----------|----------------|
| `ReminderFunction` | Azure Function entry point, timer trigger |
| `ReminderCore` | Business logic: scheduling, execution, persistence |
| `EntityContext` | EF Core DbContext for reminders |
| `AccountContext` | EF Core DbContext for users (with encryption) |
| `Utility` | Email sending, time zone conversion, user lookup |
| `General` | Reminder type helpers, date calculations |

## 📋 Prerequisites

- **.NET 8.0 SDK** or later
- **Azure Functions Core Tools** v4.x (for local development)
- **SQL Server** (local or remote) - two databases required:
  - PowerMinder database (reminders)
  - Account database (users)
- **Azure Subscription** (for deployment)
- **SendGrid Account** or **SMTP Server** (for email delivery)

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/UlbertAO/PowerMinder.Function.git
cd PowerMinder.Function
```

### 2. Configure Local Settings

Create `PowerMinder.Function/local.settings.json` (copy from template):

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  },
  "ConnectionStrings": {
    "PowerMinder_ConnectionString": "Server=localhost;Database=PowerMinder;User Id=sa;Password=YourPassword;TrustServerCertificate=True;",
    "Account_ConnectionString": "Server=localhost;Database=Account;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

### 3. Configure Application Settings

Update `PowerMinder.Function/appsettings.json` with your environment values:

```json
{
  "AppSettings": {
    "ConnectionStrings": {
      "PowerMinder_ConnectionString": "...",
      "Account_ConnectionString": "..."
    },
    "PowerMinderUrl": "https://your-app.azurewebsites.net",
    "Smtp": {
      "FromMail": "noreply@yourdomain.com",
      "SmtpServer": "smtp.yourdomain.com",
      "Port": 587,
      "UserName": "noreply@yourdomain.com",
      "Password": "your-smtp-password"
    },
    "SendGridAPIKey": "SG.your-sendgrid-api-key",
    "IsTestMail": true,
    "TestMailId": "developer@example.com"
  }
}
```

### 4. Build and Run Locally

```bash
# Restore dependencies
dotnet restore

# Build solution
dotnet build PowerMinder.Function.sln

# Run Azure Functions locally
cd PowerMinder.Function
func start
```

The function will execute every 5 minutes (configurable via cron expression in `ReminderFunction.cs`).

## ⚙️ Configuration

### Environment Variables / App Settings

| Setting | Description | Required |
|---------|-------------|----------|
| `ConnectionStrings:PowerMinder_ConnectionString` | SQL connection for reminders database | Yes |
| `ConnectionStrings:Account_ConnectionString` | SQL connection for user accounts database | Yes |
| `PowerMinderUrl` | Base URL for reminder links in emails | Yes |
| `Smtp:FromMail` | Sender email address | Yes* |
| `Smtp:SmtpServer` | SMTP server hostname | Yes* |
| `Smtp:Port` | SMTP port (typically 587) | Yes* |
| `Smtp:UserName` | SMTP username | Yes* |
| `Smtp:Password` | SMTP password | Yes* |
| `SendGridAPIKey` | SendGrid API key (alternative to SMTP) | Yes* |
| `IsTestMail` | Enable test mode (sends to TestMailId) | No (default: false) |
| `TestMailId` | Comma-separated test email addresses | No |
| `CookieDomain` | Domain for auth cookies | No |
| `CorsOrigin` | CORS allowed origins | No |
| `AccountUrl` | Account service URL | No |

*Either SMTP or SendGrid configuration is required for email delivery.

### Timer Schedule

The function runs on a CRON schedule defined in `ReminderFunction.cs`:

```csharp
[TimerTrigger("0 0/5 * * * *")]  // Every 5 minutes
```

CRON expression format: `{second} {minute} {hour} {day} {month} {day-of-week}`

Common schedules:
- `"0 */5 * * * *"` - Every 5 minutes
- `"0 0 * * * *"` - Every hour
- `"0 0 9 * * *"` - Daily at 9:00 AM

### Database Schema

The application expects the following tables (created via EF Core migrations):

**PowerMinder Database:**
- `Reminder` - Reminder definitions and scheduling data

**Account Database:**
- `User` - User accounts (with encrypted Email/Password)
- `UserToken` - Refresh tokens for authentication
- `UserSetting` - User preferences
- `DataProtectionKeys` - ASP.NET Core Data Protection keys

## 📁 Project Structure

```
PowerMinder.Function/
├── PowerMinder.Core/                 # Class library - core business logic
│   ├── Entity/                       # Data models & DbContexts
│   │   ├── AccountContext.cs         # User DB context with encryption
│   │   ├── EntityContext.cs          # Reminder DB context
│   │   ├── Reminder.cs               # Reminder entity (all types)
│   │   ├── User.cs                   # User DTO
│   │   ├── UserEntity.cs             # User DB entity (encrypted)
│   │   ├── UserSettingEntity.cs      # User settings
│   │   ├── UserTokenEntity.cs        # Auth tokens
│   │   ├── Enums.cs                  # ReminderTypeEnum, MonthEnum, etc.
│   │   ├── PowerMinderSettings.cs    # App settings configuration
│   │   ├── AppSettings.cs            # Base app settings
│   │   ├── BaseEntity.cs             # Base class with Guid Id
│   │   ├── Constants.cs              # Reminder type string constants
│   │   ├── EmailMessage.cs           # Email DTO
│   │   ├── EncryptionConverter.cs    # EF Core value converter for encryption
│   │   └── ScheduledTime.cs          # UI scheduling model
│   ├── Helpers/                      # Utility classes
│   │   ├── Utility.cs                # Email, time zones, user lookup
│   │   ├── General.cs                # Reminder type helpers, date math
│   │   ├── IUtility.cs               # Utility interface
│   │   ├── DateExtensions.cs         # String parsing extensions
│   │   └── ScheduledTime.cs          # Scheduling view model
│   ├── Templates/
│   │   └── ReminderEmail.html        # HTML email template
│   └── ReminderCore.cs               # Core reminder logic
│
├── PowerMinder.Function/             # Azure Functions project
│   ├── Program.cs                    # DI configuration, host builder
│   ├── ReminderFunction.cs           # Timer-triggered function
│   ├── appsettings.json              # Application configuration
│   ├── host.json                     # Functions host config
│   ├── local.settings.json           # Local development settings (gitignored)
│   └── Properties/
│       └── launchSettings.json       # VS launch profiles
│
├── PowerMinder.Function.sln          # Solution file
└── README.md                         # This file
```

## 🔄 Reminder Types

Each reminder type has specific configuration properties:

| Type | Enum Value | Required Properties | Description |
|------|------------|---------------------|-------------|
| One-Time | `OneTime` | `OneTimeDateTime` | Single occurrence |
| Daily | `Daily` | `DailyDays` (csv), `DailyTime` | Selected weekdays at specific time |
| Weekly | `Weekly` | `WeeklyDay`, `WeeklyTime` | Specific weekday |
| Every N Weeks | `EveryNWeeks` | `EveryNWeeksInterval`, `EveryNWeeksDateTime` | Recurring interval |
| Monthly | `Monthly` | `MonthlyDay` (1-31 or "last"), `MonthlyTime` | Specific day of month |
| Yearly | `Yearly` | `YearlyMonth`, `YearlyDay`, `YearlyTime` | Specific date annually |

### Example: Daily Reminder Configuration

```csharp
var reminder = new Reminder
{
    UserId = userId,
    ReminderType = ReminderTypeEnum.Daily,
    Title = "Daily Standup",
    Description = "Team standup meeting",
    DailyDays = "Monday,Tuesday,Wednesday,Thursday,Friday",
    DailyTime = new DateTime(2024, 1, 1, 9, 0, 0),  // 9:00 AM
    NextTriggerOn = DateTime.UtcNow,  // Will be calculated
    WarningRemindersCount = 1,
    WarningRemindersGap = 15,
    WarningRemindersGapType = WarningRemindersGapTypeEnum.Minutes
};
```

## 📡 API & Usage

### Timer Trigger Function

The function has no HTTP endpoints - it runs automatically on a schedule:

```csharp
[Function("ReminderFunction")]
public void Run([TimerTrigger("0 0/5 * * * *")] TimerInfo myTimer)
{
    _reminderCore.ExecuteTrigerredReminders();
}
```

### Core Operations (via ReminderCore)

```csharp
// Save a new or updated reminder
bool saved = reminderCore.Save(reminder);

// Calculate next trigger time
reminderCore.SetNextTriggerOn(reminder);

// Execute due reminders (called by timer)
reminderCore.ExecuteTrigerredReminders();

// Get reminders ready to trigger
var dueReminders = reminderCore.GetTriggeredReminders(DateTime.UtcNow);
```

### Email Template Placeholders

The HTML template (`Templates/ReminderEmail.html`) supports:

| Placeholder | Description |
|-------------|-------------|
| `{{Name}}` | User's full name |
| `{{Title}}` | Reminder title |
| `{{Description}}` | Reminder description |
| `{{EventDate}}` | Formatted trigger date/time |
| `{{ViewLink}}` | Link to view all reminders |
| `{{EditLink}}` | Link to edit this reminder |
| `{{DeleteLink}}` | Link to delete this reminder |

## 🚀 Deployment

### Azure Functions Deployment

1. **Create Azure Resources:**
   - Azure Function App (.NET 8, Isolated Worker)
   - Azure SQL Databases (or use existing SQL Server)
   - Application Insights (optional but recommended)
   - Storage Account (for Functions runtime)

2. **Configure Application Settings** in Azure Portal:
   - Add all settings from `appsettings.json` as Application Settings
   - Add connection strings in Connection Strings section
   - Set `AzureWebJobsStorage` to storage account connection string

3. **Deploy via Visual Studio / CLI / GitHub Actions:**

   **Visual Studio:**
   - Right-click `PowerMinder.Function` project → Publish
   - Target: Azure Function App (Windows)

   **Azure CLI:**
   ```bash
   cd PowerMinder.Function
   func azure functionapp publish <FunctionAppName>
   ```

   **GitHub Actions:** Create `.github/workflows/deploy.yml` (see below)

### Sample GitHub Actions Workflow

```yaml
name: Deploy to Azure Functions

on:
  push:
    branches: [main]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'
          
      - name: Restore
        run: dotnet restore PowerMinder.Function.sln
        
      - name: Build
        run: dotnet build PowerMinder.Function.sln --configuration Release --no-restore
        
      - name: Deploy to Azure Functions
        uses: Azure/functions-action@v1
        with:
          app-name: 'your-function-app-name'
          package: 'PowerMinder.Function'
          publish-profile: ${{ secrets.AZURE_FUNCTIONAPP_PUBLISH_PROFILE }}
```

## 🛠 Development

### Running Tests

```bash
# No test project currently exists
# Add tests in a separate PowerMinder.Tests project
```

### Code Style

- Follows .NET 8 conventions with nullable reference types enabled
- Uses implicit usings
- Entity Framework Core for data access
- Dependency injection via `Microsoft.Extensions.DependencyInjection`

### Adding New Reminder Types

1. Add enum value to `ReminderTypeEnum` in `Enums.cs`
2. Add properties to `Reminder` entity
3. Implement `Get{Type}_NextTriggerOn` in `ReminderCore.cs`
4. Add case to `SetNextTriggerOn` and `Execute` methods
5. Update `General.GetReminderTypeString` and `GetReminderTypeEnum`

### Database Migrations

```bash
# From PowerMinder.Core directory
dotnet ef migrations add InitialCreate --context EntityContext
dotnet ef migrations add InitialCreate --context AccountContext
dotnet ef database update --context EntityContext
dotnet ef database update --context AccountContext
```

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📞 Support

For issues and questions:
- Open a [GitHub Issue](https://github.com/UlbertAO/PowerMinder.Function/issues)
- Check existing issues for known problems

## 🔗 Related Links

- [Azure Functions Documentation](https://docs.microsoft.com/azure/azure-functions/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [SendGrid Email API](https://sendgrid.com/docs/api-reference/)
- [MailKit SMTP Library](https://github.com/jstedfast/MailKit)
