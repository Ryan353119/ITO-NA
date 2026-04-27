namespace ARAY_KO_SIR
{
    partial class Bill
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
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            label2 = new Label();
            txtRoomPrice = new TextBox();
            btnDelete = new Button();
            btnDisplay = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            txtRoomType = new TextBox();
            txtGuestName = new TextBox();
            txtId = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(491, 94);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(435, 266);
            dataGridView1.TabIndex = 10;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(192, 255, 192);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtRoomPrice);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnDisplay);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtRoomType);
            groupBox1.Controls.Add(txtGuestName);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(-1, 87);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(491, 273);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "ROOM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(44, 167);
            label2.Name = "label2";
            label2.Size = new Size(100, 21);
            label2.TabIndex = 21;
            label2.Text = "Room_Price";
            // 
            // txtRoomPrice
            // 
            txtRoomPrice.Location = new Point(150, 167);
            txtRoomPrice.Name = "txtRoomPrice";
            txtRoomPrice.Size = new Size(205, 23);
            txtRoomPrice.TabIndex = 20;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Yellow;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(393, 222);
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
            btnDisplay.Location = new Point(296, 222);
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
            btnUpdate.Location = new Point(199, 222);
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
            btnAdd.Location = new Point(102, 222);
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
            btnSave.Location = new Point(5, 222);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 33);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtRoomType
            // 
            txtRoomType.Location = new Point(150, 126);
            txtRoomType.Name = "txtRoomType";
            txtRoomType.Size = new Size(205, 23);
            txtRoomType.TabIndex = 13;
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(150, 81);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(205, 23);
            txtGuestName.TabIndex = 12;
            // 
            // txtId
            // 
            txtId.Location = new Point(150, 44);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 23);
            txtId.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(46, 124);
            label7.Name = "label7";
            label7.Size = new Size(98, 21);
            label7.TabIndex = 8;
            label7.Text = "Room_Type";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(46, 79);
            label6.Name = "label6";
            label6.Size = new Size(99, 21);
            label6.TabIndex = 7;
            label6.Text = "GuestName";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(102, 42);
            label4.Name = "label4";
            label4.Size = new Size(27, 21);
            label4.TabIndex = 5;
            label4.Text = "ID";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 255, 192);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(927, 99);
            panel1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 255, 192);
            label1.Font = new Font("Elephant", 35.9999962F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(393, 10);
            label1.Name = "label1";
            label1.Size = new Size(183, 62);
            label1.TabIndex = 1;
            label1.Text = "BILL";
            // 
            // Bill
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 359);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "Bill";
            Text = "Bill";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtRoomPrice;
        private Button btnDelete;
        private Button btnDisplay;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnSave;
        private TextBox txtRoomType;
        private TextBox txtGuestName;
        private TextBox txtId;
        private Label label7;
        private Label label6;
        private Label label4;
        private Panel panel1;
        private Label label1;
    }
}