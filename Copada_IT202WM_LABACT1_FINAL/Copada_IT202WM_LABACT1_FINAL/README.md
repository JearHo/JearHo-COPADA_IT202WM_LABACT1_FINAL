# 🅿 Smart Parking Management System
### Windows Forms Application — Visual Studio (C# / .NET 6)

---

## Project Structure

```
SmartParkingSystem/
├── Program.cs               ← Entry point (STAThread)
├── Form1.cs                 ← UI logic / event handlers
├── Form1.Designer.cs        ← Auto-generated control layout
├── ParkingVehicle.cs        ← CLASS with constructor + ComputeFee()
├── ParkingSlotManager.cs    ← CLASS that tracks slot occupancy
└── SmartParkingSystem.csproj
```

---

## OOP Concepts Used

| OOP Concept | Where Applied |
|---|---|
| **Class** | `ParkingVehicle`, `ParkingSlotManager` |
| **Object** | Each registered vehicle is an instance of `ParkingVehicle` |
| **Constructor** | `ParkingVehicle(plate, type, hours, slot, discount, label)` |
| **Methods/Functions** | `ComputeFee()`, `GenerateReceipt()`, `Park()`, `Release()` |
| **Encapsulation** | Private fields, public properties with `{ get; private set; }` |

---

## Part 1 Features

- **Register a Vehicle** — plate number, vehicle type, hours parked, parking slot
- **Fee Computation**
  - Car → ₱50/hr
  - Motorcycle → ₱30/hr
  - Van → ₱70/hr
  - Fixed Service Charge → ₱20
- **Transaction Summary** displayed in a styled output panel

## Part 2 Enhancements

- **Overtime Fee** — after 8 hours: 150% of hourly rate applies
- **Discount** — 20% for Senior Citizen or Employee
- **Slot Monitoring** — 20-slot visual grid (GREEN = Available, RED = Occupied)
- **Receipt Generation** — formatted printable receipt in a pop-up window
- **Check-Out / Release** — frees the slot back to Available

---

## How to Run

1. Open `SmartParkingSystem.csproj` in **Visual Studio 2022**
2. Make sure **.NET 6 SDK** (Windows) is installed
3. Press **F5** to build and run

---

## Parking Rate Reference

| Vehicle     | Regular Rate | Overtime Rate (after 8h) |
|-------------|-------------|--------------------------|
| Car         | ₱50 / hr    | ₱75 / hr                 |
| Motorcycle  | ₱30 / hr    | ₱45 / hr                 |
| Van         | ₱70 / hr    | ₱105 / hr                |

**Service Charge:** ₱20 (fixed)  
**Discount:** 20% off total (Senior Citizen / Employee)

---

## Sample Computation

> Van, 10 hours, Employee discount

| Item | Amount |
|---|---|
| Regular fee (8h × ₱70) | ₱560.00 |
| Overtime (2h × ₱105) | ₱210.00 |
| Service charge | ₱20.00 |
| Subtotal | ₱790.00 |
| Discount (20%) | − ₱158.00 |
| **TOTAL** | **₱632.00** |
