namespace CatalogStudentiDocker
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components=null;
        protected override void Dispose(bool disposing){ if(disposing&&components!=null) components.Dispose(); base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.txtNume=new System.Windows.Forms.TextBox();
            this.txtPrenume=new System.Windows.Forms.TextBox();
            this.txtNota1=new System.Windows.Forms.TextBox();
            this.txtNota2=new System.Windows.Forms.TextBox();
            this.btnAdauga=new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.txtNume.Location=new System.Drawing.Point(20,20);
            this.txtPrenume.Location=new System.Drawing.Point(20,60);
            this.txtNota1.Location=new System.Drawing.Point(20,100);
            this.txtNota2.Location=new System.Drawing.Point(20,140);
            this.btnAdauga.Location=new System.Drawing.Point(20,180);
            this.btnAdauga.Text="Adauga";
            this.btnAdauga.Click+=new System.EventHandler(this.btnAdauga_Click);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.txtPrenume);
            this.Controls.Add(this.txtNota1);
            this.Controls.Add(this.txtNota2);
            this.Controls.Add(this.btnAdauga);
            this.ClientSize=new System.Drawing.Size(300,250);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.TextBox txtNota1;
        private System.Windows.Forms.TextBox txtNota2;
        private System.Windows.Forms.Button btnAdauga;
    }
}
