namespace ChatServer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtStatus
            // 
            this.txtStatus.Multiline = true;
            this.txtStatus.Location = new System.Drawing.Point(12, 12);
            this.txtStatus.Size = new System.Drawing.Size(360, 300);
            this.txtStatus.ReadOnly = true;
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(12, 320);
            this.txtMessage.Size = new System.Drawing.Size(270, 23);
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(290, 320);
            this.btnSend.Size = new System.Drawing.Size(82, 23);
            this.btnSend.Text = "Gönder";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(384, 361);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnSend);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Text = "Chat Server";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
