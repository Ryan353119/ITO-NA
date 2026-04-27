namespace ARAY_KO_SIR
{
    partial class Guest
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
            label3 = new Label();
            txtAddress = new TextBox();
            label2 = new Label();
            txtPhone = new TextBox();
            btnDelete = new Button();
            btnDisplay = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            txtAge = new TextBox();
            txtName = new TextBox();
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
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(927, 89);
            panel1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Navy;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(393, 24);
            label1.Name = "label1";
            label1.Size = new Size(75, 32);
            label1.TabIndex = 1;
            label1.Text = "Guest";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(192, 192, 255);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnDisplay);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtAge);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(1, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(491, 261);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "ROOM";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(5, 180);
            label3.Name = "label3";
            label3.Size = new Size(70, 21);
            label3.TabIndex = 23;
            label3.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(102, 182);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(205, 23);
            txtAddress.TabIndex = 22;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(5, 141);
            label2.Name = "label2";
            label2.Size = new Size(59, 21);
            label2.TabIndex = 21;
            label2.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(102, 143);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(205, 23);
            txtPhone.TabIndex = 20;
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
            // txtAge
            // 
            txtAge.Location = new Point(102, 112);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(205, 23);
            txtAge.TabIndex = 13;
            txtAge.TextChanged += txtRoomType_TextChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(102, 67);
            txtName.Name = "txtName";
            txtName.Size = new Size(205, 23);
            txtName.TabIndex = 12;
            // 
            // txtId
            // 
            txtId.Location = new Point(102, 30);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 23);
            txtId.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(5, 110);
            label7.Name = "label7";
            label7.Size = new Size(40, 21);
            label7.TabIndex = 8;
            label7.Text = "Age";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(6, 65);
            label6.Name = "label6";
            label6.Size = new Size(56, 21);
            label6.TabIndex = 7;
            label6.Text = "Name";
            label6.Click += label6_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(6, 28);
            label4.Name = "label4";
            label4.Size = new Size(27, 21);
            label4.TabIndex = 5;
            label4.Text = "ID";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(493, 91);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(435, 258);
            dataGridView1.TabIndex = 7;
            // 
            // Guest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 347);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            ForeColor = Color.Black;
            Name = "Guest";
            Text = "Guest";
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
        private TextBox txtAge;
        private TextBox txtName;
        private TextBox txtId;
        private Label label7;
        private Label label6;
        private Label label4;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Label label2;
        private Label label3;
        private DataGridView dataGridView1;
    }
}