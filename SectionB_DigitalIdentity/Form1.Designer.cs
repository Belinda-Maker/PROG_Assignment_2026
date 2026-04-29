namespace Section_B_Question_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitle = new Label();
            lblName = new Label();
            lnlIDNum = new Label();
            lblCitizenship = new Label();
            txtName = new TextBox();
            txtID = new TextBox();
            cmbCitizen = new ComboBox();
            btnValidateID = new Button();
            lblIDOutput = new Label();
            txtProfile = new TextBox();
            btnGenProfile = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.ForestGreen;
            lblTitle.Location = new Point(410, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(532, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Home Affairs Digital Identity Processor";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(410, 64);
            lblName.Name = "lblName";
            lblName.Size = new Size(150, 23);
            lblName.TabIndex = 1;
            lblName.Text = "Enter your Name:";
            // 
            // lnlIDNum
            // 
            lnlIDNum.AutoSize = true;
            lnlIDNum.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnlIDNum.Location = new Point(410, 116);
            lnlIDNum.Name = "lnlIDNum";
            lnlIDNum.Size = new Size(121, 23);
            lnlIDNum.TabIndex = 2;
            lnlIDNum.Text = "Enter your ID:";
            // 
            // lblCitizenship
            // 
            lblCitizenship.AutoSize = true;
            lblCitizenship.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCitizenship.Location = new Point(410, 163);
            lblCitizenship.Name = "lblCitizenship";
            lblCitizenship.Size = new Size(173, 23);
            lblCitizenship.TabIndex = 3;
            lblCitizenship.Text = "Choose your Citizen:";
            // 
            // txtName
            // 
            txtName.Location = new Point(589, 64);
            txtName.Name = "txtName";
            txtName.Size = new Size(310, 27);
            txtName.TabIndex = 4;
            // 
            // txtID
            // 
            txtID.Location = new Point(589, 112);
            txtID.Name = "txtID";
            txtID.Size = new Size(310, 27);
            txtID.TabIndex = 5;
            // 
            // cmbCitizen
            // 
            cmbCitizen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCitizen.FormattingEnabled = true;
            cmbCitizen.Items.AddRange(new object[] { "South African", "Foreign" });
            cmbCitizen.Location = new Point(589, 162);
            cmbCitizen.Name = "cmbCitizen";
            cmbCitizen.Size = new Size(310, 28);
            cmbCitizen.TabIndex = 6;
            // 
            // btnValidateID
            // 
            btnValidateID.BackColor = Color.ForestGreen;
            btnValidateID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnValidateID.ForeColor = SystemColors.ControlText;
            btnValidateID.Location = new Point(674, 205);
            btnValidateID.Name = "btnValidateID";
            btnValidateID.Size = new Size(150, 35);
            btnValidateID.TabIndex = 7;
            btnValidateID.Text = "Validate ID";
            btnValidateID.UseVisualStyleBackColor = false;
            btnValidateID.Click += btnValidateID_Click;
            // 
            // lblIDOutput
            // 
            lblIDOutput.AutoSize = true;
            lblIDOutput.Location = new Point(589, 262);
            lblIDOutput.Name = "lblIDOutput";
            lblIDOutput.Size = new Size(0, 20);
            lblIDOutput.TabIndex = 8;
            // 
            // txtProfile
            // 
            txtProfile.Location = new Point(589, 301);
            txtProfile.Multiline = true;
            txtProfile.Name = "txtProfile";
            txtProfile.ReadOnly = true;
            txtProfile.Size = new Size(310, 210);
            txtProfile.TabIndex = 9;
            // 
            // btnGenProfile
            // 
            btnGenProfile.BackColor = Color.ForestGreen;
            btnGenProfile.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenProfile.Location = new Point(674, 526);
            btnGenProfile.Name = "btnGenProfile";
            btnGenProfile.Size = new Size(150, 35);
            btnGenProfile.TabIndex = 10;
            btnGenProfile.Text = "Generate Profile";
            btnGenProfile.UseVisualStyleBackColor = false;
            btnGenProfile.Click += btnGenProfile_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(403, 574);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSalmon;
            ClientSize = new Size(969, 573);
            Controls.Add(pictureBox1);
            Controls.Add(btnGenProfile);
            Controls.Add(txtProfile);
            Controls.Add(lblIDOutput);
            Controls.Add(btnValidateID);
            Controls.Add(cmbCitizen);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Controls.Add(lblCitizenship);
            Controls.Add(lnlIDNum);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Home Affairs Digital Identity Processor";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private Label lnlIDNum;
        private Label lblCitizenship;
        private TextBox txtName;
        private TextBox txtID;
        private ComboBox cmbCitizen;
        private Button btnValidateID;
        private Label lblIDOutput;
        private TextBox txtProfile;
        private Button btnGenProfile;
        private PictureBox pictureBox1;
    }
}
