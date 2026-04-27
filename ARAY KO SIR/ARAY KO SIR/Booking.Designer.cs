namespace ARAY_KO_SIR
{
    partial class Booking
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Booking));
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            groupBox1 = new GroupBox();
            btnDelete = new Button();
            btnDisplay = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            txtHotelCode = new TextBox();
            txtRoomType = new TextBox();
            txtRoomNo = new TextBox();
            txtGuestName = new TextBox();
            txtId = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(797, 80);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(276, 22);
            label1.Name = "label1";
            label1.Size = new Size(239, 32);
            label1.TabIndex = 1;
            label1.Text = "Booking/Reservation";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 25);
            label2.Name = "label2";
            label2.Size = new Size(316, 21);
            label2.TabIndex = 2;
            label2.Text = "Room types available single, double,triple ";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonFace;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(2, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(797, 71);
            panel2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(446, 25);
            label3.Name = "label3";
            label3.Size = new Size(348, 21);
            label3.TabIndex = 3;
            label3.Text = "Room no. available: 201, 202, 203, 204, 205, 206";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonFace;
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnDisplay);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtHotelCode);
            groupBox1.Controls.Add(txtRoomType);
            groupBox1.Controls.Add(txtRoomNo);
            groupBox1.Controls.Add(txtGuestName);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(2, 151);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(515, 256);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "bookings";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Yellow;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(398, 205);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(91, 33);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnDisplay
            // 
            btnDisplay.BackColor = Color.Yellow;
            btnDisplay.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDisplay.Location = new Point(301, 205);
            btnDisplay.Name = "btnDisplay";
            btnDisplay.Size = new Size(91, 33);
            btnDisplay.TabIndex = 18;
            btnDisplay.Text = "Display";
            btnDisplay.UseVisualStyleBackColor = false;
            btnDisplay.Click += btnDisplay_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Yellow;
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(204, 205);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(91, 33);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Yellow;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(107, 205);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(91, 33);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Yellow;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(10, 205);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 33);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtHotelCode
            // 
            txtHotelCode.Location = new Point(132, 162);
            txtHotelCode.Name = "txtHotelCode";
            txtHotelCode.Size = new Size(205, 23);
            txtHotelCode.TabIndex = 14;
            // 
            // txtRoomType
            // 
            txtRoomType.Location = new Point(132, 128);
            txtRoomType.Name = "txtRoomType";
            txtRoomType.Size = new Size(205, 23);
            txtRoomType.TabIndex = 13;
            // 
            // txtRoomNo
            // 
            txtRoomNo.Location = new Point(132, 94);
            txtRoomNo.Name = "txtRoomNo";
            txtRoomNo.Size = new Size(205, 23);
            txtRoomNo.TabIndex = 12;
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(132, 60);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(205, 23);
            txtGuestName.TabIndex = 11;
            // 
            // txtId
            // 
            txtId.Location = new Point(132, 30);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 23);
            txtId.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 162);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 9;
            label8.Text = "Hotel_Code";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 128);
            label7.Name = "label7";
            label7.Size = new Size(68, 15);
            label7.TabIndex = 8;
            label7.Text = "Room_Type";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 94);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 7;
            label6.Text = "Room_NO";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 63);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 6;
            label5.Text = "GuestName";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 30);
            label4.Name = "label4";
            label4.Size = new Size(18, 15);
            label4.TabIndex = 5;
            label4.Text = "ID";
            label4.Click += label4_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(2, 406);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(797, 124);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(513, 151);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(286, 255);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Booking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 529);
            Controls.Add(pictureBox1);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Booking";
            Text = "Booking";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private Label label3;
        private GroupBox groupBox1;
        private Label label4;
        private Label label5;
        private Button btnDisplay;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnSave;
        private TextBox txtHotelCode;
        private TextBox txtRoomType;
        private TextBox txtRoomNo;
        private TextBox txtGuestName;
        private TextBox txtId;
        private Label label8;
        private Label label7;
        private Label label6;
        private DataGridView dataGridView1;
        private Button btnDelete;
        private PictureBox pictureBox1;
    }
}