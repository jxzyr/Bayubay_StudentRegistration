namespace Bayubay
{
    partial class StudentRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentRegistration));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            firstnamebox = new TextBox();
            lastnamebox = new TextBox();
            middleinitialbox = new TextBox();
            label4 = new Label();
            label5 = new Label();
            birthdatepickerbox = new DateTimePicker();
            genderbox = new ComboBox();
            label6 = new Label();
            addressbox = new TextBox();
            label7 = new Label();
            coursebox = new ComboBox();
            label8 = new Label();
            yearbox = new TextBox();
            label9 = new Label();
            label10 = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            panel1 = new Panel();
            backbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Times New Roman", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(438, 127);
            label1.Name = "label1";
            label1.Size = new Size(535, 48);
            label1.TabIndex = 0;
            label1.Text = "STUDENT REGISTRATION";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(185, 198);
            label2.Name = "label2";
            label2.Size = new Size(120, 27);
            label2.TabIndex = 1;
            label2.Text = "First Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(185, 267);
            label3.Name = "label3";
            label3.Size = new Size(99, 23);
            label3.TabIndex = 2;
            label3.Text = "Last Name";
            // 
            // firstnamebox
            // 
            firstnamebox.Anchor = AnchorStyles.None;
            firstnamebox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            firstnamebox.Location = new Point(185, 229);
            firstnamebox.Name = "firstnamebox";
            firstnamebox.Size = new Size(359, 22);
            firstnamebox.TabIndex = 3;
            firstnamebox.TextChanged += firstnamebox_TextChanged;
            // 
            // lastnamebox
            // 
            lastnamebox.Anchor = AnchorStyles.None;
            lastnamebox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lastnamebox.Location = new Point(185, 293);
            lastnamebox.Name = "lastnamebox";
            lastnamebox.Size = new Size(359, 22);
            lastnamebox.TabIndex = 4;
            lastnamebox.TextChanged += lastnamebox_TextChanged;
            // 
            // middleinitialbox
            // 
            middleinitialbox.Anchor = AnchorStyles.None;
            middleinitialbox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            middleinitialbox.Location = new Point(185, 357);
            middleinitialbox.Name = "middleinitialbox";
            middleinitialbox.Size = new Size(120, 22);
            middleinitialbox.TabIndex = 5;
            middleinitialbox.TextChanged += middleinitialbox_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(185, 331);
            label4.Name = "label4";
            label4.Size = new Size(123, 23);
            label4.TabIndex = 6;
            label4.Text = "Middle Initial";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(185, 395);
            label5.Name = "label5";
            label5.Size = new Size(87, 23);
            label5.TabIndex = 7;
            label5.Text = "Birthdate";
            // 
            // birthdatepickerbox
            // 
            birthdatepickerbox.Anchor = AnchorStyles.None;
            birthdatepickerbox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            birthdatepickerbox.Location = new Point(185, 421);
            birthdatepickerbox.Name = "birthdatepickerbox";
            birthdatepickerbox.Size = new Size(228, 22);
            birthdatepickerbox.TabIndex = 8;
            // 
            // genderbox
            // 
            genderbox.Anchor = AnchorStyles.None;
            genderbox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            genderbox.FormattingEnabled = true;
            genderbox.Location = new Point(185, 485);
            genderbox.Name = "genderbox";
            genderbox.Size = new Size(120, 23);
            genderbox.TabIndex = 9;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(185, 459);
            label6.Name = "label6";
            label6.Size = new Size(70, 23);
            label6.TabIndex = 10;
            label6.Text = "Gender";
            // 
            // addressbox
            // 
            addressbox.Anchor = AnchorStyles.None;
            addressbox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addressbox.Location = new Point(185, 549);
            addressbox.Name = "addressbox";
            addressbox.Size = new Size(359, 22);
            addressbox.TabIndex = 11;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(185, 523);
            label7.Name = "label7";
            label7.Size = new Size(76, 23);
            label7.TabIndex = 12;
            label7.Text = "Address";
            // 
            // coursebox
            // 
            coursebox.Anchor = AnchorStyles.None;
            coursebox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            coursebox.FormattingEnabled = true;
            coursebox.Location = new Point(631, 228);
            coursebox.Name = "coursebox";
            coursebox.Size = new Size(410, 23);
            coursebox.TabIndex = 13;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.None;
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(631, 202);
            label8.Name = "label8";
            label8.Size = new Size(70, 23);
            label8.TabIndex = 14;
            label8.Text = "Course";
            label8.Click += label8_Click;
            // 
            // yearbox
            // 
            yearbox.Anchor = AnchorStyles.None;
            yearbox.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            yearbox.Location = new Point(631, 293);
            yearbox.Name = "yearbox";
            yearbox.Size = new Size(89, 22);
            yearbox.TabIndex = 15;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.None;
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(631, 267);
            label9.Name = "label9";
            label9.Size = new Size(48, 23);
            label9.TabIndex = 16;
            label9.Text = "Year";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.None;
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(631, 331);
            label10.Name = "label10";
            label10.Size = new Size(60, 23);
            label10.TabIndex = 17;
            label10.Text = "Image";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(626, 474);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 18;
            button1.Text = "BROWSE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(582, 357);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 111);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.BackColor = SystemColors.Window;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(1139, 610);
            button2.Name = "button2";
            button2.Size = new Size(87, 30);
            button2.TabIndex = 20;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(backbutton);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(yearbox);
            panel1.Controls.Add(firstnamebox);
            panel1.Controls.Add(coursebox);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(addressbox);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lastnamebox);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(middleinitialbox);
            panel1.Controls.Add(birthdatepickerbox);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(genderbox);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1350, 729);
            panel1.TabIndex = 21;
            // 
            // backbutton
            // 
            backbutton.Anchor = AnchorStyles.None;
            backbutton.BackColor = SystemColors.Window;
            backbutton.FlatStyle = FlatStyle.Flat;
            backbutton.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            backbutton.Location = new Point(1013, 610);
            backbutton.Name = "backbutton";
            backbutton.Size = new Size(87, 30);
            backbutton.TabIndex = 21;
            backbutton.Text = "Back";
            backbutton.UseVisualStyleBackColor = false;
            backbutton.Click += backbutton_Click;
            // 
            // StudentRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(panel1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentRegistration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentRegistration";
            WindowState = FormWindowState.Maximized;
            Load += StudentRegistration_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox firstnamebox;
        private TextBox lastnamebox;
        private TextBox middleinitialbox;
        private Label label4;
        private Label label5;
        private DateTimePicker birthdatepickerbox;
        private ComboBox genderbox;
        private Label label6;
        private TextBox addressbox;
        private Label label7;
        private ComboBox coursebox;
        private Label label8;
        private TextBox yearbox;
        private Label label9;
        private Label label10;
        private FolderBrowserDialog folderBrowserDialog1;
        private Button button1;
        private PictureBox pictureBox1;
        private Button button2;
        private Panel panel1;
        private Button backbutton;
    }
}