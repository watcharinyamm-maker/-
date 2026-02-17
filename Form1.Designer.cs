namespace โปรแกรมบันทึกการจองห้องประชุม
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBookingID;
        private System.Windows.Forms.TextBox txtBookingID;
        private System.Windows.Forms.Label lblRoomName;
        private System.Windows.Forms.ComboBox cboRoomName;
        private System.Windows.Forms.Label lblBookerName;
        private System.Windows.Forms.TextBox txtBookerName;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvBookings;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 480);

            // Initialize booking controls

            this.lblBookingID = new System.Windows.Forms.Label();
            this.txtBookingID = new System.Windows.Forms.TextBox();
            this.lblRoomName = new System.Windows.Forms.Label();
            this.cboRoomName = new System.Windows.Forms.ComboBox();
            this.lblBookerName = new System.Windows.Forms.Label();
            this.txtBookerName = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.txtPurpose = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();

            // lblBookingID
            this.lblBookingID.AutoSize = true;
            this.lblBookingID.Location = new System.Drawing.Point(16, 16);
            this.lblBookingID.Name = "lblBookingID";
            this.lblBookingID.Size = new System.Drawing.Size(70, 15);
            this.lblBookingID.Text = "รหัสการจอง:";

            // txtBookingID
            this.txtBookingID.Location = new System.Drawing.Point(110, 12);
            this.txtBookingID.Name = "txtBookingID";
            this.txtBookingID.Size = new System.Drawing.Size(160, 23);

            // lblRoomName
            this.lblRoomName.AutoSize = true;
            this.lblRoomName.Location = new System.Drawing.Point(300, 16);
            this.lblRoomName.Name = "lblRoomName";
            this.lblRoomName.Size = new System.Drawing.Size(62, 15);
            this.lblRoomName.Text = "ชื่อห้อง:";

            // cboRoomName
            this.cboRoomName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoomName.Location = new System.Drawing.Point(380, 12);
            this.cboRoomName.Name = "cboRoomName";
            this.cboRoomName.Size = new System.Drawing.Size(140, 23);
            this.cboRoomName.Items.AddRange(new object[] { "Room A", "Room B", "Room C" });

            // lblBookerName
            this.lblBookerName.AutoSize = true;
            this.lblBookerName.Location = new System.Drawing.Point(540, 16);
            this.lblBookerName.Name = "lblBookerName";
            this.lblBookerName.Size = new System.Drawing.Size(56, 15);
            this.lblBookerName.Text = "ผู้จอง:";

            // txtBookerName
            this.txtBookerName.Location = new System.Drawing.Point(620, 12);
            this.txtBookerName.Name = "txtBookerName";
            this.txtBookerName.Size = new System.Drawing.Size(200, 23);

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(16, 56);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 15);
            this.lblDate.Text = "วันที่:";

            // dtpDate
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(110, 52);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(160, 23);

            // lblStartTime
            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Location = new System.Drawing.Point(300, 56);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(68, 15);
            this.lblStartTime.Text = "เวลาเริ่ม:";

            // dtpStartTime
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpStartTime.ShowUpDown = true;
            this.dtpStartTime.Location = new System.Drawing.Point(380, 52);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(100, 23);

            // lblEndTime
            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Location = new System.Drawing.Point(500, 56);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(72, 15);
            this.lblEndTime.Text = "เวลาสิ้นสุด:";

            // dtpEndTime
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpEndTime.ShowUpDown = true;
            this.dtpEndTime.Location = new System.Drawing.Point(580, 52);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(100, 23);

            // lblPurpose
            this.lblPurpose.AutoSize = true;
            this.lblPurpose.Location = new System.Drawing.Point(16, 96);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(80, 15);
            this.lblPurpose.Text = "วัตถุประสงค์:";

            // txtPurpose
            this.txtPurpose.Location = new System.Drawing.Point(110, 92);
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.Size = new System.Drawing.Size(710, 23);

            // Buttons
            this.btnSave.Location = new System.Drawing.Point(110, 132);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "บันทึก (Save)";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate.Location = new System.Drawing.Point(230, 132);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 30);
            this.btnUpdate.Text = "แก้ไข (Update)";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(350, 132);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.Text = "ลบ (Delete)";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // dgvBookings
            this.dgvBookings.Location = new System.Drawing.Point(16, 180);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.Size = new System.Drawing.Size(840, 260);
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Add controls
            this.Controls.Add(this.lblBookingID);
            this.Controls.Add(this.txtBookingID);
            this.Controls.Add(this.lblRoomName);
            this.Controls.Add(this.cboRoomName);
            this.Controls.Add(this.lblBookerName);
            this.Controls.Add(this.txtBookerName);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblStartTime);
            this.Controls.Add(this.dtpStartTime);
            this.Controls.Add(this.lblEndTime);
            this.Controls.Add(this.dtpEndTime);
            this.Controls.Add(this.lblPurpose);
            this.Controls.Add(this.txtPurpose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvBookings);

            this.Text = "โปรแกรมบันทึกการจองห้องประชุม";
        }

        #endregion
    }
}
