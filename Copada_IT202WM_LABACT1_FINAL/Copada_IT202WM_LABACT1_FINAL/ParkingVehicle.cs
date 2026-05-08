using System;

namespace SmartParkingSystem
{
    public class ParkingVehicle
    {
        public string   PlateNumber   { get; private set; }
        public string   VehicleType   { get; private set; }
        public double   HoursParked   { get; private set; }
        public int      SlotNumber    { get; private set; }
        public bool     HasDiscount   { get; private set; }
        public string   DiscountLabel { get; private set; }
        public DateTime EntryTime     { get; private set; }

        private const double SERVICE_CHARGE   = 20.0;
        private const double OVERTIME_RATE    = 1.5;
        private const int    OVERTIME_HOURS   = 8;
        private const double DISCOUNT_PERCENT = 0.20;
        private const double RATE_CAR         = 50.0;
        private const double RATE_MOTORCYCLE  = 30.0;
        private const double RATE_VAN         = 70.0;


        public ParkingVehicle(string plateNumber,
                              string vehicleType,
                              double hoursParked,
                              int    slotNumber,
                              bool   hasDiscount,
                              string discountLabel)
        {
            PlateNumber   = plateNumber.ToUpper().Trim();
            VehicleType   = vehicleType;
            HoursParked   = hoursParked;
            SlotNumber    = slotNumber;
            HasDiscount   = hasDiscount;
            DiscountLabel = discountLabel;
            EntryTime     = DateTime.Now;
        }

        public double GetHourlyRate()
        {
            if (VehicleType == "Car")        return RATE_CAR;
            if (VehicleType == "Motorcycle") return RATE_MOTORCYCLE;
            if (VehicleType == "Van")        return RATE_VAN;
            return RATE_CAR;
        }

        public FeeBreakdown ComputeFee()
        {
            double rate        = GetHourlyRate();
            double regularFee  = 0;
            double overtimeFee = 0;

            if (HoursParked <= OVERTIME_HOURS)
            {
                regularFee = rate * HoursParked;
            }
            else
            {
                regularFee  = rate * OVERTIME_HOURS;
                double extra = HoursParked - OVERTIME_HOURS;
                overtimeFee = rate * OVERTIME_RATE * extra;
            }

            double subtotal    = regularFee + overtimeFee + SERVICE_CHARGE;
            double discountAmt = HasDiscount ? subtotal * DISCOUNT_PERCENT : 0;
            double totalAmount = subtotal - discountAmt;

            FeeBreakdown f = new FeeBreakdown();
            f.HourlyRate    = rate;
            f.RegularFee    = regularFee;
            f.OvertimeFee   = overtimeFee;
            f.ServiceCharge = SERVICE_CHARGE;
            f.DiscountAmt   = discountAmt;
            f.TotalAmount   = totalAmount;
            return f;
        }

        public string GenerateReceipt()
        {
            FeeBreakdown fee = ComputeFee();
            string div  = new string('=', 40);
            string thin = new string('-', 40);
            string nl   = Environment.NewLine;

            string r = div + nl
                + "        SMART PARKING SYSTEM"         + nl
                + "          OFFICIAL RECEIPT"           + nl
                + div + nl
                + "  Date/Time   : " + EntryTime.ToString("MMM dd, yyyy  hh:mm tt") + nl
                + "  Plate No.   : " + PlateNumber                                  + nl
                + "  Vehicle     : " + VehicleType                                  + nl
                + "  Slot No.    : " + SlotNumber.ToString("D3")                    + nl
                + "  Hours       : " + HoursParked.ToString("F1") + " hr(s)"       + nl
                + thin + nl
                + "  Hourly Rate    : P " + fee.HourlyRate.ToString("F2").PadLeft(9)    + nl
                + "  Regular Fee    : P " + fee.RegularFee.ToString("F2").PadLeft(9)    + nl;

            if (fee.OvertimeFee > 0)
                r += "  Overtime Fee   : P " + fee.OvertimeFee.ToString("F2").PadLeft(9) + nl;

            r += "  Service Charge : P " + fee.ServiceCharge.ToString("F2").PadLeft(9) + nl;

            if (HasDiscount)
                r += "  Discount (20%) : -P " + fee.DiscountAmt.ToString("F2").PadLeft(8)
                   + "  [" + DiscountLabel + "]" + nl;

            r += div + nl
               + "  TOTAL TO PAY   : P " + fee.TotalAmount.ToString("F2").PadLeft(9) + nl
               + div + nl
               + "    Thank you for parking with us!" + nl
               + div;

            return r;
        }
    }

    public struct FeeBreakdown
    {
        public double HourlyRate;
        public double RegularFee;
        public double OvertimeFee;
        public double ServiceCharge;
        public double DiscountAmt;
        public double TotalAmount;
    }
}
