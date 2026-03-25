namespace TestNetwork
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
            txtServer = new TextBox();
            label1 = new Label();
            btnStart = new Button();
            txtLog = new RichTextBox();
            btnLog = new Button();
            chkStartup = new CheckBox();
            SuspendLayout();
            // 
            // txtServer
            // 
            txtServer.Location = new Point(57, 12);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(339, 23);
            txtServer.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 1;
            label1.Text = "Server";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 41);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(483, 52);
            btnStart.TabIndex = 2;
            btnStart.Text = "START";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // txtLog
            // 
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Location = new Point(12, 159);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(483, 316);
            txtLog.TabIndex = 3;
            txtLog.Text = "";
            // 
            // btnLog
            // 
            btnLog.Location = new Point(12, 99);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(483, 54);
            btnLog.TabIndex = 4;
            btnLog.Text = "OPEN LOG FOLDER";
            btnLog.UseVisualStyleBackColor = true;
            btnLog.Click += btnLog_Click;
            // 
            // chkStartup
            // 
            chkStartup.AutoSize = true;
            chkStartup.Location = new Point(402, 15);
            chkStartup.Name = "chkStartup";
            chkStartup.Size = new Size(93, 19);
            chkStartup.TabIndex = 5;
            chkStartup.Text = "Auto Startup";
            chkStartup.UseVisualStyleBackColor = true;
            chkStartup.CheckedChanged += chkStartup_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(507, 483);
            Controls.Add(chkStartup);
            Controls.Add(btnLog);
            Controls.Add(txtLog);
            Controls.Add(btnStart);
            Controls.Add(label1);
            Controls.Add(txtServer);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TestNetwork";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtServer;
        private Label label1;
        private Button btnStart;
        private RichTextBox txtLog;
        private Button btnLog;
        private CheckBox chkStartup;
    }
}
