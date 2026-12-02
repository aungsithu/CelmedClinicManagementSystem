# 🏥 Celmed Clinic Management System

A full-featured **Windows desktop application** built with **C# WinForms** and **SQL Server** for managing clinic operations — patients, appointments, billing, prescriptions, lab orders, and drug inventory.

> Built for Celmed Clinic (Thailand) as a real-world production system.

---

## 📸 Features

### 🧑‍⚕️ Patient Management
- Full patient registration and profile management
- Patient search with **pagination** for fast loading
- Patient history: appointments, billing, prescriptions, lab orders, and packages

### 📅 Appointments & Calendar
- Book, edit, and cancel appointments with doctor assignment
- **Google Calendar sync** — pulls real-time events and color-codes them by doctor
- Auto-reconnect on startup if already authorized

### 💊 Drug Inventory
- Drug catalog with stock levels, cost, and sell price
- **Pagination** for large inventories
- Supports legacy Celmed drug codes (extracted from description field)
- Low stock alerts

### 📋 Prescriptions
- Create prescriptions linked to patients and doctors
- Frequency dropdown (Thai/English options)
- **Drug label printing** at 7.4cm × 4.4cm using label printer
- Label includes: clinic info, patient name, drug name, dosage, frequency, date

### 🧾 Billing & Invoices
- Itemized billing per patient visit
- **PDF invoice generation** matching Celmed's official Thai receipt format
- Silent print to configured invoice printer
- Billing list with **pagination**

### 🔬 Lab Orders
- Create and manage lab orders per patient
- Lab test catalog with pricing
- Status tracking: Pending → In Progress → Completed
- Visible in both patient detail view and global lab orders list

### 📊 Dashboard
- Two-column layout: charts (left) + today's appointments (right)
- Appointment count, revenue, and patient stats

### ⚙️ Settings
- Clinic name, address, license number
- Invoice printer selection
- Label printer selection + label size configuration
- Google Calendar sync toggle

### 🌐 Network / Multi-PC Support
- Central SQL Server on main PC
- Client PCs connect via IP with `ClientSetupForm`
- Per-PC connection config stored in `LocalConfig.json`

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| UI | C# WinForms (.NET 8) |
| Database | SQL Server (Microsoft.Data.SqlClient) |
| PDF Generation | iText7 |
| Printing | SumatraPDF (silent print) |
| Calendar Sync | Google Calendar API v3 |
| Architecture | DAL / Forms / Models separation |

---

## 📁 Project Structure

```
ClinicManagementSystem/
├── DAL/                        # Data Access Layer
│   ├── DBHelper.cs             # Connection factory
│   ├── PatientDAL.cs
│   ├── BillingDAL.cs
│   ├── DrugDAL.cs
│   ├── LabOrderDAL.cs
│   ├── InvoiceGenerator.cs     # PDF receipt (Thai format)
│   └── DrugLabelGenerator.cs  # Drug label PDF (74×44mm)
├── Database/
│   ├── GoogleCalendarService.cs
│   └── AppSettings.cs
├── Forms/
│   ├── Form1.cs                # Main shell + navigation
│   ├── PatientDetailForm.cs
│   ├── LabOrderForm.cs
│   ├── PrescriptionForm.cs
│   ├── DrugForm.cs
│   ├── SettingsForm.cs
│   └── ClientSetupForm.cs      # Network client setup
├── Models/
│   ├── Patient.cs
│   ├── Drug.cs
│   ├── Billing.cs
│   ├── LabOrder.cs
│   └── GoogleCalendarEvent.cs
└── LocalConfig.json            # Per-PC connection string (gitignored)
```

---

## 🚀 Getting Started

### Prerequisites
- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express or higher)
- [SumatraPDF](https://www.sumatrapdfreader.org/) (for silent printing)
- Google Calendar API credentials (optional, for calendar sync)

### Setup

1. **Clone the repo**
   ```bash
   git clone https://github.com/YOUR_USERNAME/CelmedClinicManagementSystem.git
   cd CelmedClinicManagementSystem
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Set up the database**
   - Create a new SQL Server database (e.g., `CelmedClinicDB`)
   - Run the SQL scripts in `/Database/` to create tables

4. **Configure connection string**
   - Run the app — it will prompt you to enter connection details
   - Or create `LocalConfig.json` manually:
     ```json
     {
       "ConnectionString": "Server=YOUR_SERVER;Database=CelmedClinicDB;User Id=sa;Password=YOUR_PASSWORD;"
     }
     ```

5. **Build and run**
   ```bash
   dotnet run
   ```

---

## 🖨️ Printing Setup

- Install **SumatraPDF** and note the path (default: `C:\Program Files\SumatraPDF\SumatraPDF.exe`)
- In Settings, select your **Invoice Printer** and **Label Printer**
- Label size is configurable (default: 74mm × 44mm)

---

## 📅 Google Calendar Sync

1. Enable Google Calendar API in [Google Cloud Console](https://console.cloud.google.com/)
2. Download `credentials.json` and place it in the app folder
3. Click **Sync Google Calendar** in the Calendar page
4. Authorize once — token is saved for future sessions

---

## 🔒 Security Notes

- `LocalConfig.json` and `credentials.json` are excluded from Git (see `.gitignore`)
- Never commit database passwords or API keys

---

## 👨‍💻 Developer

**Aiden**  
Built as a real-world clinic management solution for Celmed Clinic, Thailand.

---

## 📄 License

This project is for portfolio and demonstration purposes.
