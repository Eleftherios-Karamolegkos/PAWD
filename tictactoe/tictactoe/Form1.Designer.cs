namespace tictactoe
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
            a1 = new Button();
            a2 = new Button();
            a3 = new Button();
            b1 = new Button();
            b2 = new Button();
            b3 = new Button();
            c1 = new Button();
            c2 = new Button();
            c3 = new Button();
            SuspendLayout();
            // 
            // a1
            // 
            a1.Location = new Point(184, 83);
            a1.Name = "a1";
            a1.Size = new Size(102, 73);
            a1.TabIndex = 0;
            a1.Text = "a1";
            a1.UseVisualStyleBackColor = true;
            a1.Click += button1_Click;
            // 
            // a2
            // 
            a2.Location = new Point(303, 83);
            a2.Name = "a2";
            a2.Size = new Size(103, 73);
            a2.TabIndex = 1;
            a2.Text = "a2";
            a2.UseVisualStyleBackColor = true;
            a2.Click += button2_Click;
            // 
            // a3
            // 
            a3.Location = new Point(424, 83);
            a3.Name = "a3";
            a3.Size = new Size(104, 73);
            a3.TabIndex = 2;
            a3.Text = "a3";
            a3.UseVisualStyleBackColor = true;
            a3.Click += button3_Click;
            // 
            // b1
            // 
            b1.Location = new Point(184, 179);
            b1.Name = "b1";
            b1.Size = new Size(102, 72);
            b1.TabIndex = 3;
            b1.Text = "b1";
            b1.UseVisualStyleBackColor = true;
            b1.Click += button4_Click;
            // 
            // b2
            // 
            b2.Location = new Point(303, 179);
            b2.Name = "b2";
            b2.Size = new Size(103, 72);
            b2.TabIndex = 4;
            b2.Text = "b2";
            b2.UseVisualStyleBackColor = true;
            b2.Click += button5_Click;
            // 
            // b3
            // 
            b3.Location = new Point(424, 179);
            b3.Name = "b3";
            b3.Size = new Size(104, 72);
            b3.TabIndex = 5;
            b3.Text = "b3";
            b3.UseVisualStyleBackColor = true;
            b3.Click += button6_Click;
            // 
            // c1
            // 
            c1.Location = new Point(184, 277);
            c1.Name = "c1";
            c1.Size = new Size(102, 73);
            c1.TabIndex = 6;
            c1.Text = "c1";
            c1.UseVisualStyleBackColor = true;
            c1.Click += button7_Click;
            // 
            // c2
            // 
            c2.Location = new Point(303, 277);
            c2.Name = "c2";
            c2.Size = new Size(103, 73);
            c2.TabIndex = 7;
            c2.Text = "c2";
            c2.UseVisualStyleBackColor = true;
            c2.Click += button8_Click;
            // 
            // c3
            // 
            c3.Location = new Point(424, 277);
            c3.Name = "c3";
            c3.Size = new Size(104, 73);
            c3.TabIndex = 8;
            c3.Text = "c3";
            c3.UseVisualStyleBackColor = true;
            c3.Click += button9_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(739, 448);
            Controls.Add(c3);
            Controls.Add(c2);
            Controls.Add(c1);
            Controls.Add(b3);
            Controls.Add(b2);
            Controls.Add(b1);
            Controls.Add(a3);
            Controls.Add(a2);
            Controls.Add(a1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button a1;
        private Button a2;
        private Button a3;
        private Button b1;
        private Button b2;
        private Button b3;
        private Button c1;
        private Button c2;
        private Button c3;
    }
}
