using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel          pnlHeader;
        private Panel          pnlLeft;
        private Panel          pnlRight;
        private Panel          pnlSlots;
        private FlowLayoutPanel flpSlots;

        private Label          lblTitle;
        private Label          lblSubtitle;
        private Label          lblPlate;
        private TextBox        txtPlate;
        private Label          lblVehicleType;
        private ComboBox       cboVehicleType;
        private Label          lblHours;
        private TextBox        txtHours;
        private Label          lblSlot;
        private ComboBox       cboSlot;
        private Label          lblDiscount;
        private ComboBox       cboDiscount;
        private Label          lblRatePreview;
        private Button         btnRegister;
        private Button         btnRelease;
        private Button         btnPrintReceipt;
        private Button         btnClear;
        private Label          lblOutputTitle;
        private TextBox        txtOutput;
        private Label          lblSlotTitle;
        private Label          lblAvailable;
        private Label          lblOccupied;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();


            this.Text          = "Smart Parking Management System";
            this.Size          = new Size(1100, 720);
            this.MinimumSize   = new Size(1000, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor     = Color.FromArgb(18, 18, 30);
            this.Font          = new Font("Segoe UI", 9.5f);


            pnlHeader           = new Panel();
            pnlHeader.Dock      = DockStyle.Top;
            pnlHeader.Height    = 72;
            pnlHeader.BackColor = Color.FromArgb(26, 26, 46);

            lblTitle          = new Label();
            lblTitle.Text     = "  SMART PARKING MANAGEMENT SYSTEM";
            lblTitle.Font     = new Font("Segoe UI", 16f, FontStyle.Bold);
            lblTitle.ForeColor= Color.FromArgb(99, 202, 255);
            lblTitle.Location = new Point(12, 10);
            lblTitle.AutoSize = true;

            lblSubtitle          = new Label();
            lblSubtitle.Text     = "  Vehicle Registration  |  Fee Computation  |  Slot Monitoring  |  Receipt";
            lblSubtitle.ForeColor= Color.FromArgb(150, 150, 180);
            lblSubtitle.Location = new Point(12, 44);
            lblSubtitle.AutoSize = true;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);


            pnlLeft           = new Panel();
            pnlLeft.Location  = new Point(10, 80);
            pnlLeft.Size      = new Size(310, 600);
            pnlLeft.BackColor = Color.FromArgb(26, 26, 46);

            int y = 12;
            int lw = 278;

            AddSectionLabel("VEHICLE REGISTRATION", 12, y, pnlLeft); y += 26;

            lblPlate          = MakeLabel("Plate Number", 12, y); y += 20;
            txtPlate          = new TextBox();
            txtPlate.Location = new Point(12, y);
            txtPlate.Size     = new Size(lw, 28);
            txtPlate.BackColor= Color.FromArgb(36, 36, 60);
            txtPlate.ForeColor= Color.White;
            txtPlate.CharacterCasing = CharacterCasing.Upper;
            txtPlate.MaxLength = 12;
            y += 34;

            lblVehicleType    = MakeLabel("Vehicle Type", 12, y); y += 20;
            cboVehicleType    = MakeCombo(12, y, lw);
            cboVehicleType.Items.AddRange(new string[] { "Car", "Motorcycle", "Van" });
            cboVehicleType.SelectedIndexChanged += cboVehicleType_SelectedIndexChanged;
            y += 34;

            lblRatePreview           = new Label();
            lblRatePreview.Text      = "Rate: P50 per hr  |  Overtime (after 8h): P75 per hr";
            lblRatePreview.ForeColor = Color.FromArgb(99, 202, 255);
            lblRatePreview.Location  = new Point(12, y);
            lblRatePreview.Size      = new Size(lw, 18);
            lblRatePreview.Font      = new Font("Segoe UI", 8f);
            y += 24;

            lblHours          = MakeLabel("Hours Parked", 12, y); y += 20;
            txtHours          = new TextBox();
            txtHours.Location = new Point(12, y);
            txtHours.Size     = new Size(lw, 28);
            txtHours.BackColor= Color.FromArgb(36, 36, 60);
            txtHours.ForeColor= Color.White;
            y += 34;

            lblSlot           = MakeLabel("Parking Slot", 12, y); y += 20;
            cboSlot           = MakeCombo(12, y, lw);
            y += 34;

            lblDiscount       = MakeLabel("Discount Type", 12, y); y += 20;
            cboDiscount       = MakeCombo(12, y, lw);
            cboDiscount.Items.AddRange(new string[] { "None", "Senior Citizen", "Employee" });
            y += 40;

            AddSectionLabel("ACTIONS", 12, y, pnlLeft); y += 24;

            btnRegister           = MakeButton("Register Vehicle", Color.FromArgb(13, 110, 253), 12, y, lw, 38);
            btnRegister.Click    += btnRegister_Click;
            y += 46;

            btnRelease            = MakeButton("Release - Check-Out", Color.FromArgb(220, 53, 69), 12, y, lw, 34);
            btnRelease.Click     += btnRelease_Click;
            btnRelease.Enabled    = false;
            y += 42;

            btnPrintReceipt         = MakeButton("View Receipt", Color.FromArgb(25, 135, 84), 12, y, lw, 34);
            btnPrintReceipt.Click  += btnPrintReceipt_Click;
            btnPrintReceipt.Enabled = false;
            y += 42;

            btnClear          = MakeButton("Clear", Color.FromArgb(73, 80, 87), 12, y, lw, 30);
            btnClear.Click   += btnClear_Click;

            pnlLeft.Controls.AddRange(new Control[]
            {
                lblPlate, txtPlate,
                lblVehicleType, cboVehicleType, lblRatePreview,
                lblHours, txtHours,
                lblSlot, cboSlot,
                lblDiscount, cboDiscount,
                btnRegister, btnRelease, btnPrintReceipt, btnClear
            });


            pnlRight           = new Panel();
            pnlRight.Location  = new Point(330, 80);
            pnlRight.Size      = new Size(420, 600);
            pnlRight.BackColor = Color.FromArgb(26, 26, 46);

            lblOutputTitle = new Label();
            lblOutputTitle.Text      = "TRANSACTION SUMMARY";
            lblOutputTitle.ForeColor = Color.FromArgb(99, 202, 255);
            lblOutputTitle.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblOutputTitle.Location  = new Point(10, 10);
            lblOutputTitle.AutoSize  = true;

            txtOutput           = new TextBox();
            txtOutput.Location  = new Point(8, 34);
            txtOutput.Size      = new Size(402, 554);
            txtOutput.Multiline = true;
            txtOutput.ReadOnly  = true;
            txtOutput.ScrollBars= ScrollBars.Vertical;
            txtOutput.BackColor = Color.FromArgb(12, 12, 24);
            txtOutput.ForeColor = Color.FromArgb(200, 230, 255);
            txtOutput.Font      = new Font("Courier New", 9.5f);
            txtOutput.BorderStyle = BorderStyle.None;

            pnlRight.Controls.Add(lblOutputTitle);
            pnlRight.Controls.Add(txtOutput);


            pnlSlots           = new Panel();
            pnlSlots.Location  = new Point(762, 80);
            pnlSlots.Size      = new Size(318, 600);
            pnlSlots.BackColor = Color.FromArgb(26, 26, 46);

            lblSlotTitle           = new Label();
            lblSlotTitle.Text      = "SLOT MONITOR  (click to select)";
            lblSlotTitle.ForeColor = Color.FromArgb(99, 202, 255);
            lblSlotTitle.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblSlotTitle.Location  = new Point(8, 10);
            lblSlotTitle.AutoSize  = true;

            lblAvailable           = new Label();
            lblAvailable.Text      = "Available: 20";
            lblAvailable.ForeColor = Color.FromArgb(25, 205, 114);
            lblAvailable.Location  = new Point(8, 32);
            lblAvailable.AutoSize  = true;
            lblAvailable.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);

            lblOccupied            = new Label();
            lblOccupied.Text       = "Occupied : 0";
            lblOccupied.ForeColor  = Color.FromArgb(255, 100, 100);
            lblOccupied.Location   = new Point(160, 32);
            lblOccupied.AutoSize   = true;
            lblOccupied.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);

            flpSlots              = new FlowLayoutPanel();
            flpSlots.Location     = new Point(6, 54);
            flpSlots.Size         = new Size(304, 534);
            flpSlots.AutoScroll   = true;
            flpSlots.BackColor    = Color.FromArgb(18, 18, 30);

            pnlSlots.Controls.Add(lblSlotTitle);
            pnlSlots.Controls.Add(lblAvailable);
            pnlSlots.Controls.Add(lblOccupied);
            pnlSlots.Controls.Add(flpSlots);


            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlLeft);
            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlSlots);

            this.ResumeLayout(false);
        }



        private void AddSectionLabel(string text, int x, int y, Panel parent)
        {
            Label lbl      = new Label();
            lbl.Text       = text;
            lbl.ForeColor  = Color.FromArgb(99, 202, 255);
            lbl.Font       = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.Location   = new Point(x, y);
            lbl.AutoSize   = true;
            parent.Controls.Add(lbl);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label lbl     = new Label();
            lbl.Text      = text;
            lbl.ForeColor = Color.FromArgb(180, 180, 210);
            lbl.Location  = new Point(x, y);
            lbl.AutoSize  = true;
            return lbl;
        }

        private ComboBox MakeCombo(int x, int y, int width)
        {
            ComboBox cbo      = new ComboBox();
            cbo.Location      = new Point(x, y);
            cbo.Size          = new Size(width, 28);
            cbo.BackColor     = Color.FromArgb(36, 36, 60);
            cbo.ForeColor     = Color.White;
            cbo.FlatStyle     = FlatStyle.Flat;
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            return cbo;
        }

        private Button MakeButton(string text, Color color, int x, int y, int w, int h)
        {
            Button btn      = new Button();
            btn.Text        = text;
            btn.Location    = new Point(x, y);
            btn.Size        = new Size(w, h);
            btn.BackColor   = color;
            btn.ForeColor   = Color.White;
            btn.FlatStyle   = FlatStyle.Flat;
            btn.Font        = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor      = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
