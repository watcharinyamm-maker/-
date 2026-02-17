using System;
using System.Windows.Forms;

namespace โปรแกรมบันทึกการจองห้องประชุม
{
    public partial class Form1 : Form
    {
        private BindingSource bookingsSource = new BindingSource();
        private System.Collections.Generic.List<Booking> bookings = new System.Collections.Generic.List<Booking>();

        public Form1()
        {
            InitializeComponent();
            InitializeCustomSettings();
        }

        private void InitializeCustomSettings()
        {
            // Set Form Title
            this.Text = "โปรแกรมบันทึกการจองห้องประชุม";

            // Initialize room list
            if (cboRoomName != null)
            {
                if (cboRoomName.Items.Count == 0)
                {
                    cboRoomName.Items.AddRange(new object[] { "Room A", "Room B", "Room C" });
                }
                cboRoomName.SelectedIndex = cboRoomName.Items.Count > 0 ? 0 : -1;
            }

            // Initialize date/time defaults
            if (dtpDate != null) dtpDate.Value = DateTime.Now.Date;
            if (dtpStartTime != null) dtpStartTime.Value = DateTime.Now;
            if (dtpEndTime != null) dtpEndTime.Value = DateTime.Now.AddHours(1);

            // Bind empty list to grid
            bookingsSource.DataSource = bookings;
            dgvBookings.DataSource = bookingsSource;
        }

        // 1. Button ADD Logic
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // kept for backward compatibility - not used in new booking UI
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookingID.Text) || string.IsNullOrWhiteSpace(txtBookerName.Text) || cboRoomName.SelectedIndex < 0)
            {
                MessageBox.Show("กรุณากรอกข้อมูล รหัสการจอง, ชื่อผู้จอง และเลือกชื่อห้อง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var booking = new Booking
            {
                BookingID = txtBookingID.Text.Trim(),
                RoomName = cboRoomName.SelectedItem?.ToString() ?? string.Empty,
                BookerName = txtBookerName.Text.Trim(),
                Date = dtpDate.Value.Date,
                StartTime = dtpStartTime.Value.ToString("HH:mm"),
                EndTime = dtpEndTime.Value.ToString("HH:mm"),
                Purpose = txtPurpose.Text.Trim()
            };

            bookings.Add(booking);
            RefreshGrid();
            ClearFormInputs();
            MessageBox.Show("บันทึกข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 2. Button CLEAR Logic
        private void btnClear_Click(object sender, EventArgs e)
        {
            // repurposed to clear booking inputs
            ClearFormInputs();
        }

        // 3. Button EXIT Logic
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RefreshGrid()
        {
            bookingsSource.DataSource = null;
            bookingsSource.DataSource = bookings;
            dgvBookings.DataSource = bookingsSource;
        }

        private void ClearFormInputs()
        {
            txtBookingID.Clear();
            cboRoomName.SelectedIndex = -1;
            txtBookerName.Clear();
            dtpDate.Value = DateTime.Now.Date;
            dtpStartTime.Value = DateTime.Now;
            dtpEndTime.Value = DateTime.Now.AddHours(1);
            txtPurpose.Clear();
            txtBookingID.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null)
            {
                MessageBox.Show("กรุณาเลือกการจองที่ต้องการแก้ไขจากตาราง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = dgvBookings.CurrentRow.DataBoundItem as Booking;
            if (selected == null) return;

            // Populate fields for editing (simple approach)
            txtBookingID.Text = selected.BookingID;
            cboRoomName.SelectedItem = selected.RoomName;
            txtBookerName.Text = selected.BookerName;
            dtpDate.Value = selected.Date;
            if (TimeSpan.TryParse(selected.StartTime, out var st)) dtpStartTime.Value = selected.Date.Add(st);
            if (TimeSpan.TryParse(selected.EndTime, out var et)) dtpEndTime.Value = selected.Date.Add(et);
            txtPurpose.Text = selected.Purpose;

            // Remove original and let user Save as new or edit then Save
            bookings.Remove(selected);
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null)
            {
                MessageBox.Show("กรุณาเลือกการจองที่ต้องการลบจากตาราง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = dgvBookings.CurrentRow.DataBoundItem as Booking;
            if (selected == null) return;

            var r = MessageBox.Show($"ต้องการลบการจอง {selected.BookingID} หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                bookings.Remove(selected);
                RefreshGrid();
            }
        }
    }
}
