namespace SkillsInternational
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.logopicbox = new System.Windows.Forms.PictureBox();
            this.lgngrpbox = new System.Windows.Forms.GroupBox();
            this.lgnbtn = new System.Windows.Forms.Button();
            this.extbtn = new System.Windows.Forms.Button();
            this.clrbtn = new System.Windows.Forms.Button();
            this.welcomelbl = new System.Windows.Forms.Label();
            this.pwlbl = new System.Windows.Forms.Label();
            this.unlbl = new System.Windows.Forms.Label();
            this.untxtbox = new System.Windows.Forms.TextBox();
            this.pwtxtbox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.logopicbox)).BeginInit();
            this.lgngrpbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // logopicbox
            // 
            this.logopicbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(9)))), ((int)(((byte)(8)))));
            this.logopicbox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("logopicbox.BackgroundImage")));
            this.logopicbox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.logopicbox.Location = new System.Drawing.Point(30, 22);
            this.logopicbox.Name = "logopicbox";
            this.logopicbox.Size = new System.Drawing.Size(139, 99);
            this.logopicbox.TabIndex = 0;
            this.logopicbox.TabStop = false;
            // 
            // lgngrpbox
            // 
            this.lgngrpbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(80)))), ((int)(((byte)(63)))));
            this.lgngrpbox.Controls.Add(this.lgnbtn);
            this.lgngrpbox.Controls.Add(this.logopicbox);
            this.lgngrpbox.Controls.Add(this.extbtn);
            this.lgngrpbox.Controls.Add(this.clrbtn);
            this.lgngrpbox.Controls.Add(this.welcomelbl);
            this.lgngrpbox.Controls.Add(this.pwlbl);
            this.lgngrpbox.Controls.Add(this.unlbl);
            this.lgngrpbox.Controls.Add(this.untxtbox);
            this.lgngrpbox.Controls.Add(this.pwtxtbox);
            this.lgngrpbox.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lgngrpbox.ForeColor = System.Drawing.Color.Yellow;
            this.lgngrpbox.Location = new System.Drawing.Point(238, 129);
            this.lgngrpbox.Name = "lgngrpbox";
            this.lgngrpbox.Size = new System.Drawing.Size(448, 340);
            this.lgngrpbox.TabIndex = 1;
            this.lgngrpbox.TabStop = false;
            this.lgngrpbox.Text = "Login";
            // 
            // lgnbtn
            // 
            this.lgnbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.lgnbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lgnbtn.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lgnbtn.Location = new System.Drawing.Point(235, 242);
            this.lgnbtn.Name = "lgnbtn";
            this.lgnbtn.Size = new System.Drawing.Size(105, 43);
            this.lgnbtn.TabIndex = 7;
            this.lgnbtn.Text = "LOGIN";
            this.lgnbtn.UseVisualStyleBackColor = false;
            this.lgnbtn.Click += new System.EventHandler(this.lgnbtn_Click);
            // 
            // extbtn
            // 
            this.extbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.extbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.extbtn.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.extbtn.Location = new System.Drawing.Point(6, 291);
            this.extbtn.Name = "extbtn";
            this.extbtn.Size = new System.Drawing.Size(105, 43);
            this.extbtn.TabIndex = 8;
            this.extbtn.Text = "EXIT";
            this.extbtn.UseVisualStyleBackColor = false;
            this.extbtn.Click += new System.EventHandler(this.extbtn_Click_1);
            // 
            // clrbtn
            // 
            this.clrbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.clrbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clrbtn.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clrbtn.Location = new System.Drawing.Point(367, 204);
            this.clrbtn.Name = "clrbtn";
            this.clrbtn.Size = new System.Drawing.Size(75, 23);
            this.clrbtn.TabIndex = 9;
            this.clrbtn.Text = "CLEAR";
            this.clrbtn.UseVisualStyleBackColor = false;
            this.clrbtn.Click += new System.EventHandler(this.clrbtn_Click);
            // 
            // welcomelbl
            // 
            this.welcomelbl.AutoSize = true;
            this.welcomelbl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(80)))), ((int)(((byte)(63)))));
            this.welcomelbl.Font = new System.Drawing.Font("Mistral", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomelbl.Location = new System.Drawing.Point(175, 22);
            this.welcomelbl.Name = "welcomelbl";
            this.welcomelbl.Size = new System.Drawing.Size(219, 99);
            this.welcomelbl.TabIndex = 2;
            this.welcomelbl.Text = "Welcome\r\n to\r\n Skills International\r\n";
            this.welcomelbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pwlbl
            // 
            this.pwlbl.AutoSize = true;
            this.pwlbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pwlbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pwlbl.Location = new System.Drawing.Point(52, 199);
            this.pwlbl.Name = "pwlbl";
            this.pwlbl.Size = new System.Drawing.Size(99, 25);
            this.pwlbl.TabIndex = 3;
            this.pwlbl.Text = "Password";
            // 
            // unlbl
            // 
            this.unlbl.AutoSize = true;
            this.unlbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unlbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.unlbl.Location = new System.Drawing.Point(37, 153);
            this.unlbl.Name = "unlbl";
            this.unlbl.Size = new System.Drawing.Size(114, 25);
            this.unlbl.TabIndex = 3;
            this.unlbl.Text = "User Name";
            // 
            // untxtbox
            // 
            this.untxtbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(146)))), ((int)(((byte)(125)))));
            this.untxtbox.Location = new System.Drawing.Point(160, 153);
            this.untxtbox.Name = "untxtbox";
            this.untxtbox.Size = new System.Drawing.Size(180, 22);
            this.untxtbox.TabIndex = 5;
            // 
            // pwtxtbox
            // 
            this.pwtxtbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(146)))), ((int)(((byte)(125)))));
            this.pwtxtbox.Location = new System.Drawing.Point(160, 204);
            this.pwtxtbox.Name = "pwtxtbox";
            this.pwtxtbox.Size = new System.Drawing.Size(180, 22);
            this.pwtxtbox.TabIndex = 5;
            this.pwtxtbox.UseSystemPasswordChar = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(80)))), ((int)(((byte)(63)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(933, 554);
            this.Controls.Add(this.lgngrpbox);
            this.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Skills International-Login(Admin)";
            ((System.ComponentModel.ISupportInitialize)(this.logopicbox)).EndInit();
            this.lgngrpbox.ResumeLayout(false);
            this.lgngrpbox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox logopicbox;
        private System.Windows.Forms.GroupBox lgngrpbox;
        private System.Windows.Forms.Label welcomelbl;
        private System.Windows.Forms.Label unlbl;
        private System.Windows.Forms.TextBox pwtxtbox;
        private System.Windows.Forms.Button lgnbtn;
        private System.Windows.Forms.Button extbtn;
        private System.Windows.Forms.Button clrbtn;
        private System.Windows.Forms.Label pwlbl;
        private System.Windows.Forms.TextBox untxtbox;
    }
}

