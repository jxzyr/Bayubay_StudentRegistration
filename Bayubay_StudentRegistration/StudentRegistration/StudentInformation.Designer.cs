namespace Bayubay
{
    partial class StudentInformation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentInformation));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            nametext = new Label();
            labelvalue = new Label();
            lblFullName = new Label();
            agetext = new Label();
            lblAge = new Label();
            gendertext = new Label();
            lblGender = new Label();
            coursetext = new Label();
            lblCourse = new Label();
            yeartext = new Label();
            lblYear = new Label();
            birthdatetext = new Label();
            lblBirthdate = new Label();
            addresstext = new Label();
            lblAddress = new Label();
            button1 = new Button();
            backbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(334, 4);
            label1.Name = "label1";
            label1.Size = new Size(262, 24);
            label1.TabIndex = 2;
            label1.Text = "STUDENT INFORMATION";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Location = new Point(92, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // nametext
            // 
            nametext.Anchor = AnchorStyles.None;
            nametext.BackColor = Color.Transparent;
            nametext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nametext.ForeColor = Color.White;
            nametext.Location = new Point(268, 67);
            nametext.Name = "nametext";
            nametext.Size = new Size(68, 28);
            nametext.TabIndex = 4;
            nametext.Text = "Name:";
            // 
            // labelvalue
            // 
            labelvalue.Anchor = AnchorStyles.None;
            labelvalue.AutoSize = true;
            labelvalue.BackColor = Color.Transparent;
            labelvalue.Font = new Font("Segoe UI", 12F);
            labelvalue.Location = new Point(331, 67);
            labelvalue.Name = "labelvalue";
            labelvalue.Size = new Size(0, 21);
            labelvalue.TabIndex = 5;
            // 
            // lblFullName
            // 
            lblFullName.Anchor = AnchorStyles.None;
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.White;
            lblFullName.Location = new Point(364, 66);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(330, 28);
            lblFullName.TabIndex = 6;
            lblFullName.Click += label2_Click;
            // 
            // agetext
            // 
            agetext.Anchor = AnchorStyles.None;
            agetext.BackColor = Color.Transparent;
            agetext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            agetext.ForeColor = Color.White;
            agetext.Location = new Point(268, 108);
            agetext.Name = "agetext";
            agetext.Size = new Size(51, 28);
            agetext.TabIndex = 7;
            agetext.Text = "Age:";
            // 
            // lblAge
            // 
            lblAge.Anchor = AnchorStyles.None;
            lblAge.BackColor = Color.Transparent;
            lblAge.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAge.ForeColor = Color.White;
            lblAge.Location = new Point(364, 108);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(81, 28);
            lblAge.TabIndex = 8;
            lblAge.Click += labelagevalue_Click;
            // 
            // gendertext
            // 
            gendertext.Anchor = AnchorStyles.None;
            gendertext.BackColor = Color.Transparent;
            gendertext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gendertext.ForeColor = Color.White;
            gendertext.Location = new Point(268, 153);
            gendertext.Name = "gendertext";
            gendertext.Size = new Size(80, 28);
            gendertext.TabIndex = 9;
            gendertext.Text = "Gender:";
            // 
            // lblGender
            // 
            lblGender.Anchor = AnchorStyles.None;
            lblGender.BackColor = Color.Transparent;
            lblGender.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGender.ForeColor = Color.White;
            lblGender.Location = new Point(364, 153);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(107, 28);
            lblGender.TabIndex = 10;
            lblGender.Click += lblGender_Click;
            // 
            // coursetext
            // 
            coursetext.Anchor = AnchorStyles.None;
            coursetext.BackColor = Color.Transparent;
            coursetext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            coursetext.ForeColor = Color.White;
            coursetext.Location = new Point(94, 244);
            coursetext.Name = "coursetext";
            coursetext.Size = new Size(76, 28);
            coursetext.TabIndex = 11;
            coursetext.Text = "Course:";
            // 
            // lblCourse
            // 
            lblCourse.Anchor = AnchorStyles.None;
            lblCourse.BackColor = Color.Transparent;
            lblCourse.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCourse.ForeColor = Color.White;
            lblCourse.Location = new Point(190, 244);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(362, 28);
            lblCourse.TabIndex = 12;
            lblCourse.Click += lblCourse_Click;
            // 
            // yeartext
            // 
            yeartext.Anchor = AnchorStyles.None;
            yeartext.BackColor = Color.Transparent;
            yeartext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            yeartext.ForeColor = Color.White;
            yeartext.Location = new Point(567, 244);
            yeartext.Name = "yeartext";
            yeartext.Size = new Size(62, 28);
            yeartext.TabIndex = 13;
            yeartext.Text = "Year:";
            yeartext.Click += yeartext_Click;
            // 
            // lblYear
            // 
            lblYear.Anchor = AnchorStyles.None;
            lblYear.BackColor = Color.Transparent;
            lblYear.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblYear.ForeColor = Color.White;
            lblYear.Location = new Point(635, 244);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(107, 28);
            lblYear.TabIndex = 14;
            lblYear.Click += lblYear_Click;
            // 
            // birthdatetext
            // 
            birthdatetext.Anchor = AnchorStyles.None;
            birthdatetext.BackColor = Color.Transparent;
            birthdatetext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            birthdatetext.ForeColor = Color.White;
            birthdatetext.Location = new Point(94, 297);
            birthdatetext.Name = "birthdatetext";
            birthdatetext.Size = new Size(96, 28);
            birthdatetext.TabIndex = 15;
            birthdatetext.Text = "Birthdate:";
            // 
            // lblBirthdate
            // 
            lblBirthdate.Anchor = AnchorStyles.None;
            lblBirthdate.BackColor = Color.Transparent;
            lblBirthdate.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBirthdate.ForeColor = Color.White;
            lblBirthdate.Location = new Point(190, 297);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(394, 28);
            lblBirthdate.TabIndex = 16;
            lblBirthdate.Click += lblAddress_Click;
            // 
            // addresstext
            // 
            addresstext.Anchor = AnchorStyles.None;
            addresstext.BackColor = Color.Transparent;
            addresstext.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addresstext.ForeColor = Color.White;
            addresstext.Location = new Point(94, 349);
            addresstext.Name = "addresstext";
            addresstext.Size = new Size(86, 28);
            addresstext.TabIndex = 17;
            addresstext.Text = "Address:";
            addresstext.Click += addresstext_Click;
            // 
            // lblAddress
            // 
            lblAddress.Anchor = AnchorStyles.None;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.ForeColor = Color.White;
            lblAddress.Location = new Point(190, 349);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(394, 28);
            lblAddress.TabIndex = 18;
            lblAddress.Click += lblAddress_Click_1;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(731, 342);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 19;
            button1.Text = "Edit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // backbutton
            // 
            backbutton.Anchor = AnchorStyles.None;
            backbutton.FlatStyle = FlatStyle.Flat;
            backbutton.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            backbutton.Location = new Point(628, 342);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(75, 23);
            backbutton.TabIndex = 20;
            backbutton.Text = "Back";
            backbutton.UseVisualStyleBackColor = true;
            backbutton.Click += backbutton_Click;
            // 
            // StudentInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(899, 453);
            Controls.Add(backbutton);
            Controls.Add(button1);
            Controls.Add(lblAddress);
            Controls.Add(addresstext);
            Controls.Add(lblBirthdate);
            Controls.Add(birthdatetext);
            Controls.Add(lblYear);
            Controls.Add(yeartext);
            Controls.Add(lblCourse);
            Controls.Add(coursetext);
            Controls.Add(lblGender);
            Controls.Add(gendertext);
            Controls.Add(lblAge);
            Controls.Add(agetext);
            Controls.Add(lblFullName);
            Controls.Add(labelvalue);
            Controls.Add(nametext);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentInformation";
            StartPosition = FormStartPosition.Manual;
            Text = "StudentInformation";
            Load += StudentInformation_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label nametext;
        private Label labelvalue;
        private Label lblFullName;
        private Label agetext;
        private Label lblAge;
        private Label gendertext;
        private Label lblGender;
        private Label coursetext;
        private Label lblCourse;
        private Label yeartext;
        private Label lblYear;
        private Label birthdatetext;
        private Label lblBirthdate;
        private Label addresstext;
        private Label lblAddress;
        private Button button1;
        private Button backbutton;
    }
}