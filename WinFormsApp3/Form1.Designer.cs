namespace WinFormsApp3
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
            butonverifica = new Button();
            butonreseteaza = new Button();
            labelrezultat = new Label();
            textBoxnumar = new TextBox();
            trackBar1 = new TrackBar();
            maxval = new Label();
            lbltryval = new Label();
            trackBar2 = new TrackBar();
            guesscount = new Label();
            progressBar1 = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            SuspendLayout();
            // 
            // butonverifica
            // 
            butonverifica.Location = new Point(12, 65);
            butonverifica.Name = "butonverifica";
            butonverifica.Size = new Size(75, 23);
            butonverifica.TabIndex = 0;
            butonverifica.Text = "verifica";
            butonverifica.UseVisualStyleBackColor = true;
            butonverifica.Click += butonverifica_Click_1;
            // 
            // butonreseteaza
            // 
            butonreseteaza.Location = new Point(93, 65);
            butonreseteaza.Name = "butonreseteaza";
            butonreseteaza.Size = new Size(75, 23);
            butonreseteaza.TabIndex = 1;
            butonreseteaza.Text = "reseteaza";
            butonreseteaza.UseVisualStyleBackColor = true;
            butonreseteaza.Click += butonreseteaza_Click;
            // 
            // labelrezultat
            // 
            labelrezultat.AutoSize = true;
            labelrezultat.Location = new Point(12, 9);
            labelrezultat.Name = "labelrezultat";
            labelrezultat.Size = new Size(38, 15);
            labelrezultat.TabIndex = 2;
            labelrezultat.Text = "label1";
            labelrezultat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxnumar
            // 
            textBoxnumar.Location = new Point(12, 27);
            textBoxnumar.Name = "textBoxnumar";
            textBoxnumar.Size = new Size(156, 23);
            textBoxnumar.TabIndex = 3;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(216, 27);
            trackBar1.Maximum = 501;
            trackBar1.Minimum = 101;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(270, 45);
            trackBar1.TabIndex = 4;
            trackBar1.Value = 101;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // maxval
            // 
            maxval.AutoSize = true;
            maxval.Location = new Point(314, 9);
            maxval.Name = "maxval";
            maxval.Size = new Size(84, 15);
            maxval.TabIndex = 5;
            maxval.Text = "Interval:1 - 100";
            // 
            // lbltryval
            // 
            lbltryval.AutoSize = true;
            lbltryval.Location = new Point(325, 73);
            lbltryval.Name = "lbltryval";
            lbltryval.Size = new Size(38, 15);
            lbltryval.TabIndex = 6;
            lbltryval.Text = "label1";
            // 
            // trackBar2
            // 
            trackBar2.Location = new Point(216, 91);
            trackBar2.Maximum = 15;
            trackBar2.Minimum = 1;
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(270, 45);
            trackBar2.TabIndex = 7;
            trackBar2.Value = 1;
            trackBar2.Scroll += trackBar2_Scroll;
            // 
            // guesscount
            // 
            guesscount.AutoSize = true;
            guesscount.Location = new Point(325, 121);
            guesscount.Name = "guesscount";
            guesscount.Size = new Size(38, 15);
            guesscount.TabIndex = 8;
            guesscount.Text = "label1";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(298, 164);
            progressBar1.Maximum = 15;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(100, 23);
            progressBar1.TabIndex = 9;
            progressBar1.Click += progressBar1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 269);
            Controls.Add(progressBar1);
            Controls.Add(guesscount);
            Controls.Add(trackBar2);
            Controls.Add(lbltryval);
            Controls.Add(maxval);
            Controls.Add(trackBar1);
            Controls.Add(textBoxnumar);
            Controls.Add(labelrezultat);
            Controls.Add(butonreseteaza);
            Controls.Add(butonverifica);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button butonverifica;
        private Button butonreseteaza;
        private Label labelrezultat;
        private TextBox textBoxnumar;
        private TrackBar trackBar1;
        private Label maxval;
        private Label lbltryval;
        private TrackBar trackBar2;
        private Label guesscount;
        private ProgressBar progressBar1;
    }
}
