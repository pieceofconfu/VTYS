# VTYS

**SanayiUyg** — A C# **Windows Forms (.NET)** automotive repair shop and service-center management desktop application backed by **Microsoft SQL Server** (`SanayiDB`), developed for a Database Management Systems (*Veri Tabanı Yönetim Sistemleri — VTYS*) course.

---

## Features

- **Executive KPI Dashboard (`FrmNavigator`):** Displays live metrics queried directly from SQL Server upon startup and after every module closes:
  - Active vehicles currently in service (`IsEmirleri` where `CikisTarihi IS NULL`)
  - Critical low-stock spare parts (`Parcalar` where `StokAdedi < 20`)
  - Today's total revenue (`Faturalar` sum of `GenelToplam` for current date)
  - Total registered customers (`Musteriler`)
- **Customer & Vehicle Management (`MusteriEkran`, `AracKayit`):** Register and manage customers and link vehicles by chassis number (`SaseNumarasi`), license plate (`Plaka`), and model.
- **Work Order & Service Processing (`AracIslem`):** Search vehicles, create/manage work orders, record customer complaints, assign staff, attach spare parts or labor services, and inspect vehicle service history.
- **Inventory, Services, Staff & Invoicing:** Dedicated management forms for spare parts stock (`FrmStok`), workshop service catalog (`FrmHizmet`), personnel (`FrmPersonel`), and billing/invoicing (`FrmFatura`).
- **Unified UI Styling (`UITasarim`):** Consistent custom button, form, DataGridView, TextBox, and color-coded KPI card styling across all screens.

---

## Repository Structure

| Path | Responsibility |
| :--- | :--- |
| `SanayiDB.bak` | Microsoft SQL Server backup file containing the `SanayiDB` schema and sample data. |
| `SanayiUyg/SanayiUyg.sln` | Visual Studio solution file. |
| `SanayiUyg/SanayiUyg/FrmNavigator.cs` | Main dashboard & navigation hub with live SQL KPI cards. |
| `SanayiUyg/SanayiUyg/MusteriEkran.cs` | Customer CRUD management form. |
| `SanayiUyg/SanayiUyg/AracKayit.cs` | Vehicle registration form. |
| `SanayiUyg/SanayiUyg/AracIslem.cs` | Work-order processing, parts/services entry, and vehicle service history view. |
| `SanayiUyg/SanayiUyg/FrmStok.cs` | Spare parts inventory management form. |
| `SanayiUyg/SanayiUyg/FrmHizmet.cs` | Workshop service definitions and pricing form. |
| `SanayiUyg/SanayiUyg/FrmPersonel.cs` | Workshop personnel management form. |
| `SanayiUyg/SanayiUyg/FrmFatura.cs` | Work-order invoicing and billing summary form. |
| `SanayiUyg/SanayiUyg/UITasarim.cs` | Shared WinForms styling helper utilities. |

---

## Requirements & Setup

- **Windows** with **Visual Studio 2022** (.NET Desktop Development workload)
- **Microsoft SQL Server** (Express or Developer Edition) & SSMS

### Database Restore
1. Open SQL Server Management Studio (SSMS) and connect to `localhost`.
2. Restore `SanayiDB.bak` into a database named **`SanayiDB`**.
3. If your SQL Server instance name differs from `localhost` (e.g., `localhost\SQLEXPRESS`), update the `SqlConnection` string (`Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;`) across the forms.

### Build & Run
1. Open `SanayiUyg/SanayiUyg.sln` in Visual Studio.
2. Build and press **F5** to run `SanayiUyg`.
