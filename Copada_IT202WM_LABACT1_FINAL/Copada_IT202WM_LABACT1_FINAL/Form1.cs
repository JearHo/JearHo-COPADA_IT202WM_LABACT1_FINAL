using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    public partial class Form1 : Form
    {
        private ParkingSlotManager _slotManager = new ParkingSlotManager(20);
        private string _lastReceipt = "";

        public Form1()
        {
            InitializeComponent();
            PopulateSlotCombo();
            RefreshSlotPanel();
            cboVehicleType.SelectedIndex = 0;
            cboDiscount.SelectedIndex    = 0;
        }


        private void PopulateSlotCombo()
        {
            cboSlot.Items.Clear();
            for (int i = 1; i <= _slotManager.TotalSlots; i++)
                cboSlot.Items.Add("Slot " + i.ToString("D3"));
            cboSlot.SelectedIndex = 0;
        }


        private void RefreshSlotPanel()
        {
            flpSlots.SuspendLayout();
            flpSlots.Controls.Clear();

            foreach (SlotStatus s in _slotManager.GetSlotStatuses())
            {
                Button btn = new Button();
                btn.Width     = 72;
                btn.Height    = 52;
                btn.Text      = "#" + s.SlotNumber.ToString("D3") + "\n"
                              + (s.IsOccupied ? s.PlateNumber : "FREE");
                btn.BackColor = s.IsOccupied
                                ? Color.FromArgb(220, 53, 69)
                                : Color.FromArgb(25, 135, 84);
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font      = new Font("Consolas", 7.5f, FontStyle.Bold);
                btn.Tag       = s.SlotNumber;
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += SlotBtn_Click;
                flpSlots.Controls.Add(btn);
            }

            flpSlots.ResumeLayout();
            lblAvailable.Text = "Available: " + _slotManager.AvailableCount();
            lblOccupied.Text  = "Occupied : " + _slotManager.OccupiedCount();
        }

        private void SlotBtn_Click(object sender, EventArgs e)
        {
            int slot = (int)((Button)sender).Tag;
            cboSlot.SelectedIndex = slot - 1;
        }


        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlate.Text))
            { ShowError("Please enter a plate number."); return; }

            double hours;
            if (!double.TryParse(txtHours.Text, out hours) || hours <= 0)
            { ShowError("Enter a valid number of hours greater than 0."); return; }

            int slot = cboSlot.SelectedIndex + 1;
            if (_slotManager.IsOccupied(slot))
            { ShowError("Slot " + slot.ToString("D3") + " is already occupied. Choose another."); return; }

            bool   hasDiscount   = cboDiscount.SelectedIndex > 0;
            string discountLabel = hasDiscount ? cboDiscount.Text : "None";


            ParkingVehicle vehicle = new ParkingVehicle(
                txtPlate.Text,
                cboVehicleType.Text,
                hours,
                slot,
                hasDiscount,
                discountLabel
            );

            _slotManager.Park(vehicle, slot);

            FeeBreakdown fee = vehicle.ComputeFee();
            DisplaySummary(vehicle, fee);
            _lastReceipt = vehicle.GenerateReceipt();

            RefreshSlotPanel();
            btnPrintReceipt.Enabled = true;
            btnRelease.Enabled      = true;
        }


        private void DisplaySummary(ParkingVehicle v, FeeBreakdown fee)
        {
            txtOutput.Clear();
            A("======================================");
            A("   SMART PARKING MANAGEMENT SYSTEM");
            A("======================================");
            A("  Date and Time : " + DateTime.Now.ToString("MMM dd, yyyy  hh:mm tt"));
            A("");
            A("  -- VEHICLE INFORMATION --");
            A("  Plate Number   : " + v.PlateNumber);
            A("  Vehicle Type   : " + v.VehicleType);
            A("  Parking Slot   : " + v.SlotNumber.ToString("D3"));
            A("");
            A("  -- PARKING DURATION --");
            A("  Hours Parked   : " + v.HoursParked.ToString("F1") + " hr(s)");
            A(v.HoursParked > 8
                ? "  (Regular 8h + Overtime " + (v.HoursParked - 8).ToString("F1") + "h)"
                : "  (No overtime)");
            A("");
            A("  -- FEE BREAKDOWN --");
            A("  Hourly Rate    : P " + fee.HourlyRate.ToString("F2").PadLeft(9));
            A("  Regular Fee    : P " + fee.RegularFee.ToString("F2").PadLeft(9));
            if (fee.OvertimeFee > 0)
                A("  Overtime Fee   : P " + fee.OvertimeFee.ToString("F2").PadLeft(9));
            A("  Service Charge : P " + fee.ServiceCharge.ToString("F2").PadLeft(9));
            if (v.HasDiscount)
                A("  Discount (20%) : -P " + fee.DiscountAmt.ToString("F2").PadLeft(8)
                  + "  [" + v.DiscountLabel + "]");
            A("  --------------------------------------");
            A("  TOTAL TO PAY   : P " + fee.TotalAmount.ToString("F2").PadLeft(9));
            A("  ======================================");
        }

        private void A(string line)
        {
            txtOutput.AppendText(line + Environment.NewLine);
        }


        private void btnRelease_Click(object sender, EventArgs e)
        {
            int slot = cboSlot.SelectedIndex + 1;
            ParkingVehicle v = _slotManager.Release(slot);
            if (v == null)
            { ShowError("Slot " + slot.ToString("D3") + " is already free."); return; }

            MessageBox.Show("Vehicle " + v.PlateNumber + " has checked out from Slot "
                          + slot.ToString("D3") + ".",
                            "Check-Out Complete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            txtOutput.Clear();
            btnRelease.Enabled      = false;
            btnPrintReceipt.Enabled = false;
            RefreshSlotPanel();
        }


        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_lastReceipt)) return;

            Form frm = new Form();
            frm.Text            = "Parking Receipt";
            frm.Size            = new Size(420, 500);
            frm.StartPosition   = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox     = false;

            TextBox tb = new TextBox();
            tb.Multiline  = true;
            tb.ReadOnly   = true;
            tb.Dock       = DockStyle.Fill;
            tb.Font       = new Font("Courier New", 10);
            tb.Text       = _lastReceipt;
            tb.BackColor  = Color.White;
            tb.ScrollBars = ScrollBars.Vertical;

            Button btnClose = new Button();
            btnClose.Text   = "Close";
            btnClose.Dock   = DockStyle.Bottom;
            btnClose.Height = 36;
            btnClose.Click += delegate { frm.Close(); };

            frm.Controls.Add(tb);
            frm.Controls.Add(btnClose);
            frm.ShowDialog(this);
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtOutput.Clear();
            cboVehicleType.SelectedIndex = 0;
            cboDiscount.SelectedIndex    = 0;
            cboSlot.SelectedIndex        = 0;
            btnPrintReceipt.Enabled      = false;
            _lastReceipt                 = "";
        }


        private void cboVehicleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            double rate = 50;
            if (cboVehicleType.Text == "Motorcycle") rate = 30;
            else if (cboVehicleType.Text == "Van")   rate = 70;

            lblRatePreview.Text = "Rate: P" + rate + " per hr  |  Overtime (after 8h): P" + (rate * 1.5) + " per hr";
        }

        private void ShowError(string msg)
        {
            MessageBox.Show(msg, "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
