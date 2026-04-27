namespace ARAY_KO_SIR
{
    partial class Room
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
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnDelete = new Button();
            btnDisplay = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            txtRoomType = new TextBox();
            txtRoomNo = new TextBox();
            txtId = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 0, 64);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(797, 89);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(64, 0, 64);
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(350, 22);
            label1.Name = "label1";
            label1.Size = new Size(85, 32);
            label1.TabIndex = 1;
            label1.Text = "ROOM";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 255);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnDisplay);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtRoomType);
            groupBox1.Controls.Add(txtRoomNo);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(2, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(491, 220);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "ROOM";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Yellow;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(395, 151);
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
            btnDisplay.Location = new Point(298, 151);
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
            btnUpdate.Location = new Point(201, 151);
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
            btnAdd.Location = new Point(104, 151);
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
            btnSave.Location = new Point(7, 151);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 33);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtRoomType
            // 
            txtRoomType.Location = new Point(132, 109);
            txtRoomType.Name = "txtRoomType";
            txtRoomType.Size = new Size(205, 23);
            txtRoomType.TabIndex = 13;
            // 
            // txtRoomNo
            // 
            txtRoomNo.Location = new Point(132, 69);
            txtRoomNo.Name = "txtRoomNo";
            txtRoomNo.Size = new Size(205, 23);
            txtRoomNo.TabIndex = 12;
            // 
            // txtId
            // 
            txtId.Location = new Point(132, 30);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 23);
            txtId.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 112);
            label7.Name = "label7";
            label7.Size = new Size(68, 15);
            label7.TabIndex = 8;
            label7.Text = "Room_Type";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 72);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 7;
            label6.Text = "Room_NO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 30);
            label4.Name = "label4";
            label4.Size = new Size(18, 15);
            label4.TabIndex = 5;
            label4.Text = "ID";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(2, 307);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(797, 148);
            dataGridView1.TabIndex = 6;
            // 
            // Room
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "Room";
            Text = "Room";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private GroupBox groupBox1;
        private Button btnDelete;
        private Button btnDisplay;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnSave;
        private TextBox txtRoomType;
        private TextBox txtRoomNo;
        private TextBox txtId;
        private Label label7;
        private Label label6;
        private Label label4;
        private DataGridView dataGridView1;
    }
}