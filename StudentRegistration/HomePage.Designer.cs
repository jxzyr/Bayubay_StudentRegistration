namespace Bayubay
{
    partial class HomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            addbutton = new Button();
            listbutton = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // addbutton
            // 
            addbutton.Anchor = AnchorStyles.None;
            addbutton.BackColor = SystemColors.ActiveCaption;
            addbutton.FlatStyle = FlatStyle.System;
            addbutton.Font = new Font("Times New Roman", 80.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addbutton.Location = new Point(215, 115);
            addbutton.Name = "addbutton";
            addbutton.Size = new Size(200, 200);
            addbutton.TabIndex = 0;
            addbutton.Text = "+";
            addbutton.UseVisualStyleBackColor = false;
            addbutton.Click += addbutton_Click;
            // 
            // listbutton
            // 
            listbutton.Anchor = AnchorStyles.None;
            listbutton.BackColor = SystemColors.ActiveCaption;
            listbutton.FlatStyle = FlatStyle.System;
            listbutton.Font = new Font("Times New Roman", 80.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listbutton.Location = new Point(215, 393);
            listbutton.Name = "listbutton";
            listbutton.Size = new Size(200, 200);
            listbutton.TabIndex = 1;
            listbutton.Text = "=";
            listbutton.UseVisualStyleBackColor = false;
            listbutton.Click += listbutton_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(225, 318);
            label1.Name = "label1";
            label1.Size = new Size(163, 31);
            label1.TabIndex = 2;
            label1.Text = "Add Students";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(239, 596);
            label2.Name = "label2";
            label2.Size = new Size(147, 31);
            label2.TabIndex = 3;
            label2.Text = "Student List";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(229, 32);
            label3.TabIndex = 4;
            label3.Text = "STUDENT DATA";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(addbutton);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(listbutton);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1663, 892);
            panel1.TabIndex = 5;
            panel1.Paint += panel1_Paint;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1350, 729);
            Controls.Add(label3);
            Controls.Add(panel1);
            Name = "HomePage";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += HomePage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addbutton;
        private Button listbutton;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel1;
    }
}